#nullable enable

using System;
using Mjonir.Themes.Simple;

namespace Mjonir.Headless.UnitTests;

public class TestApplication : Application
{
    public TestApplication()
    {
        Styles.Add(new SimpleTheme());
    }

    public static MjonirHeadlessPlatformOptions DefaultOptions() => new()
    {
        UseHeadlessDrawing = false, OverlayPopups = false, UseSharedMouseDevice = true
    };

    public static MjonirHeadlessPlatformOptions Options(Action<MjonirHeadlessPlatformOptions> configure)
    {
        var options = DefaultOptions();
        configure(options);
        return options;
    }

    // Entry point for HeadlessUnitTestSession.StartNew(Type).
    public static AppBuilder BuildMjonirApp() => BuildMjonirApp(DefaultOptions());

    public static AppBuilder BuildMjonirApp(MjonirHeadlessPlatformOptions options) =>
        AppBuilder.Configure<TestApplication>()
            .UseHarfBuzz()
            .UseSkia()
            .UseHeadless(options);
}
