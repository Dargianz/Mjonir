using Mjonir.Controls;
using Mjonir.Platform;
using Mjonir.Platform.Surfaces;
using Mjonir.OpenGL.Egl;

namespace Mjonir.Win32;

internal interface IWindowsSurfaceFactory
{
    bool RequiresNoRedirectionBitmap { get; }

    IPlatformRenderSurface CreateSurface(EglGlPlatformSurface.IEglWindowGlPlatformSurfaceInfo info);
}
