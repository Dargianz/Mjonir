// Browser transport layer. The normal .NET boot manifest remains authoritative.
const sectionName = 'mjonir.boot.v1';
const maxBytes = 128 * 1024 * 1024;

function readLeb(bytes, cursor, end) {
    let value = 0;
    for (let i = 0; i < 5 && cursor < end; i++) {
        const b = bytes[cursor++];
        if (i === 4 && b > 15) break;
        value += (b & 127) * 2 ** (7 * i);
        if (!(b & 128)) return [value, cursor];
    }
    throw new Error('Invalid packed WASM length');
}

function readPack(buffer) {
    const bytes = new Uint8Array(buffer);
    const header = [0, 97, 115, 109, 1, 0, 0, 0];
    if (bytes.length > maxBytes || !header.every((value, i) => bytes[i] === value)) {
        throw new Error('Invalid packed WASM header or size');
    }
    const decode = new TextDecoder('utf-8', { fatal: true });
    const view = new DataView(buffer);
    for (let p = header.length; p < bytes.length;) {
        const id = bytes[p++];
        const [size, start] = readLeb(bytes, p, bytes.length);
        const end = start + size;
        if (end > bytes.length) throw new Error('Truncated packed WASM section');
        p = end;
        if (id !== 0) continue;
        const [nameLength, nameStart] = readLeb(bytes, start, end);
        const payload = nameStart + nameLength;
        if (payload > end) throw new Error('Truncated packed WASM section name');
        if (decode.decode(bytes.subarray(nameStart, payload)) !== sectionName) continue;
        if (payload + 4 > end) throw new Error('Missing packed WASM index');
        const indexEnd = payload + 4 + view.getUint32(payload, true);
        if (indexEnd > end) throw new Error('Truncated packed WASM index');
        const entries = JSON.parse(decode.decode(bytes.subarray(payload + 4, indexEnd)));
        const data = bytes.subarray(indexEnd, end);
        return { entries, data };
    }
    throw new Error('Missing Mjonir boot section');
}

// Bound partial downloads to small updates. Larger changes use the compressed full file.
async function hasIntegrity(bytes, expected) {
    const digest = new Uint8Array(await crypto.subtle.digest('SHA-256', bytes));
    return 'sha256-' + btoa(String.fromCharCode(...digest)) === expected;
}

async function rebuild(config, previous, fetchResource) {
    const bytes = new Uint8Array(await previous.arrayBuffer());
    if (previous.headers.get('X-Integrity') === config.integrity) {
        if (!await hasIntegrity(bytes, config.integrity)) return;
        console.info('[Mjonir] WASM cached bytes=0 ' + config.url);
        return new Response(bytes, { headers: { 'Content-Type': 'application/wasm' } });
    }
    const offsets = new Map();
    let cursor = 0;
    for (const [length, hash] of JSON.parse(previous.headers.get('X-Blocks'))) {
        offsets.set(hash, bytes.subarray(cursor, cursor + length));
        cursor += length;
    }
    const size = config.blocks.reduce((sum, [length]) => sum + length, 0);
    if (!Number.isSafeInteger(size) || size <= 0 || size > maxBytes) return;
    const result = new Uint8Array(size);
    const ranges = [];
    cursor = 0;
    for (const [length, hash] of config.blocks) {
        const block = offsets.get(hash);
        if (block?.length === length) result.set(block, cursor);
        else if (ranges.at(-1)?.end === cursor) ranges.at(-1).end += length;
        else ranges.push({ start: cursor, end: cursor + length });
        cursor += length;
    }
    const missing = ranges.reduce((sum, r) => sum + r.end - r.start, 0);
    // One request per update. Multiple holes or a large delta favor gzip.
    if (ranges.length > 1 || missing > size / 4) return;
    if (ranges.length) {
        const { start, end } = ranges[0];
        const response = await fetchResource(config.url, {
            headers: { Range: 'bytes=' + start + '-' + (end - 1) }, cache: 'no-store'
        });
        // Servers may ignore Range. Verify the complete response below too.
        if (response.status === 200) {
            const full = new Uint8Array(await response.arrayBuffer());
            if (full.length !== size) return;
            result.set(full);
        } else {
            const expected = 'bytes ' + start + '-' + (end - 1) + '/' + size;
            if (response.status !== 206 || response.headers.get('Content-Range') !== expected) return;
            const part = new Uint8Array(await response.arrayBuffer());
            if (part.length !== end - start) return;
            result.set(part, start);
        }
    }
    // The short hashes are lookup hints only. Authenticate every byte before execution.
    if (!await hasIntegrity(result, config.integrity)) return;
    console.info('[Mjonir] WASM ' + (missing ? 'incremental' : 'cached') +
        ' bytes=' + missing + ' ranges=' + ranges.length + ' ' + config.url);
    return new Response(result, { headers: { 'Content-Type': 'application/wasm' } });
}

