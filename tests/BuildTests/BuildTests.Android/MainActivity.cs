using Android.App;
using Android.Content.PM;
using Mjonir.Android;

namespace BuildTests.Android;

[Activity(
    Label = "BuildTests.Android",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : MjonirMainActivity;
