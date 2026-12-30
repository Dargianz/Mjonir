# Mjonir.UI

Mjonir.UI bundles the Mjonir framework, Inter fonts, and ShadUI controls for .NET 10 apps. NuGet selects the backend for your app's target framework.

## Install

Run this from your app's entry project directory.

```sh
dotnet add package Mjonir.UI --prerelease
```

The bundle supports Windows and Linux desktop, browser, Android, and iOS. This release omits the macOS desktop native library.

When migrating an Avalonia app, replace the corresponding Avalonia package references with Mjonir packages. Keep your existing `Avalonia.*` and `ShadUI` namespaces and XAML references. Shared libraries can reference `Mjonir.ShadUI` directly.

## Publish a browser app

Standalone apps using `Microsoft.NET.Sdk.WebAssembly` publish one boot WASM file by default in Release. The browser starts the download early and can reuse the verified file on subsequent visits.

Install Python 3.9 or later on the publish machine, then run:

```sh
dotnet publish -c Release -o artifacts/web
```

Deploy the entire `artifacts/web/wwwroot` directory. It includes the WASM file, JavaScript, and other web assets. Serve `.wasm` as `application/wasm`.

Use `-p:MjonirPackBrowserWasm=false` for threaded builds and apps with extra WASM, lazy assemblies, or satellite assemblies. Debug builds use the standard loader.

[Source and issues](https://github.com/Dargianz/Mjonir) · [Packaging and hosting guide](https://github.com/Dargianz/Mjonir/blob/stable/docs/nuget.md)
