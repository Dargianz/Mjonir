using Mjonir.Input;
using Mjonir.Media.Imaging;
using Mjonir.Metadata;

#nullable enable

namespace Mjonir.Platform
{
    [PrivateApi]
    public interface ICursorFactory
    {
        ICursorImpl GetCursor(StandardCursorType cursorType);
        ICursorImpl CreateCursor(Bitmap cursor, PixelPoint hotSpot);
    }
}
