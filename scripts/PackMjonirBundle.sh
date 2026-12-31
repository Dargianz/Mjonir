#!/usr/bin/env bash
# Assemble a local feed. Set MjonirMacNativePackage for a complete cross-platform release.
set -euo pipefail
cd "$(dirname "$0")/.."

if (( $# != 2 )); then
    printf 'Usage: %s VERSION STAGING_DIRECTORY\n' "$0" >&2
    exit 2
fi

bundle_version=$1
staging_directory=$(realpath -m -- "$2")
framework_packages=${MjonirFrameworkPackages:-artifacts/nuget}
stage_options=()
if [[ -n ${MjonirMacNativePackage:-} ]]; then
    stage_options+=(--mac-native "$MjonirMacNativePackage")
fi
if [[ ${MjonirRequireAllPackages:-} == 'true' || -n ${MjonirMacNativePackage:-} ]]; then
    stage_options+=(--require-all-platforms)
fi

python3 scripts/PrepareMjonirBundle.py "$framework_packages" "$staging_directory" --version "$bundle_version" "${stage_options[@]}"
pack_addon() {
    local project=$1
    dotnet restore "$project" --configfile vendor/NuGet.Config -p:MjonirVersion="$bundle_version" \
        --source "$staging_directory" --source https://api.nuget.org/v3/index.json
    dotnet pack "$project" -c Release -o "$staging_directory" \
        -p:MjonirVersion="$bundle_version" --no-restore
}
pack_addon vendor/DataGrid/Mjonir.Controls.DataGrid.csproj
pack_addon vendor/ShadUI/ShadUI.csproj
pack_addon vendor/Svg.Controls/Mjonir.Svg.Controls.csproj
pack_addon vendor/Headless.XUnit/Mjonir.Headless.XUnit.csproj
dotnet pack bundle/Mjonir.UI.csproj -c Release -o "$staging_directory" -p:MjonirVersion="$bundle_version"
