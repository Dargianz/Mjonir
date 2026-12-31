using System.Runtime.InteropServices.JavaScript;
using System.Threading.Tasks;
using Mjonir.Controls.ApplicationLifetimes;
using Mjonir.Platform;

namespace Mjonir.Browser.Interop;

internal static partial class DomHelper
{
    [JSImport("MjonirDOM.getGlobalThis", MjonirModule.MainModuleName)]
    internal static partial JSObject GetGlobalThis();

    [JSImport("MjonirDOM.getFirstElementById", MjonirModule.MainModuleName)]
    internal static partial JSObject? GetElementById(string id, JSObject parent);

    [JSImport("MjonirDOM.getFirstElementByClassName", MjonirModule.MainModuleName)]
    internal static partial JSObject? GetElementsByClassName(string className, JSObject parent);

    [JSImport("MjonirDOM.createMjonirHost", MjonirModule.MainModuleName)]
    public static partial JSObject CreateMjonirHost(JSObject element);

    [JSImport("MjonirDOM.isFullscreen", MjonirModule.MainModuleName)]
    public static partial bool IsFullscreen(JSObject globalThis);

    [JSImport("MjonirDOM.setFullscreen", MjonirModule.MainModuleName)]
    public static partial Task SetFullscreen(JSObject globalThis, bool isFullscreen);

    [JSImport("MjonirDOM.getSafeAreaPadding", MjonirModule.MainModuleName)]
    public static partial double[] GetSafeAreaPadding(JSObject globalThis);

    [JSImport("MjonirDOM.getDarkMode", MjonirModule.MainModuleName)]
    public static partial int[] GetDarkMode(JSObject globalThis);

    [JSImport("MjonirDOM.getNavigatorLanguage", MjonirModule.MainModuleName)]
    public static partial string? GetNavigatorLanguage(JSObject globalThis);

    [JSImport("MjonirDOM.addClass", MjonirModule.MainModuleName)]
    public static partial void AddCssClass(JSObject element, string className);

    [JSImport("MjonirDOM.initGlobalDomEvents", MjonirModule.MainModuleName)]
    public static partial void InitGlobalDomEvents(JSObject globalThis);

    [JSExport]
    public static Task DarkModeChanged(bool isDarkMode, bool isHighContrast)
    {
        using var _ = JsCallbackHelper.EnsureDispatcherContext();
        (MjonirLocator.Current.GetService<IPlatformSettings>() as BrowserPlatformSettings)?.OnColorValuesChanged(isDarkMode, isHighContrast);
        return Task.CompletedTask;
    }

    [JSExport]
    public static Task DocumentVisibilityChanged(string visibilityState)
    {
        using var _ = JsCallbackHelper.EnsureDispatcherContext();
        (MjonirLocator.Current.GetService<IActivatableLifetime>() as BrowserActivatableLifetime)?.OnVisibilityStateChanged(visibilityState);
        return Task.CompletedTask;
    }

    [JSExport]
    public static Task LanguageChanged(string language)
    {
        using var _ = JsCallbackHelper.EnsureDispatcherContext();
        (MjonirLocator.Current.GetService<IPlatformSettings>() as BrowserPlatformSettings)?.OnPreferredLanguageChanged(language);
        return Task.CompletedTask;
    }

    [JSExport]
    public static Task ScreensChanged()
    {
        using var _ = JsCallbackHelper.EnsureDispatcherContext();
        (MjonirLocator.Current.GetService<IScreenImpl>() as BrowserScreens)?.OnChanged();
        return Task.CompletedTask;
    }
}
