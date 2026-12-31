using SkiaSharp;

namespace Mjonir.Skia
{
    /// <summary>
    /// A Skia implementation of a <see cref="Mjonir.Media.EllipseGeometry"/>.
    /// </summary>
    internal class EllipseGeometryImpl : GeometryImpl
    {
        public override Rect Bounds { get; }
        public override SKPath StrokePath { get; }
        public override SKPath FillPath => StrokePath;

        public EllipseGeometryImpl(Rect rect)
        {
            var path = new SKPath();
            path.AddOval(rect.ToSKRect());

            StrokePath = CachePathBounds(path);
            Bounds = rect;
        }
    }
}
