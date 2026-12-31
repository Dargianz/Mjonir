# Start a cross-platform app with Mjonir

Use `dotnet new mjonir.xplat` to create a .NET 10 solution with shared UI and Desktop, Browser, Android, and iOS entry projects.

## 1. Install the template and create the solution

Use a .NET SDK that builds .NET 10 projects. Install Python 3.9 or later for packed browser publishing.

Install the template from NuGet.org.

```sh
dotnet new install Mjonir.Templates@0.2.0-preview.1
```

To use a local build, pack and install `Mjonir.Templates` from the Mjonir repository root.

```sh
dotnet pack templates/Mjonir.Templates/Mjonir.Templates.csproj -c Release -o artifacts/templates
dotnet new install ./artifacts/templates/Mjonir.Templates.0.2.0-preview.1.nupkg
```

If you already have the `.nupkg`, pass its path directly to `dotnet new install`. Then run these commands in the directory where you want to create the app.

```sh
dotnet new mjonir.xplat -n MyApp
cd MyApp
```

The template creates `MyApp.slnx` and sets up `Mjonir.ShadUI` in the shared project and `Mjonir.UI` in the four platform projects. All projects use the exact version in `Directory.Packages.props`. To generate against a different published bundle, use `--mjonir-version <version>`.

The generated app uses `Mjonir.*` C# namespaces and `https://github.com/Dargianz/Mjonir` for XAML. Before distributing the Android or iOS app, replace the example app identifier in the Android project or the iOS `Info.plist`.

## 2. Run the targets you need

Build or run an individual project first so you only need the workloads for that target.

| Target | Setup | Command |
| --- | --- | --- |
| Windows or Linux desktop | .NET SDK | `dotnet run --project MyApp.Desktop/MyApp.Desktop.csproj` |
| Browser | `wasm-tools` on the .NET 10 SDK or `wasm-tools-net10` on a newer SDK that supports it | `dotnet run --project MyApp.Browser/MyApp.Browser.csproj` |
| Native Android | `android` workload and Android SDK | `dotnet build MyApp.Android/MyApp.Android.csproj` |
| Native iOS | `ios` workload and compatible Xcode on macOS | `dotnet build MyApp.iOS/MyApp.iOS.csproj` |

Install a workload with `dotnet workload install <name>`. The Browser project sets `WasmBuildNative` to link the packaged native assets into its WASM runtime. The development server prints the URL to open. See the [WebAssembly workload guide](https://docs.avaloniaui.net/docs/platform-specific-guides/webassembly) and [Mjonir platform packaging](nuget.md#mjonir-ui-bundle) for the macOS desktop native option.

## 3. Publish and check Android browser input

```sh
dotnet publish MyApp.Browser/MyApp.Browser.csproj -c Release -o artifacts/web
```

Deploy all of `artifacts/web/wwwroot` and serve WASM as `application/wasm`. A packed build contains `_framework/mjonir-boot.*.wasm`. See the [browser packaging guide](nuget.md#one-wasm-file-by-default).

In Android Chrome, tap the sample field in `MyApp/MainView.axaml` to try automatic keyboard hosting. The shared app already loads `ShadTheme`. The [keyboard documentation](../vendor/ShadUI/README.md#on-screen-keyboard) covers manual hosting and per-field opt-out.
