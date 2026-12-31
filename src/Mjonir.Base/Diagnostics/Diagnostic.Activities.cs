using System.Diagnostics;

// ReSharper disable ExplicitCallerInfoArgument

namespace Mjonir.Diagnostics;

internal static partial class Diagnostic
{
    private static ActivitySource? s_activitySource;

    public static void InitActivitySource()
    {
        s_activitySource = new("Mjonir.Diagnostic.Source");
    }

    private static Activity? StartActivity(string name) => s_activitySource?.StartActivity(name);

    public static Activity? AttachingStyle() => StartActivity("Mjonir.AttachingStyle");
    public static Activity? FindingResource() => StartActivity("Mjonir.FindingResource");
    public static Activity? EvaluatingStyle() => StartActivity("Mjonir.EvaluatingStyle");
    public static Activity? MeasuringLayoutable() => StartActivity("Mjonir.MeasuringLayoutable");
    public static Activity? ArrangingLayoutable() => StartActivity("Mjonir.ArrangingLayoutable");
    public static Activity? PerformingHitTest() => StartActivity("Mjonir.PerformingHitTest");
    public static Activity? RaisingRoutedEvent() => StartActivity("Mjonir.RaisingRoutedEvent");
}
