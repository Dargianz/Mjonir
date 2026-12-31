using System.Reflection;

namespace Mjonir.Platform;

internal static class StandardRuntimePlatformServices
{
    public static void Register(Assembly? assembly = null)
    {
        AssetLoader.RegisterResUriParsers();
        MjonirLocator.CurrentMutable
            .Bind<IRuntimePlatform>().ToSingleton<StandardRuntimePlatform>()
            .Bind<IAssetLoader>().ToConstant(new StandardAssetLoader(assembly));
    }
}
