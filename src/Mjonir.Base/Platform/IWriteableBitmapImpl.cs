using Mjonir.Metadata;

namespace Mjonir.Platform
{
    /// <summary>
    /// Defines the platform-specific interface for a <see cref="Mjonir.Media.Imaging.WriteableBitmap"/>.
    /// </summary>
    [PrivateApi]
    public interface IWriteableBitmapImpl : IBitmapImpl, IReadableBitmapImpl
    {
    }
}
