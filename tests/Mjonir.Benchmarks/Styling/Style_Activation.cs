using System.Runtime.CompilerServices;
using Mjonir.Controls;
using Mjonir.PropertyStore;
using Mjonir.Styling;
using Mjonir.UnitTests;
using BenchmarkDotNet.Attributes;

#nullable enable

namespace Mjonir.Benchmarks.Styling
{
    [MemoryDiagnoser]
    public class Style_Activation
    {
        private TestClass _target = null!;

        public Style_Activation()
        {
            RuntimeHelpers.RunClassConstructor(typeof(TestClass).TypeHandle);
        }

        [GlobalSetup]
        public void Setup()
        {
            _target = new TestClass();

            var style = new Style(x => x.OfType<TestClass>().Class("foo"))
            {
                Setters = { new Setter(TestClass.StringProperty, "foo") }
            };
            StyleHelpers.TryAttach(style, _target);
        }

        [Benchmark]
        public void Toggle_Style_Activation_Via_Class()
        {
            for (var i = 0; i < 100; ++i)
            {
                _target.Classes.Add("foo");
                _target.Classes.Remove("foo");
            }
        }

        private class TestClass : Control
        {
            public static readonly StyledProperty<string?> StringProperty =
                MjonirProperty.Register<TestClass, string?>("String");
            public static readonly StyledProperty<Struct1> Struct1Property =
                MjonirProperty.Register<TestClass, Struct1>("Struct1");
            public static readonly StyledProperty<Struct2> Struct2Property =
                MjonirProperty.Register<TestClass, Struct2>("Struct2");
            public static readonly StyledProperty<Struct3> Struct3Property =
                MjonirProperty.Register<TestClass, Struct3>("Struct3");
            public static readonly StyledProperty<Struct4> Struct4Property =
                MjonirProperty.Register<TestClass, Struct4>("Struct4");
            public static readonly StyledProperty<Struct5> Struct5Property =
                MjonirProperty.Register<TestClass, Struct5>("Struct5");
            public static readonly StyledProperty<Struct6> Struct6Property =
                MjonirProperty.Register<TestClass, Struct6>("Struct6");
            public static readonly StyledProperty<Struct7> Struct7Property =
                MjonirProperty.Register<TestClass, Struct7>("Struct7");
            public static readonly StyledProperty<Struct8> Struct8Property =
                MjonirProperty.Register<TestClass, Struct8>("Struct8");
        }
    }
}
