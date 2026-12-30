"""Pack a standalone .NET browser application's release into one WASM payload."""
import argparse
import base64
import gzip
import hashlib
from html import escape
import json
from pathlib import Path
import re
import struct

MAGIC = b"\x00asm\x01\x00\x00\x00"
SECTION = b"mjonir.boot.v1"
MAX_BYTES = 128 * 1024 * 1024
PACK_MARKER = "// Mjonir packed browser boot"
EARLY_START = "<!-- Mjonir early boot start -->"
EARLY_END = "<!-- Mjonir early boot end -->"
GENERATED_ASSET = re.compile(
    r"mjonir-(?:boot\.[a-f0-9]{24}\.wasm(?:\.gz|\.br)?|transport\.[a-f0-9]{16}\.js)$"
)
BINARY = re.compile(r"\.(?:wasm|dll)(?:\.gz|\.br)?$", re.IGNORECASE)
DOTNET_LOADER = re.compile(r"dotnet(?:\.[a-z0-9]+)?\.js$")


def uleb(value):
    out = bytearray()
    while value >= 128:
        out.append((value & 127) | 128)
        value >>= 7
    out.append(value)
    return bytes(out)


def integrity(data):
    return "sha256-" + base64.b64encode(hashlib.sha256(data).digest()).decode("ascii")


def load_boot_resources(framework, html):
    candidates = sorted(framework.glob("dotnet.boot*.js"))
    candidates.extend(sorted(framework.glob("dotnet*.js")))
    ordered = sorted(dict.fromkeys(candidates), key=lambda path: path.name not in html)
    for candidate in ordered:
        script = candidate.read_text(encoding="utf-8-sig")
        if "/*json-start*/" in script and "/*json-end*/" in script:
            content = script.split("/*json-start*/", 1)[1].split("/*json-end*/", 1)[0]
        elif "/*json-end*/" in script:
            match = re.search(r'\{\s*"mainAssemblyName"\s*:', script)
            if not match:
                continue
            content = script[match.start():].split("/*json-end*/", 1)[0]
        else:
            continue
        manifest = json.loads(content)
        if isinstance(manifest.get("resources"), dict):
            return manifest, candidate
    raise ValueError("Could not locate a .NET 10 boot resource manifest")


def get_bytes(framework, entry):
    name = entry["name"]
    if not re.fullmatch(r"[A-Za-z0-9_.-]+\.(?:wasm|dll)", name):
        raise ValueError(f"Unexpected framework resource name: {name!r}")
    content = (framework / name).read_bytes()
    if integrity(content) != entry["hash"]:
        raise ValueError(f"Resource does not match boot manifest: {name}")
    return content


def block_map(data):
    """Content-defined boundaries resync when an assembly changes length."""
    gear = [int.from_bytes(hashlib.sha256(bytes([i])).digest()[:4], 'little') for i in range(256)]
    blocks = []
    start = 0
    while start < len(data):
        end = min(start + 256 * 1024, len(data))
        fingerprint = 0
        for pos in range(start + 32 * 1024, end):
            fingerprint = ((fingerprint << 1) + gear[data[pos]]) & 0xffffffff
            if fingerprint & 0xffff0000 == 0:
                end = pos + 1
                break
        blocks.append([end - start, hashlib.sha256(data[start:end]).hexdigest()[:24]])
        start = end
    return blocks


def runtime_loaders(framework):
    loaders = []
    for path in sorted(framework.glob("dotnet*.js")):
        if not DOTNET_LOADER.fullmatch(path.name) or path.name == "dotnet.boot.js":
            continue
        source = path.read_text(encoding="utf-8-sig")
        exports = list(re.finditer(r"export\s*\{([^}]+)\}", source))
        if not exports:
            continue
        for entry in exports[-1][1].split(","):
            binding = re.fullmatch(r"\s*(?:([$\w]+)\s+as\s+dotnet|(dotnet))\s*", entry)
            if binding:
                loaders.append((path, source, binding[1] or binding[2]))
                break
    if not loaders:
        raise ValueError("Could not identify the .NET browser runtime loader")
    return loaders


