using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;

namespace Mjonir.Browser.Interop;

internal static partial class ScreenHelper
{
    [JSImport("ScreenHelper.subscribeOnChanged", MjonirModule.MainModuleName)]
    public static partial void SubscribeOnChanged(JSObject globalThis);
    
    [JSImport("ScreenHelper.checkPermissions", MjonirModule.MainModuleName)]
    public static partial void CheckPermissions(JSObject globalThis);

    [JSImport("ScreenHelper.getAllScreens", MjonirModule.MainModuleName)]
    public static partial JSObject[] GetAllScreens(JSObject globalThis);

    [JSImport("ScreenHelper.requestDetailedScreens", MjonirModule.MainModuleName)]
    [return: JSMarshalAs<JSType.Promise<JSType.Boolean>>]
    public static partial Task<bool> RequestDetailedScreens(JSObject globalThis);

    [JSImport("ScreenHelper.getDisplayName", MjonirModule.MainModuleName)]
    public static partial string GetDisplayName(JSObject screen);

    [JSImport("ScreenHelper.getScaling", MjonirModule.MainModuleName)]
    public static partial double GetScaling(JSObject screen);

    [JSImport("ScreenHelper.getBounds", MjonirModule.MainModuleName)]
    public static partial double[] GetBounds(JSObject screen);

    [JSImport("ScreenHelper.getWorkingArea", MjonirModule.MainModuleName)]
    public static partial double[] GetWorkingArea(JSObject screen);

    [JSImport("ScreenHelper.isCurrent", MjonirModule.MainModuleName)]
    public static partial bool IsCurrent(JSObject screen);

    [JSImport("ScreenHelper.isPrimary", MjonirModule.MainModuleName)]
    public static partial bool IsPrimary(JSObject screen);

    [JSImport("ScreenHelper.getCurrentOrientation", MjonirModule.MainModuleName)]
    public static partial int GetCurrentOrientation(JSObject screen);
}
