using Android.App;
using Android.Content.PM;
using Mjonir.Android;

namespace SingleProjectSandbox;

[Activity(Label = "SingleProjectSandbox.Android", Theme = "@style/Theme.AppCompat.NoActionBar", MainLauncher = true, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize)]
public class MainActivity : MjonirMainActivity
    {
}
