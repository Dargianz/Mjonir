using System.Collections.Generic;
using Mjonir.Media;
using Mjonir.Platform;
using SkiaSharp;

namespace Mjonir.Skia
{
    /// <summary>
    /// A Skia implementation of a <see cref="Mjonir.Media.GeometryGroup"/>.
    /// </summary>
    internal class GeometryGroupImpl : GeometryImpl
    {
        public GeometryGroupImpl(FillRule fillRule, IReadOnlyList<IGeometryImpl> children)
        {
            var fillType = fillRule == FillRule.NonZero ? SKPathFillType.Winding : SKPathFillType.EvenOdd;
            var count = children.Count;
            
            var stroke = new SKPath
            {
                FillType = fillType
            };
            
            bool requiresFillPass = false;
            for (var i = 0; i < count; ++i)
            {
                if (children[i] is GeometryImpl geo)
                {
                    if (geo.StrokePath != null)
                        stroke.AddPath(geo.StrokePath);
                    if (!ReferenceEquals(geo.StrokePath, geo.FillPath))
                        requiresFillPass = true;
                }
            }
            
            StrokePath = CachePathBounds(stroke);
            
            if (requiresFillPass)
            {
                var fill = new SKPath
                {
                    FillType = fillType
                };

                for (var i = 0; i < count; ++i)
                {
                    if (children[i] is GeometryImpl { FillPath: { } fillPath })
                        fill.AddPath(fillPath);
                }

                FillPath = CachePathBounds(fill);
            }
            else
                FillPath = stroke;

            Bounds = stroke.TightBounds.ToMjonirRect();
        }

        public override Rect Bounds { get; }
        public override SKPath StrokePath { get; }
        public override SKPath FillPath { get; }
    }
}
