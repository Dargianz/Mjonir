using System;
using Mjonir.Reactive;
using Mjonir.Metadata;
using Mjonir.Platform;

namespace Mjonir.Controls.Platform
{
    [Unstable]
    public static partial class PlatformManager
    {
        static bool s_designerMode;

        public static IDisposable DesignerMode()
        {
            s_designerMode = true;
            return Disposable.Create(() => s_designerMode = false);
        }

        public static void SetDesignerScalingFactor(double factor)
        {
        }

        public static ITrayIconImpl? CreateTrayIcon() =>
            s_designerMode ? null : MjonirLocator.Current.GetService<IWindowingPlatform>()?.CreateTrayIcon();


        public static IWindowImpl CreateWindow()
        {
            var platform = MjonirLocator.Current.GetRequiredService<IWindowingPlatform>();

            return s_designerMode ? platform.CreateEmbeddableWindow() : platform.CreateWindow();
        }

        public static IWindowImpl CreateEmbeddableWindow()
        {
            var platform = MjonirLocator.Current.GetRequiredService<IWindowingPlatform>();
            return platform.CreateEmbeddableWindow();
        }
        
        public static ITopLevelImpl CreateEmbeddableTopLevel()
        {
            var platform = MjonirLocator.Current.GetRequiredService<IWindowingPlatform>();
            return platform.CreateEmbeddableTopLevel();
        }
    }
}
