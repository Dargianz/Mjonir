using Mjonir.Metadata;

namespace Mjonir.Platform;

[PrivateApi]
public interface IReadableBitmapImpl : IBitmapImpl
{
    PixelFormat? Format { get; }
    AlphaFormat? AlphaFormat { get; }
    ILockedFramebuffer Lock();
}
