using System;
using System.Reflection;
using Mjonir.Browser.Interop;
using Mjonir.Platform;

namespace Mjonir.Browser;

internal static class BrowserRuntimePlatformServices
{
    public static AppBuilder UseBrowserRuntimePlatformSubsystem(this AppBuilder builder)
    {
        builder.UseRuntimePlatformSubsystem(() => Register(builder.ApplicationType?.Assembly), nameof(BrowserRuntimePlatform));
        return builder;
    }
    
    public static void Register(Assembly? assembly = null)
    {
        AssetLoader.RegisterResUriParsers();
        MjonirLocator.CurrentMutable
            .Bind<IRuntimePlatform>().ToSingleton<BrowserRuntimePlatform>()
            .Bind<IAssetLoader>().ToConstant(new StandardAssetLoader(assembly));
    }
}

internal class BrowserRuntimePlatform : StandardRuntimePlatform
{
    private static readonly Lazy<RuntimePlatformInfo> Info = new(() =>
    {
        var isMobile = MjonirModule.IsMobile();
        var isTv = MjonirModule.IsTv();
        var result = new RuntimePlatformInfo
        {
            IsMobile = isMobile && !isTv,
            IsDesktop = !isMobile && !isTv,
            IsTV = isTv
        };
        
        return result;
    });

    public override RuntimePlatformInfo GetRuntimeInfo() => Info.Value;
}
