using Android.App;
using Android.Runtime;
using Mjonir.Android;

namespace SingleProjectSandbox.Android
{
    [Application]
    public class Application : MjonirAndroidApplication<App>
    {
        protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }
    }
}
