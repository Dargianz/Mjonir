using System;
using Mjonir.Controls;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class TestControl : Control
    {
        public static readonly StyledProperty<double> DoubleProperty =
            AttachedPropertyOwner.DoubleProperty.AddOwner<TestControl>();

        public double Double
        {
            get => GetValue(DoubleProperty);
            set => SetValue(DoubleProperty, value);
        }
    }
}
