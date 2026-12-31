using Android.App;
using Android.Content.PM;
using Mjonir.Android;

namespace SafeAreaDemo.Android
{
    [Activity(Label = "SafeAreaDemo.Android", Theme = "@style/MyTheme.NoActionBar", Icon = "@drawable/icon", MainLauncher = true, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
    public class MainActivity : MjonirMainActivity
    {
    }
}
