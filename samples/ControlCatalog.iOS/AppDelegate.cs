using Foundation;
using UIKit;
using Mjonir;
using Mjonir.Controls;
using Mjonir.iOS;
using Mjonir.Media;

namespace ControlCatalog
{
    // The UIApplicationDelegate for the application. This class is responsible for launching the 
    // User Interface of the application, as well as listening (and optionally responding) to 
    // application events from iOS.
    [Register("AppDelegate")]
    public partial class AppDelegate : MjonirAppDelegate<App>
    {
        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            return base.CustomizeAppBuilder(builder)
                .AfterSetup(_ =>
                {
                    Pages.EmbedSample.Implementation = new EmbedSampleIOS();
                });
        }
    }
}