def without_compressed_variants(path):
    for extension in (".gz", ".br"):
        path.with_name(path.name + extension).unlink(missing_ok=True)


def inject_early_request(html, config, webroot, transport_name, transport_integrity, launcher_preloads):
    url = json.dumps("./_framework/" + config["file"])
    sri = json.dumps(config["integrity"])
    transport_url = "./_framework/" + transport_name
    early = f"""<script>
(() => {{
    const url = new URL({url}, document.baseURI);
    document.documentElement.dataset.mjonirBootUrl = url.href;
    try {{
        if (localStorage.getItem('mjonir-boot-v1:' + new URL('.', url).href)) {{
            import(new URL({json.dumps(transport_url)}, document.baseURI).href)
                .then(transport => transport.primeWarmBundle(url.href, {sri})).catch(() => {{}});
            return;
        }}
        const request = fetch(url, {{ integrity: {sri}, credentials: 'same-origin' }});
        request.catch(() => {{}});
        (globalThis.__mjonirBootRequests ??= new Map()).set(url.href, request);
    }} catch {{}}
}})();
</script>
<link rel="modulepreload" href="{transport_url}" integrity="{transport_integrity}">"""
    for href, sri in launcher_preloads:
        early += f'\n<link rel="modulepreload" href="{escape(href, quote=True)}" integrity="{sri}">'
    modules = list((webroot / "_content/Avalonia.Browser").glob("avalonia.*.js"))
    if len(modules) == 1 and re.fullmatch(r"avalonia\.[a-z0-9]+\.js", modules[0].name):
        module = modules[0]
        href = module.relative_to(webroot).as_posix()
        early += f'\n<link rel="modulepreload" href="./{href}" integrity="{integrity(module.read_bytes())}">'
    return re.sub(r"<head(?:\s[^>]*)?>",
                  lambda match: match[0] + EARLY_START + "\n" + early + "\n" + EARLY_END,
                  html, count=1, flags=re.IGNORECASE)


