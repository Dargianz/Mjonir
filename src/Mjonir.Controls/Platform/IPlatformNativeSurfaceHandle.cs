using System;
using Mjonir.Platform.Surfaces;
using Mjonir.Metadata;

namespace Mjonir.Platform
{
    [Unstable]
    public interface INativePlatformHandleSurface : IPlatformHandle, IPlatformRenderSurface
    {
        PixelSize Size { get; }
        double Scaling { get; }
    }
}
