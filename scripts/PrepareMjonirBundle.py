#!/usr/bin/env python3
"""Stage a consistently named Mjonir NuGet feed from Mjonir's pack outputs."""

import argparse
import hashlib
from io import BytesIO
from pathlib import Path, PurePosixPath
from urllib.request import urlopen
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile


ANGLE_ID = "Avalonia.Angle.Windows.Natives"
ANGLE_VERSION = "2.1.27548.20260419"
ANGLE_SHA256 = "76d67901097e9173d155efc4c2b7d2c8e3122f2c2e0415028eb0c88478a386f9"


def angle_redistributable():
    package = ANGLE_ID.lower()
    url = f"https://api.nuget.org/v3-flatcontainer/{package}/{ANGLE_VERSION}/{package}.{ANGLE_VERSION}.nupkg"
    with urlopen(url, timeout=60) as response:
        content = response.read()
    if hashlib.sha256(content).hexdigest() != ANGLE_SHA256:
        raise ValueError("The pinned Windows ANGLE package has a different checksum.")
    with ZipFile(BytesIO(content)) as archive:
        files = {
            f"runtimes/{rid}/native/av_libglesv2.dll": archive.read(f"runtimes/{rid}/native/av_libglesv2.dll")
            for rid in ("win-arm64", "win-x64", "win-x86")
        }
        files["licenses/ANGLE.txt"] = archive.read("LICENSE")
    return files


def read_package(path):
    with ZipFile(path) as archive:
        manifest = next(name for name in archive.namelist() if name.endswith(".nuspec"))
        root = ET.fromstring(archive.read(manifest))
        package_id = root.findtext(".//{*}metadata/{*}id")
        version = root.findtext(".//{*}metadata/{*}version")
    if not package_id or not version:
        raise ValueError(f"{path} has no package ID or version.")
    return package_id, version, manifest, root


def stage_package(path, info, destination, replacements):
    package_id, version, manifest, root = info
    target_id = replacements[package_id]
    target_manifest = target_id + ".nuspec"
    root.find(".//{*}metadata/{*}id").text = target_id
    for name in ("projectUrl", "repository"):
        metadata = root.find(".//{*}metadata/{*}" + name)
        if metadata is not None:
            if name == "repository":
                metadata.set("url", "https://github.com/Dargianz/Mjonir")
            else:
                metadata.text = "https://github.com/Dargianz/Mjonir"
    extra_files = {}
    if target_id == "Mjonir.Win32" and version.startswith("13."):
        angle_groups = [
            (group, dependency)
            for group in root.findall(".//{*}group")
            for dependency in group.findall("{*}dependency")
            if dependency.attrib["id"] == ANGLE_ID
        ]
        if angle_groups:
            if any(dep.attrib["version"].strip("[]") != ANGLE_VERSION for _, dep in angle_groups):
                raise ValueError("Unexpected version of the Windows ANGLE redistributable.")
            extra_files = angle_redistributable()
            for group, dependency in angle_groups:
                group.remove(dependency)

    for dependency in root.findall(".//{*}dependency"):
        dependency_id = dependency.attrib["id"]
        is_framework = dependency_id == "Mjonir" or dependency_id.startswith("Mjonir.")
        if is_framework and dependency_id not in replacements:
            raise ValueError(f"{package_id} has an unstaged framework dependency: {dependency_id}")
        if dependency_id in replacements:
            dependency.set("id", replacements[dependency_id])
            dependency.set("version", f"[{version}]")

    output = destination / f"{target_id}.{version}.nupkg"
    if output.exists():
        raise ValueError(f"Package already exists in staging: {output}")

    if root.tag.startswith("{"):
        ET.register_namespace("", root.tag[1:].split("}", 1)[0])
    with ZipFile(path) as source, ZipFile(output, "w", ZIP_DEFLATED) as target:
        target.writestr(target_manifest, ET.tostring(root, encoding="utf-8"))
        original_names = set(source.namelist())
        if original_names.intersection(extra_files):
            raise ValueError(f"{package_id} already contains part of the Windows ANGLE payload.")
        for name, content in extra_files.items():
            target.writestr(name, content)
        for entry in source.infolist():
            name = entry.filename
            if name == manifest:
                continue
            if name == ".signature.p7s":
                raise ValueError(f"Expected an unsigned build artifact: {path}")
            content = source.read(entry)
            if name in ("_rels/.rels", "[Content_Types].xml"):
                content = content.replace(("/" + manifest).encode(), ("/" + target_manifest).encode())
            target.writestr(name, content)
            part = PurePosixPath(name)
            if part.parent.name in {"build", "buildTransitive", "buildMultiTargeting"}:
                # NuGet imports files named after the package ID. Keep original paths for internal imports.
                if part.name in {package_id + ".props", package_id + ".targets"}:
                    alias = str(part.with_name(target_id + part.suffix))
                    if alias != name and alias not in original_names:
                        target.writestr(alias, content)
    return output


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path, help="Directory of merged upstream build packages")
    parser.add_argument("destination", type=Path, help="Empty directory for the Mjonir feed")
    parser.add_argument("--mac-native", type=Path, help="Use this macOS-built Mjonir.Native package")
    parser.add_argument("--require-all-platforms", action="store_true",
                        help="Require the desktop and mobile packages even without the macOS dylib")
    parser.add_argument("--version", required=True)
    args = parser.parse_args()
    packages = {path: read_package(path) for path in sorted(args.source.glob("*.nupkg"))}
    if args.mac_native:
        native_info = read_package(args.mac_native)
        if native_info[0] != "Mjonir.Native":
            parser.error("--mac-native must contain the Mjonir.Native package")
        with ZipFile(args.mac_native) as package:
            if "runtimes/osx/native/libMjonirNative.dylib" not in package.namelist():
                parser.error("The macOS package is missing libMjonirNative.dylib")
        packages = {path: info for path, info in packages.items() if info[0] != "Mjonir.Native"}
        packages[args.mac_native] = native_info
    replacements = {info[0]: info[0] for info in packages.values()}
    if not args.require_all_platforms:
        # Linux smoke-test feeds can omit the macOS build, but must never fall back to upstream Avalonia.Native.
        replacements.setdefault("Mjonir.Native", "Mjonir.Native")
    required = {"Mjonir", "Mjonir.Remote.Protocol", "Mjonir.Browser",
                "Mjonir.Controls.ColorPicker",
                "Mjonir.Fonts.Inter", "Mjonir.Themes.Simple"}
    if args.require_all_platforms:
        required.update({"Mjonir.Desktop", "Mjonir.Native", "Mjonir.Android", "Mjonir.iOS"})
    missing = required - replacements.keys()
    if missing:
        parser.error("Missing bundle inputs: " + ", ".join(sorted(missing)))
    if {info[1] for info in packages.values()} != {args.version}:
        parser.error("All staged packages must use the requested version " + args.version)
    if args.destination.exists() and any(args.destination.iterdir()):
        parser.error("Destination must be empty")
    args.destination.mkdir(parents=True, exist_ok=True)
    for path, info in packages.items():
        print(stage_package(path, info, args.destination, replacements))


if __name__ == "__main__":
    main()