def pack(webroot):
    framework = webroot / "_framework"
    entry_path = webroot / "index.html"
    html = entry_path.read_text(encoding="utf-8")
    html = re.sub(re.escape(EARLY_START) + r".*?" + re.escape(EARLY_END), "", html, flags=re.DOTALL)
    loaders = runtime_loaders(framework)
    referenced_loaders = [item for item in loaders if item[0].name in html]
    loaders = referenced_loaders or loaders
    manifest, _ = load_boot_resources(framework, html)
    resources = manifest["resources"]
    (native_entry,) = resources["wasmNative"]
    native = get_bytes(framework, native_entry)
    if not native.startswith(MAGIC):
        raise ValueError("Expected a WebAssembly v1 native module")

    entries = {}
    body = bytearray()
    for entry in resources.get("coreAssembly", []) + resources.get("assembly", []):
        name = entry["name"]
        if name in entries:
            if entries[name][2] != entry["hash"]:
                raise ValueError(f"Conflicting boot entries: {name}")
            continue
        content = get_bytes(framework, entry)
        if len(native) + len(body) + len(content) > MAX_BYTES:
            raise ValueError("Packed browser boot exceeds the 128 MiB limit")
        entries[name] = (len(body), len(content), entry["hash"])
        body.extend(content)

    prefix = manifest["mainAssemblyName"]
    if not any(re.fullmatch(re.escape(prefix) + r"(?:\.[a-z0-9]+)?\.(?:wasm|dll)", name) for name in entries):
        raise ValueError("The main application assembly is missing from the boot manifest")

    obsolete = set(entries) | {native_entry["name"]}
    previous_outputs = {path for path in framework.iterdir()
                        if path.is_file() and GENERATED_ASSET.fullmatch(path.name)}
    for path in webroot.rglob("*"):
        if not path.is_file() or path in previous_outputs or not BINARY.search(path.name):
            continue
        original = path.with_suffix("") if path.suffix in (".gz", ".br") else path
        if original.parent != framework or original.name not in obsolete:
            raise ValueError(f"Cannot include {path.relative_to(webroot)} in one WASM file. "
                             "Use MjonirPackBrowserWasm=false for extra, lazy or satellite binaries.")

    index = json.dumps(entries, separators=(",", ":")).encode("utf-8")
    section = uleb(len(SECTION)) + SECTION + struct.pack("<I", len(index)) + index + body
    bundle = native + b"\x00" + uleb(len(section)) + section
    if len(bundle) > MAX_BYTES:
        raise ValueError("Packed browser boot exceeds the 128 MiB limit")
    filename = f"mjonir-boot.{hashlib.sha256(bundle).hexdigest()[:24]}.wasm"
    config = {"file": filename, "integrity": integrity(bundle),
              "assemblies": list(entries), "blocks": block_map(bundle)}
    compressed = gzip.compress(bundle, compresslevel=9, mtime=0)
    transport = Path(__file__).with_name("packed-boot.mjs").read_bytes()
    transport_name = f"mjonir-transport.{hashlib.sha256(transport).hexdigest()[:16]}.js"
    (framework / transport_name).write_bytes(transport)
    (framework / filename).write_bytes(bundle)
    (framework / (filename + ".gz")).write_bytes(compressed)

    unversioned = framework / "dotnet.js"
    if not unversioned.exists() and len(loaders) == 1:
        # Some published pages use cache-busting queries, which do not match specifiers in an import map.
        html = html.replace("./_framework/dotnet.js?", f"./_framework/{loaders[0][0].name}?")

    launcher_preloads = []
    for path, source, binding in loaders:
        original_integrity = integrity(path.read_bytes())
        source = source.split("\n" + PACK_MARKER, 1)[0]
        patch = f"""
{PACK_MARKER}
import {{ createPackedBootLoader as __mjonirCreateLoader }} from "./{transport_name}";
const __mjonirBoot = {json.dumps(config, separators=(",", ":"))};
__mjonirBoot.url = new URL("./" + __mjonirBoot.file, import.meta.url).href;
const __mjonirRequest = globalThis.__mjonirBootRequests?.get(__mjonirBoot.url);
globalThis.__mjonirBootRequests?.delete(__mjonirBoot.url);
const __mjonirPackedLoader = __mjonirCreateLoader(__mjonirBoot, globalThis.fetch, __mjonirRequest);
const __mjonirRegisterLoader = {binding}.withResourceLoader.bind({binding});
__mjonirRegisterLoader(__mjonirPackedLoader);
{binding}.withResourceLoader = loader => __mjonirRegisterLoader((...args) =>
    __mjonirPackedLoader(...args) ?? loader?.(...args));
"""
        updated = (source + patch).encode("utf-8")
        path.write_bytes(updated)
        without_compressed_variants(path)
        updated_integrity = integrity(updated)
        html = html.replace(original_integrity, updated_integrity)
        html = html.replace(integrity(source.encode("utf-8")), updated_integrity)
        # Match apps that give the SDK launcher a release query. Import maps use the bare URL.
        href = "./_framework/" + path.name
        query = re.search(re.escape(href) + r"(\?[a-zA-Z0-9_.=%&-]+)", html)
        launcher_preloads.append((href + (query[1] if query else ""), updated_integrity))

    entry_path.write_text(
        inject_early_request(html, config, webroot, transport_name, integrity(transport), launcher_preloads),
        encoding="utf-8")
    without_compressed_variants(entry_path)
    for name in obsolete:
        path = framework / name
        without_compressed_variants(path)
        path.unlink()
    current_outputs = {filename, filename + ".gz", transport_name}
    for path in previous_outputs:
        if path.name not in current_outputs:
            path.unlink(missing_ok=True)
    print(f"Packed {len(entries)} assemblies into {filename}: "
          f"{len(bundle):,} bytes ({len(compressed):,} gzip)")
    return filename


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("wwwroot", type=Path)
    try:
        pack(parser.parse_args().wwwroot)
    except (OSError, ValueError, KeyError, TypeError) as exc:
        parser.exit(1, f"Mjonir packed browser WASM: {exc}\n")