// Retain just the last verified release. Storage can be unavailable or evicted.
export async function loadBundle(config, fetchResource, storage, initialRequest) {
    const root = new URL('.', config.url).href;
    const key = new URL('mjonir-previous', root).href;
    let cache, cached, response;
    try {
        if (config.blocks && globalThis.crypto?.subtle) {
            cache = await (storage ?? globalThis.caches)?.open('mjonir-boot-v1:' + root);
            if (!initialRequest) cached = await cache?.match(key);
            if (cached) response = await rebuild(config, cached, fetchResource);
        }
    } catch {
        // Corrupt cache, unavailable storage or unsupported ranges: use the SRI fetch.
    }
    if (response && cached.headers.get('X-Integrity') === config.integrity) return response;
    if (!response) console.info('[Mjonir] WASM full ' + config.url);
    response ??= await (initialRequest ?? fetchResource(config.url, {
        integrity: config.integrity, credentials: 'same-origin', cache: 'default'
    }));
    if (cache && response.ok && response.headers.get('Content-Type') === 'application/wasm') {
        const copy = response.clone();
        const headers = { 'X-Blocks': JSON.stringify(config.blocks), 'X-Integrity': config.integrity };
        cache.put(key, new Response(copy.body, { headers })).then(() => {
            globalThis.localStorage?.setItem('mjonir-boot-v1:' + root, 'ready');
        }).catch(() => {});
    }
    return response;
}

export function createPackedBootLoader(config, fetchResource = globalThis.fetch, initialRequest) {
    const assemblyNames = new Set(config.assemblies);
    let download;
    function startDownload() {
        return download ??= loadBundle(config, fetchResource, undefined, initialRequest).then(response => {
            if (!response.ok) throw new Error(`Packed WASM download failed: ${response.status}`);
            if (response.headers.get('Content-Type') !== 'application/wasm') {
                throw new Error('Packed WASM must be served as application/wasm');
            }
            const pack = response.clone().arrayBuffer().then(readPack);
            // The assembly-loader promises will surface the error if a clone fails.
            pack.catch(() => {});
            return { response, pack };
        });
    }
    return (type, name, _uri, integrity, behavior) => {
        if (type === 'dotnetwasm') return startDownload().then(result => result.response);
        if (type !== 'assembly' || behavior !== 'assembly' || !assemblyNames.has(name)) return undefined;
        return startDownload().then(result => result.pack).then(({ entries, data }) => {
            const item = Object.hasOwn(entries, name) ? entries[name] : undefined;
            if (!Array.isArray(item) || item.length !== 3) {
                throw new Error(`Missing packed boot resource: ${name}`);
            }
            const [offset, length, expectedIntegrity] = item;
            if (!Number.isSafeInteger(offset) || !Number.isSafeInteger(length) ||
                offset < 0 || length <= 0 || offset + length > data.length ||
                !integrity || integrity !== expectedIntegrity) {
                throw new Error(`Invalid packed boot resource: ${name}`);
            }
            return new Response(data.subarray(offset, offset + length), {
                headers: { 'Content-Type': 'application/octet-stream' }
            });
        });
    };
}
