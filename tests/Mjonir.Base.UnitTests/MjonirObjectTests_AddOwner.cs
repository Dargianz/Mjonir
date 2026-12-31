using Xunit;
using Mjonir.UnitTests;

namespace Mjonir.Base.UnitTests
{
    public class MjonirObjectTests_AddOwner : ScopedTestBase
    {
        [Fact]
        public void AddOwnered_Property_Retains_Default_Value()
        {
            var target = new Class2();

            Assert.Equal("foodefault", target.GetValue(Class2.FooProperty));
        }

        private class Class1 : MjonirObject
        {
            public static readonly StyledProperty<string> FooProperty =
                MjonirProperty.Register<Class1, string>(
                    "Foo",
                    "foodefault");
        }

        private class Class2 : MjonirObject
        {
            public static readonly StyledProperty<string> FooProperty =
                Class1.FooProperty.AddOwner<Class2>();
        }
    }
}
