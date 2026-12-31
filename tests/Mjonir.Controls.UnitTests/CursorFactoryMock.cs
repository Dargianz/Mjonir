using Mjonir.Input;
using Mjonir.Media.Imaging;
using Mjonir.Platform;

namespace Mjonir.Controls.UnitTests
{
    public class CursorFactoryMock : ICursorFactory
    {
        public ICursorImpl GetCursor(StandardCursorType cursorType)
        {
            return new MockCursorImpl();
        }

        public ICursorImpl CreateCursor(Bitmap cursor, PixelPoint hotSpot)
        {
            return new MockCursorImpl();
        }

        private class MockCursorImpl : ICursorImpl
        {
            public void Dispose()
            {
            }
        }
    }
}
