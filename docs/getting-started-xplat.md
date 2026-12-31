# Start a cross-platform app with Mjonir

Use the Avalonia cross-platform template to scaffold a shared UI and four platform projects, then switch their package references to Mjonir. The template supplies the platform entry points and application lifetime setup.

## 1. Create the solution

Use a .NET SDK that builds .NET 10 projects. Install Python 3.9 or later if you plan to publish packed browser WASM.

```sh
dotnet new install Avalonia.Templates@12.2.2
dotnet new avalonia.xplat -n MyApp -o MyApp -f net10.0
cd MyApp
```

The template creates `MyApp.slnx`, a shared `MyApp` project, and Desktop, Browser, Android, and iOS projects. See the [upstream template documentation](https://docs.avaloniaui.net/docs/get-started/install-avalonia).

## 2. Switch the packages

In `Directory.Packages.props`, remove the template's `Avalonia`, `Avalonia.*`, and `AvaloniaUI.DiagnosticsSupport` package version entries. Keep the entries for `CommunityToolkit.Mvvm` and `Xamarin.AndroidX.Core.SplashScreen`. Add these entries to the existing property and item groups.

```xml
<!-- In PropertyGroup -->
<MjonirVersion>12.3.999-avashell.bundle.8</MjonirVersion>

<!-- In ItemGroup -->
<PackageVersion Include="Mjonir.ShadUI" Version="[$(MjonirVersion)]" />
<PackageVersion Include="Mjonir.UI" Version="[$(MjonirVersion)]" />
```

Use these package references in the generated projects. Keep their project references and target frameworks.

| Project | Replace these package references | With |
| --- | --- | --- |
| `MyApp/MyApp.csproj` | `Avalonia`, `Avalonia.Themes.Fluent2`, `Avalonia.Fonts.Inter`, and `AvaloniaUI.DiagnosticsSupport` | `Mjonir.ShadUI` |
| `MyApp.Desktop/MyApp.Desktop.csproj` | `Avalonia.Desktop` | `Mjonir.UI` |
| `MyApp.Browser/MyApp.Browser.csproj` | `Avalonia.Browser` | `Mjonir.UI` |
| `MyApp.Android/MyApp.Android.csproj` | `Avalonia.Android` | `Mjonir.UI` |
| `MyApp.iOS/MyApp.iOS.csproj` | `Avalonia.iOS` | `Mjonir.UI` |

For example, the shared project gets `<PackageReference Include="Mjonir.ShadUI" />`. The platform projects get `<PackageReference Include="Mjonir.UI" />`. Remove the `#if DEBUG` block that calls `AttachDeveloperTools()` in `MyApp/App.axaml.cs`.

Add `xmlns:shad="using:ShadUI"` to the root element in `MyApp/App.axaml` and replace `<Fluent2Theme />` with `<shad:ShadTheme />`. Retain the existing `Avalonia.*` C# namespaces and XAML namespace. The platform entry points can keep `WithInterFont()`.

## 3. Run the targets you need

Build or run an individual project first so you only need the workloads for that target.

| Target | Setup | Command |
| --- | --- | --- |
| Windows or Linux desktop | .NET SDK | `dotnet run --project MyApp.Desktop/MyApp.Desktop.csproj` |
| Browser | `wasm-tools` on the .NET 10 SDK or `wasm-tools-net10` on a newer SDK that supports it | `dotnet run --project MyApp.Browser/MyApp.Browser.csproj` |
| Native Android | `android` workload and Android SDK | `dotnet build MyApp.Android/MyApp.Android.csproj` |
| Native iOS | `ios` workload and compatible Xcode on macOS | `dotnet build MyApp.iOS/MyApp.iOS.csproj` |

Install a workload with `dotnet workload install <name>`. For the Browser project, add `<WasmBuildNative>true</WasmBuildNative>` to its `PropertyGroup` to link the packaged native assets into its WASM runtime. The development server prints the URL to open. See the [WebAssembly workload guide](https://docs.avaloniaui.net/docs/platform-specific-guides/webassembly) and [Mjonir platform packaging](nuget.md#mjonir-ui-bundle) for the macOS desktop native option.

## 4. Publish and check Android browser input

```sh
dotnet publish MyApp.Browser/MyApp.Browser.csproj -c Release -o artifacts/web
```

Deploy all of `artifacts/web/wwwroot` and serve WASM as `application/wasm`. A packed build contains `_framework/mjonir-boot.*.wasm`. See the [browser packaging guide](nuget.md#one-wasm-file-by-default).

To try automatic Android browser input, place a plain `<TextBox />` in `MyApp/Views/MainView.axaml`. With `ShadTheme`, tap the field in an Android browser to open Mjonir's keyboard. The [keyboard documentation](../vendor/ShadUI/README.md#on-screen-keyboard) covers manual hosting and per-field opt-out.
