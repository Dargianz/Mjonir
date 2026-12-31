using System.Threading.Tasks;
using Mjonir;
using Mjonir.Browser;

namespace BuildTests.Browser;

internal static class Program
{
    private static Task Main()
        => BuildMjonirApp().StartBrowserAppAsync("out");

    public static AppBuilder BuildMjonirApp()
        => AppBuilder.Configure<App>();
}
