using Mjonir.Metadata;

namespace Mjonir.Platform.Surfaces;

[PrivateApi]
public interface IPlatformRenderSurface
{
    bool IsReady => true;
}

[PrivateApi]
public interface IPlatformRenderSurfaceRenderTarget
{
    PlatformRenderTargetState State => PlatformRenderTargetState.Ready;
}
