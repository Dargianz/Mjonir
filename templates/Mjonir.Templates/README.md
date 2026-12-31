# Mjonir.Templates

Scaffold a .NET 10 Mjonir app with shared UI and Desktop, Browser, Android, and iOS hosts.

```sh
dotnet new mjonir.xplat -n MyApp
```

The generated solution uses `Mjonir.UI` in the platform projects and `Mjonir.ShadUI` in the shared project. Build individual projects to use only the workloads you need.

[Cross-platform setup guide](https://github.com/Dargianz/Mjonir/blob/stable/docs/getting-started-xplat.md) · [Avalonia template upstream](https://github.com/AvaloniaUI/avalonia-dotnet-templates)
