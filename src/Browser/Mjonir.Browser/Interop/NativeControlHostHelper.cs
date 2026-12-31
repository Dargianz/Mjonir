using System;
using System.Runtime.InteropServices.JavaScript;

namespace Mjonir.Browser.Interop;

internal static partial class NativeControlHostHelper
{
    [JSImport("NativeControlHost.createDefaultChild", MjonirModule.MainModuleName)]
    internal static partial JSObject CreateDefaultChild(JSObject? parent);

    [JSImport("NativeControlHost.createAttachment", MjonirModule.MainModuleName)]
    internal static partial JSObject CreateAttachment();

    [JSImport("NativeControlHost.initializeWithChildHandle", MjonirModule.MainModuleName)]
    internal static partial void InitializeWithChildHandle(JSObject element, JSObject child);

    [JSImport("NativeControlHost.attachTo", MjonirModule.MainModuleName)]
    internal static partial void AttachTo(JSObject element, JSObject? host);

    [JSImport("NativeControlHost.showInBounds", MjonirModule.MainModuleName)]
    internal static partial void ShowInBounds(JSObject element, double x, double y, double width, double height);

    [JSImport("NativeControlHost.hideWithSize", MjonirModule.MainModuleName)]
    internal static partial void HideWithSize(JSObject element, double width, double height);

    [JSImport("NativeControlHost.releaseChild", MjonirModule.MainModuleName)]
    internal static partial void ReleaseChild(JSObject element);
}
