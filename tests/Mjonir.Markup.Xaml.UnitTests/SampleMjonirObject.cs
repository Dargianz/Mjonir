using System;

namespace Mjonir.Markup.Xaml.UnitTests
{
    internal class SampleMjonirObject : MjonirObject
    {
        public static readonly StyledProperty<string> StringProperty =
            MjonirProperty.Register<MjonirObject, string>("StrProp", string.Empty);

        public static readonly StyledProperty<int> IntProperty =
            MjonirProperty.Register<MjonirObject, int>("IntProp");

        public int Int
        {
            get => GetValue(IntProperty);
            set => SetValue(IntProperty, value);
        }

        public string String
        {
            get => GetValue(StringProperty);
            set => SetValue(StringProperty, value);
        }
    }
}
