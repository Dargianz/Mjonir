# Building Local NuGet Packages

To build NuGet packages, one can use the `CreateNugetPackages` target:

Windows

```
.\build.ps1 CreateNugetPackages
```

Linux/macOS

```
./build.sh CreateNugetPackages
```

Or if you have Nuke's [dotnet global tool](https://nuke.build/docs/getting-started/installation/) installed:

```
nuke CreateNugetPackages
```

The produced NuGet packages will be placed in the `artifacts\nuget` directory.

> [!NOTE]
> The rest of this document will assume that you have the Nuke global tool installed, as the invocation is the same on all platforms. You can always replace `nuke` in the instructions below with the `build` script relvant to your platform.

By default the packages will be built in debug configuration. To build in release configuration add the `--configuration` parameter, e.g.:

```
nuke CreateNugetPackages --configuration Release
```

To configure the version of the built packages, add the `--force-nuget-version` parameter, e.g.:

```
nuke CreateNugetPackages --force-nuget-version 11.4.0
```

## Building to the Local Cache

Building packages with the `CreateNugetPackages` target has a few gotchas:

- One needs to set up a local nuget feed to consume the packages
- When building on an operating system other than macOS, the Avalonia.Native package will not be built, resulting in a NuGet error when trying to use Avalonia.Desktop
- It's easy to introduce versioning problems

For these reasons, it is possible to build Avalonia directly to your machine's NuGet cache using the `BuildToNuGetCache` target:

```bash
nuke --target BuildToNuGetCache --configuration Release
```

This command will generate nuget packages and push them into your local NuGet cache (usually `~/.nuget/packages`) with a version of  `9999.0.0-localbuild`.

Each time local changes are made to Avalonia, running this command again will replace the old packages and reset the cache, meaning that the changes should be picked up automatically by msbuild.

## Mjonir UI bundle

`Mjonir.UI` is a package for application entry projects that selects the appropriate backend for .NET 10 desktop, browser, Android, or iOS. It also brings in Inter fonts and `Mjonir.ShadUI`. Shared UI libraries can reference `Mjonir.ShadUI` directly. The assembly names and namespaces remain `Avalonia.*` and `ShadUI`.

Build the **Build Mjonir UI bundle** workflow for a complete feed artifact. The Windows build supplies the managed framework and mobile packages. The macOS build supplies the native desktop library. Package dependencies from the framework build are rewritten to use matching Mjonir package IDs before ShadUI is built.

### Local browser and Linux desktop validation

Use a fresh staging directory and a unique prerelease version for each build.

```sh
git submodule update --init --recursive
version=12.3.999-avashell.bundle.1
SkipBuildingSamples=True SkipBuildingTests=True ForcePackAvaloniaNative=True \
  ./build.sh --target CreateNugetPackages --configuration Release --force-nuget-version "$version"
./scripts/PackMjonirBundle.sh "$version" artifacts/bundle
```

This local feed omits the macOS native binary and mobile backends. Use the complete CI artifact for those platforms. Restore and run a consumer from the staged feed before publishing. For public release, set the repository variable `NUGET_TRUSTED_PUBLISHER` to the NuGet.org account name and configure trusted publishing for the new package IDs with `build-ui-bundle.yml` and the `nuget` environment. Run the workflow from `stable` with publishing enabled only after validating the artifact.

## One WASM file by default

`Mjonir.Browser` packs standalone browser apps that use `Microsoft.NET.Sdk.WebAssembly` by default on Release publish. It embeds the managed boot assemblies in the native WASM file, starts the first download early, and shares that download with the runtime. Debug builds use the standard loader. Install Python 3.9 or newer on the publish machine. Use `-p:MjonirPythonCommand=...` to select the executable.

```sh
dotnet publish -c Release -o artifacts/web
```

Deploy the published `wwwroot` together. Use a clean directory when switching between packed and unpacked output. Expect one `_framework/mjonir-boot.*.wasm` file, plus a gzip HTTP encoding and separate JavaScript and assets. Serve WASM as `application/wasm`. Revalidate the app HTML and the SDK's `dotnet*.js` launcher on deploy. The packed WASM filename can use immutable caching. For incremental updates, support byte ranges on the uncompressed file and negotiate gzip or Brotli for full requests.

The loader keeps the last verified release per app in Cache Storage. It verifies cached bytes before use and tries at most one small range for an update. When storage or range support is unavailable it uses the normal integrity-checked download. Application settings such as globalization, fonts, and when to start authentication remain application choices.

Use `-p:MjonirPackBrowserWasm=false` for standalone apps that ship extra WASM, deferred assemblies, satellite assemblies, or threaded workers. This setting also restores standard unpacked Release output for custom boot scenarios. The default currently applies to standalone .NET browser apps, with no automatic Blazor publishing changes.
