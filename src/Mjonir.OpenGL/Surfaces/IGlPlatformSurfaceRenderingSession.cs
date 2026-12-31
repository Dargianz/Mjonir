using System;
using Mjonir.Metadata;
using Mjonir.Platform;

namespace Mjonir.OpenGL.Surfaces
{
    public interface IGlPlatformSurfaceRenderingSession : IDisposable
    {
        IGlContext Context { get; }
        PixelSize Size { get; }
        double Scaling { get; }
        bool IsYFlipped { get; }
    }

    [PrivateApi]
    public interface IGlPlatformSurfaceRenderingSessionWithPartialPresentation : IGlPlatformSurfaceRenderingSession
    {
        IPartialPresentationFeature? PartialPresentation { get; }
    }
}
