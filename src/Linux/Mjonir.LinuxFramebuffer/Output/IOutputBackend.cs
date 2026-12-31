using Mjonir.Platform.Surfaces;

namespace Mjonir.LinuxFramebuffer.Output
{
    public interface IOutputBackend : IPlatformRenderSurface
    {
        PixelSize PixelSize { get; }
        double Scaling { get; set; }
    }
}
