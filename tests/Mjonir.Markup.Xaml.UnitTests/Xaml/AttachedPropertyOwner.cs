using System;
using Mjonir.Controls;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class AttachedPropertyOwner
    {
        public static readonly AttachedProperty<double> DoubleProperty =
            MjonirProperty.RegisterAttached<AttachedPropertyOwner, Control, double>("Double");

        public static double GetDouble(Control control) => control.GetValue(DoubleProperty);
        public static void SetDouble(Control control, double value) => control.SetValue(DoubleProperty, value);
    }
}
