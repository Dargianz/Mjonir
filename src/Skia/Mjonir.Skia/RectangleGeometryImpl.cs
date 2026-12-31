using SkiaSharp;

namespace Mjonir.Skia
{
    /// <summary>
    /// A Skia implementation of a <see cref="Mjonir.Media.RectangleGeometry"/>.
    /// </summary>
    internal class RectangleGeometryImpl : GeometryImpl
    {
        public override Rect Bounds { get; }
        public override SKPath StrokePath { get; }
        public override SKPath? FillPath => StrokePath;

        public RectangleGeometryImpl(Rect rect)
        {
            var path = new SKPath();
            path.AddRect(rect.ToSKRect());

            StrokePath = CachePathBounds(path);
            Bounds = rect;
        }
    }
}
