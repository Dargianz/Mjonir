using System;
using Mjonir.Metadata;
using Mjonir.Platform;
using Mjonir.Platform.Surfaces;

namespace Mjonir.OpenGL.Surfaces
{
    [PrivateApi]
    public interface IGlPlatformSurfaceRenderTarget : IDisposable, IPlatformRenderSurfaceRenderTarget
    {
        RenderTargetProperties Properties => default;

        IGlPlatformSurfaceRenderingSession BeginDraw(IRenderTarget.RenderTargetSceneInfo sceneInfo);
    }
}
