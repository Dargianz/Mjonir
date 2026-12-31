using System;
using Mjonir.Media;
using CoreGraphics;
using UIKit;

namespace Mjonir.iOS
{
    static class Extensions
    {

        public static Size ToMjonir(this CGSize size) => new Size(size.Width, size.Height);

        public static Point ToMjonir(this CGPoint point) => new Point(point.X, point.Y);

        static float ColorComponent(byte c) => (float) c / 255;

        public static UIColor ToUiColor(this Color color) => new UIColor(
            ColorComponent(color.R),
            ColorComponent(color.G),
            ColorComponent(color.B),
            ColorComponent(color.A));
    }
}
