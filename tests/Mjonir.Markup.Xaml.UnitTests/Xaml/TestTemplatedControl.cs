using Mjonir.Controls.Primitives;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class TestTemplatedControl : TemplatedControl
    {
        public static readonly StyledProperty<object> TestDataProperty =
            MjonirProperty.Register<TestTemplatedControl, object>(nameof(TestData));

        public object TestData
        {
            get => GetValue(TestDataProperty);
            set => SetValue(TestDataProperty, value);
        }
    }
}
