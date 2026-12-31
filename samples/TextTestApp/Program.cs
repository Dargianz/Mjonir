using System;
using System.ComponentModel;
using Mjonir;
using Mjonir.Media;

namespace TextTestApp
{
    static class Program
    {
        // Initialization code. Don't use any Mjonir, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args)
        {
            TypeDescriptor.AddAttributes(typeof(FontFeatureCollection), new TypeConverterAttribute(typeof(FontFeatureCollectionConverter)));

            BuildMjonirApp().StartWithClassicDesktopLifetime(args);
        }

        // Mjonir configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildMjonirApp()
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
#if DEBUG
                .WithDeveloperTools()
#endif
                .LogToTrace();
        }
    }
}
