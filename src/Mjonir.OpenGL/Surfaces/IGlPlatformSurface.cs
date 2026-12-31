using Mjonir.Platform.Surfaces;

namespace Mjonir.OpenGL.Surfaces
{
    public interface IGlPlatformSurface : IPlatformRenderSurface
    {
        IGlPlatformSurfaceRenderTarget CreateGlRenderTarget(IGlContext context);
    }
}
