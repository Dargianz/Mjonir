![Mjonir · Cross-platform UI for .NET](docs/images/mjonir-banner.png)

# Mjonir

Mjonir is Dargianz’s open-source fork of Avalonia, a cross-platform UI framework for .NET. Build desktop, browser, Android, and iOS apps with shared C# and XAML, ShadUI controls, and WebAssembly support. Mjonir powers the AvaShell frontend. [Avalonia upstream](https://github.com/AvaloniaUI/Avalonia)

## Get started

For a new app, use `dotnet new mjonir.xplat` after installing the template package. See the [cross-platform setup guide](docs/getting-started-xplat.md).

Add the UI bundle to your .NET 10 application project.

```sh
dotnet add package Mjonir.UI --prerelease
```

The bundle selects the platform backend and includes ShadUI and Inter fonts. It supports Windows and Linux desktop, browser, Android, and iOS. See the [packaging guide](docs/nuget.md#mjonir-ui-bundle) for the macOS native build option.

- [Mjonir.UI](https://www.nuget.org/packages/Mjonir.UI) for application entry projects
- [Mjonir.ShadUI](https://www.nuget.org/packages/Mjonir.ShadUI) for shared controls and themes
- [Mjonir](https://www.nuget.org/packages/Mjonir) for the core framework

This source branch migrates the public API to `Mjonir.*` namespaces and assemblies. The XAML namespace is `https://github.com/Dargianz/Mjonir`. Published compatibility bundles and the released template still use the earlier API. See the [API migration notes](docs/mjonir-api-migration.md).

## Browser and WebAssembly

Standalone browser apps package the native WASM runtime and managed startup assemblies into one boot file by default in Release. The browser starts downloading it early and can reuse the verified file on repeat visits.

Install Python 3.9 or newer on the build machine, then publish your app.

```sh
dotnet publish -c Release -o artifacts/web
```

Deploy the entire `artifacts/web/wwwroot` directory and serve `.wasm` as `application/wasm`. See the [hosting guide](docs/nuget.md#one-wasm-file-by-default) for caching, incremental updates, and unpacked builds.

## Android browser keyboard

Mjonir includes an on-screen keyboard for text fields, passwords, and multiline input. It supports long-press alternatives, two symbol pages, and rapid field switching.

Automatic hosting is available on the `stable` source branch. With `ShadTheme`, tapping an editable field in an Android browser opens the keyboard without per-field setup. See the [keyboard guide](vendor/ShadUI/README.md#on-screen-keyboard) for manual hosting and field-level opt-out.

## Build and contribute

- [Build from source](docs/build.md)
- [Build and publish NuGet packages](docs/nuget.md)
- [Contribution guidelines](CONTRIBUTING.md)
- [Code of conduct](CODE_OF_CONDUCT.md)
- [Report a security issue](SECURITY.md)

## License and attribution

Mjonir is distributed under the MIT license. The framework originates from Avalonia by AvaloniaUI OÜ and its contributors. [MIT license](licence.md) · [Third-party notices](NOTICE.md)

The controls and themes in `Mjonir.ShadUI` are based on ShadUI by Accountech Business Management Services and its contributors. [ShadUI upstream](https://github.com/accntech/shad-ui) · [ShadUI license](vendor/ShadUI/LICENSE)
