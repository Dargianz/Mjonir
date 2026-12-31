using System;
using Android.Views.InputMethods;
using Mjonir.Android.Platform.SkiaPlatform;

namespace Mjonir.Android
{
    internal interface IInitEditorInfo
    {
        void InitEditorInfo(Func<TopLevelImpl, EditorInfo, IInputConnection> init);
    }
}
