import assert from 'node:assert/strict';
import { mkdtemp, mkdir, readFile, readdir, rm, writeFile } from 'node:fs/promises';
import { createHash } from 'node:crypto';
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import { join } from 'node:path';
import { tmpdir } from 'node:os';
import { fileURLToPath, pathToFileURL } from 'node:url';
import test from 'node:test';

const exec = promisify(execFile);
const packer = fileURLToPath(new URL('../../src/Browser/Avalonia.Browser/packing/pack-browser-wasm.py', import.meta.url));
const hash = value => 'sha256-' + createHash('sha256').update(value).digest('base64');

async function fixture(t) {
    const root = await mkdtemp(join(tmpdir(), 'mjonir-pack-'));
    t.after(() => rm(root, { recursive: true, force: true }));
    const framework = join(root, '_framework');
    await mkdir(framework);
    const native = Buffer.from([0, 97, 115, 109, 1, 0, 0, 0]);
    const app = Buffer.from('managed fixture');
    await writeFile(join(framework, 'dotnet.native.wasm'), native);
    await writeFile(join(framework, 'Probe.abc.wasm'), app);
    const manifest = {
        mainAssemblyName: 'Probe',
        resources: {
            wasmNative: [{ name: 'dotnet.native.wasm', hash: hash(native) }],
            assembly: [{ name: 'Probe.abc.wasm', hash: hash(app) }]
        }
    };
    const source = `const manifest = /*json-start*/${JSON.stringify(manifest)}/*json-end*/;
const builder = { withResourceLoader(fn) { this.load = fn; return this; } };
export { builder as dotnet };`;
    const loader = join(framework, 'dotnet.js');
    await writeFile(loader, source);
    await writeFile(join(root, 'index.html'), `<html><head><script type="importmap">{"integrity":{"./_framework/dotnet.js":"${hash(source)}"}}</script></head><body></body></html>`);
    return { root, framework, loader, app };
}

test('packs one WASM, wires the standard runtime loader, and preserves custom handling of other resources', async t => {
    const { root, framework, loader, app } = await fixture(t);
    await exec('python3', [packer, root]);
    const wasm = (await readdir(framework)).filter(name => name.endsWith('.wasm'));
    assert.equal(wasm.length, 1);
    assert.match(wasm[0], /^mjonir-boot\.[a-f0-9]+\.wasm$/);

    const html = await readFile(join(root, 'index.html'), 'utf8');
    assert.ok(html.includes(hash(await readFile(loader))));
    assert.ok(html.includes(wasm[0]));

    const response = await readFile(join(framework, wasm[0]));
    let requests = 0;
    const originalFetch = globalThis.fetch;
    globalThis.fetch = async () => {
        requests++;
        return new Response(response, { headers: { 'Content-Type': 'application/wasm' } });
    };
    t.after(() => { globalThis.fetch = originalFetch; });
    // Node uses the file extension to distinguish ES modules in a temporary folder.
    const modulePath = join(framework, 'runtime-test.mjs');
    await writeFile(modulePath, await readFile(loader));
    const { dotnet } = await import(pathToFileURL(modulePath));
    dotnet.withResourceLoader(type => type === 'icu' ? 'custom.dat' : undefined);
    assert.equal(dotnet.load('icu'), 'custom.dat');
    const [native, managed] = await Promise.all([
        dotnet.load('dotnetwasm'),
        dotnet.load('assembly', 'Probe.abc.wasm', '', hash(app), 'assembly')
    ]);
    assert.ok(WebAssembly.validate(await native.arrayBuffer()));
    assert.equal(await managed.text(), app.toString());
    assert.equal(requests, 1);
});

test('rejects unexpected binaries before changing the publish directory', async t => {
    const { root, framework } = await fixture(t);
    await writeFile(join(framework, 'extra.wasm'), 'extra');
    await assert.rejects(exec('python3', [packer, root]), /MjonirPackBrowserWasm=false/);
    assert.deepEqual((await readdir(framework)).sort(), ['Probe.abc.wasm', 'dotnet.js', 'dotnet.native.wasm', 'extra.wasm']);
});

test('verifies an unchanged cached release without making a network request', async () => {
    const { loadBundle } = await import('../../src/Browser/Avalonia.Browser/packing/packed-boot.mjs');
    const content = new Uint8Array([0, 97, 115, 109, 1, 0, 0, 0]);
    const config = { url: 'https://example.test/probe/_framework/mjonir-boot.wasm', integrity: hash(content), blocks: [] };
    const storage = {
        async open(name) {
            assert.equal(name, 'mjonir-boot-v1:https://example.test/probe/_framework/');
            return {
                async match() {
                    return new Response(content, { headers: { 'X-Integrity': config.integrity } });
                }
            };
        }
    };
    const result = await loadBundle(config, () => assert.fail('Unexpected network request'), storage);
    assert.deepEqual(new Uint8Array(await result.arrayBuffer()), content);
});

test('reuses verified blocks with one range for a small release update', async () => {
    const { loadBundle } = await import('../../src/Browser/Avalonia.Browser/packing/packed-boot.mjs');
    const previous = Uint8Array.of(1, 2, 3, 4);
    const next = Uint8Array.of(1, 5, 3, 4);
    const blocks = bytes => Array.from(bytes, byte => [1, hash(Uint8Array.of(byte))]);
    const config = {
        url: 'https://example.test/probe/_framework/mjonir-boot.wasm',
        integrity: hash(next),
        blocks: blocks(next)
    };
    const storage = {
        async open() {
            return {
                async match() {
                    return new Response(previous, {
                        headers: { 'X-Blocks': JSON.stringify(blocks(previous)), 'X-Integrity': hash(previous) }
                    });
                },
                async put() {}
            };
        }
    };
    const requests = [];
    const result = await loadBundle(config, async (_url, options) => {
        requests.push(options.headers.Range);
        return new Response(Uint8Array.of(5), {
            status: 206,
            headers: { 'Content-Range': 'bytes 1-1/4' }
        });
    }, storage);
    assert.deepEqual(requests, ['bytes=1-1']);
    assert.deepEqual(new Uint8Array(await result.arrayBuffer()), next);
});

test('republishing into the same folder replaces only previous Mjonir output', async t => {
    const { root, framework, loader, app } = await fixture(t);
    const nativePath = join(framework, 'dotnet.native.wasm');
    const native = await readFile(nativePath);
    await exec('python3', [packer, root]);
    const firstWasm = (await readdir(framework)).find(name => name.endsWith('.wasm'));

    const updatedApp = Buffer.from('new managed fixture');
    const updatedLoader = (await readFile(loader, 'utf8')).replace(hash(app), hash(updatedApp));
    await writeFile(loader, updatedLoader);
    await writeFile(join(framework, 'Probe.abc.wasm'), updatedApp);
    await writeFile(nativePath, native);
    await exec('python3', [packer, root]);

    const files = await readdir(framework);
    assert.ok(!files.includes(firstWasm));
    assert.equal(files.filter(name => name.endsWith('.wasm')).length, 1);
    assert.equal((await readFile(loader, 'utf8')).match(/Mjonir packed browser boot/g).length, 1);
    assert.equal((await readFile(join(root, 'index.html'), 'utf8')).match(/Mjonir early boot start/g).length, 1);
});
