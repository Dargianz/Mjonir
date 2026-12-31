using Mjonir.Platform;

namespace Mjonir.Media
{
    public abstract class PathSegment : MjonirObject
    {
        internal abstract void ApplyTo(IGeometryContext ctx);

        public static readonly StyledProperty<bool> IsStrokedProperty =
            MjonirProperty.Register<PathSegment, bool>(nameof(IsStroked), true);

        public bool IsStroked
        {
            get => GetValue(IsStrokedProperty);
            set => SetValue(IsStrokedProperty, value);
        }
    }
}
