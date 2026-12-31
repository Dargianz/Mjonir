using Mjonir.Controls;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class NonControl : MjonirObject
    {
        public static readonly StyledProperty<Control> ControlProperty =
            MjonirProperty.Register<NonControl, Control>(nameof(Control));

        public static readonly StyledProperty<string> StringProperty =
            MjonirProperty.Register<NonControl, string>(nameof(String));

        //No getter or setter Mjonir property
        public static readonly StyledProperty<int> FooProperty =
            MjonirProperty.Register<NonControl, int>("Foo");

        //getter only Mjonir property
        public static readonly StyledProperty<string> BarProperty =
                MjonirProperty.Register<NonControl, string>(nameof(Bar));

        public Control Control
        {
            get => GetValue(ControlProperty);
            set => SetValue(ControlProperty, value);
        }

        public string String
        {
            get => GetValue(StringProperty);
            set => SetValue(StringProperty, value);
        }

        public string Bar => GetValue(BarProperty);
    }
}