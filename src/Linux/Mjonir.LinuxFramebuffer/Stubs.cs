using System;
using Mjonir.Input;
using Mjonir.Media.Imaging;
using Mjonir.Platform;

namespace Mjonir.LinuxFramebuffer
{
    internal class CursorFactoryStub : ICursorFactory
    {
        public ICursorImpl GetCursor(StandardCursorType cursorType) => new CursorStub();
        public ICursorImpl CreateCursor(Bitmap cursor, PixelPoint hotSpot) => new CursorStub();

        private class CursorStub : ICursorImpl
        {
            public void Dispose() { }
        }
    }
}
