using System;
using Mjonir.Media;

namespace Mjonir.Controls.Shapes
{
    public class Path : Shape
    {
        public static readonly StyledProperty<Geometry?> DataProperty =
            MjonirProperty.Register<Path, Geometry?>(nameof(Data));

        static Path()
        {
            AffectsGeometry<Path>(DataProperty);
        }

        public Geometry? Data
        {
            get => GetValue(DataProperty);
            set => SetValue(DataProperty, value);
        }

        protected override Geometry? CreateDefiningGeometry() => Data;
    }
}
