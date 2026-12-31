using Mjonir.Platform;
using SkiaSharp;

namespace Mjonir.Skia
{
    /// <summary>
    /// A Skia implementation of a <see cref="ITransformedGeometryImpl"/>.
    /// </summary>
    internal class TransformedGeometryImpl : GeometryImpl, ITransformedGeometryImpl
    {
        /// <summary>
        ///  Initializes a new instance of the <see cref="TransformedGeometryImpl"/> class.
        /// </summary>
        /// <param name="source">Source geometry.</param>
        /// <param name="transform">Transform of new geometry.</param>
        public TransformedGeometryImpl(GeometryImpl source, Matrix transform)
        {
            SourceGeometry = source;
            Transform = transform;
            var matrix = transform.ToSKMatrix();

            var transformedPath = source.StrokePath.Clone();
            if (transformedPath is not null)
                transformedPath.Transform(matrix);

            StrokePath = CachePathBounds(transformedPath);
            Bounds = transformedPath?.TightBounds.ToMjonirRect() ?? default;
            
            if (ReferenceEquals(source.StrokePath, source.FillPath))
                FillPath = transformedPath;
            else if (source.FillPath != null)
            {
                transformedPath = source.FillPath.Clone();
                transformedPath.Transform(matrix);
                FillPath = CachePathBounds(transformedPath);
            }
        }

        /// <inheritdoc />
        public override SKPath? StrokePath { get; }
        
        /// <inheritdoc />
        public override SKPath? FillPath { get; }

        /// <inheritdoc />
        public IGeometryImpl SourceGeometry { get; }

        /// <inheritdoc />
        public Matrix Transform { get; }

        /// <inheritdoc />
        public override Rect Bounds { get; }
    }
}
