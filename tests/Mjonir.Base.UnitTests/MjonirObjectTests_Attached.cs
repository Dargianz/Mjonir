using System;
using Xunit;
using Mjonir.UnitTests;

namespace Mjonir.Base.UnitTests
{
    public class MjonirObjectTests_Attached : ScopedTestBase
    {
        [Fact]
        public void AddOwnered_Property_Retains_Default_Value()
        {
            var target = new Class2();

            Assert.Equal("foodefault", target.GetValue(Class2.FooProperty));
        }

        private class Base : MjonirObject
        {
        }

        private class Class1 : Base
        {
            public static readonly AttachedProperty<string> FooProperty =
                MjonirProperty.RegisterAttached<Class1, Base, string>(
                    "Foo",
                    "foodefault");
        }

        private class Class2 : Base
        {
            public static readonly AttachedProperty<string> FooProperty =
                Class1.FooProperty.AddOwner<Class2>();
        }
    }
}
