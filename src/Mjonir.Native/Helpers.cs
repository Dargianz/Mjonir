using System.Diagnostics.CodeAnalysis;
using Mjonir.Native.Interop;

namespace Mjonir.Native
{
    internal static class Helpers
    {
        public static Point ToMjonirPoint (this AvnPoint pt)
        {
            return new Point(pt.X, pt.Y);
        }

        public static PixelPoint ToMjonirPixelPoint(this AvnPoint pt)
        {
            return new PixelPoint((int)pt.X, (int)pt.Y);
        }

        public static AvnPoint ToAvnPoint (this Point pt)
        {
            return new AvnPoint { X = pt.X, Y = pt.Y };
        }

        public static AvnPoint ToAvnPoint(this PixelPoint pt)
        {
            return new AvnPoint { X = pt.X, Y = pt.Y };
        }

        public static AvnRect ToAvnRect (this Rect rect)
        {
            return new AvnRect() { X = rect.X, Y= rect.Y, Height = rect.Height, Width = rect.Width };
        }

        public static AvnSize ToAvnSize (this Size size)
        {
            return new AvnSize { Height = size.Height, Width = size.Width };
        }

        [return: NotNullIfNotNull(nameof(s))]
        public static IAvnString? ToAvnString(this string? s)
        {
            return s != null ? new AvnString(s) : null;
        }
        
        public static Size ToMjonirSize (this AvnSize size)
        {
            return new Size(size.Width, size.Height);
        }

        public static Rect ToMjonirRect (this AvnRect rect)
        {
            return new Rect(rect.X, rect.Y, rect.Width, rect.Height);
        }

        public static PixelRect ToMjonirPixelRect(this AvnRect rect)
        {
            return new PixelRect((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
        }
    }
}
