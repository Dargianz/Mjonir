using Mjonir;

namespace Sandbox
{
    public class Program
    {
        static void Main(string[] args) => BuildMjonirApp()
            .StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildMjonirApp() =>
            AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
#endif
                .LogToTrace();
    }
}
