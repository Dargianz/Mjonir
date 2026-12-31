using Mjonir.Metadata;

namespace Mjonir.Platform
{
    /// <summary>
    /// Defines the platform-specific interface for a
    /// <see cref="Mjonir.Media.Imaging.RenderTargetBitmap"/>.
    /// </summary>
    [Unstable]
    public interface IRenderTargetBitmapImpl : IReadableBitmapImpl
    {
        IDrawingContextImpl CreateDrawingContext();
    }
}
