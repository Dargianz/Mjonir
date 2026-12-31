using System.Runtime.Versioning;
using System.Threading.Tasks;
using Mjonir.Browser;
using SingleProjectSandbox;

[assembly:SupportedOSPlatform("browser")]

internal static class Program
{
    public static async Task Main(string[] args)
    {
        await App.BuildMjonirApp()
            .StartBrowserAppAsync("out");
    }
}
