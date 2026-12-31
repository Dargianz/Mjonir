using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;

namespace MjonirStarter.Browser;

internal static class Program
{
    public static Task Main() => AppBuilder.Configure<App>().WithInterFont().StartBrowserAppAsync("out");
}
