using static Mjonir.Win32.Interop.UnmanagedMethods;

namespace Mjonir.Win32
{
    internal static class Win32TypeExtensions
    {
        public static PixelRect ToPixelRect(this Windows.Win32.Foundation.RECT rect)
        {
            return new PixelRect(rect.left, rect.top, rect.right - rect.left,
                rect.bottom - rect.top);
        }

        public static PixelRect ToPixelRect(this RECT rect)
        {
            return new PixelRect(rect.left, rect.top, rect.right - rect.left,
                    rect.bottom - rect.top);
        }
    }
}
