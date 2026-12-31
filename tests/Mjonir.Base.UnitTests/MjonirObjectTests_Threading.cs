using System;
using System.Reactive.Subjects;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Mjonir.Platform;
using Mjonir.Threading;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Base.UnitTests
{
    public class MjonirObjectTests_Threading : ScopedTestBase
    {
        void AssertThrowsOnDifferentThread(Action cb)
        {
            Assert.Throws<InvalidOperationException>(() =>
                ThreadRunHelper.RunOnDedicatedThread(cb).GetAwaiter().GetResult());
        }

        [Fact]
        public void StyledProperty_GetValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                target.GetValue(Class1.StyledProperty);

                AssertThrowsOnDifferentThread(() => target.GetValue(Class1.StyledProperty));
            }
        }

        [Fact]
        public void StyledProperty_SetValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.SetValue(Class1.StyledProperty, "foo"));
            }
        }

        [Fact]
        public void Setting_StyledProperty_Binding_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() =>
                    target.Bind(
                        Class1.StyledProperty,
                        new BehaviorSubject<string>("foo")));
            }
        }

        [Fact]
        public void StyledProperty_ClearValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.ClearValue(Class1.StyledProperty));
            }
        }

        [Fact]
        public void StyledProperty_IsSet_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.IsSet(Class1.StyledProperty));
            }
        }

        [Fact]
        public void DirectProperty_GetValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.GetValue(Class1.DirectProperty));
            }
        }

        [Fact]
        public void DirectProperty_SetValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.SetValue(Class1.DirectProperty, "foo"));
            }
        }

        [Fact]
        public void Setting_DirectProperty_Binding_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() =>
                    target.Bind(
                        Class1.DirectProperty,
                        new BehaviorSubject<string>("foo")));
            }
        }

        [Fact]
        public void DirectProperty_ClearValue_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.ClearValue(Class1.DirectProperty));
            }
        }

        [Fact]
        public void DirectProperty_IsSet_Should_Throw()
        {
            using (UnitTestApplication.Start())
            {
                var target = new Class1();
                AssertThrowsOnDifferentThread(() => target.IsSet(Class1.DirectProperty));
            }
        }

        private class Class1 : MjonirObject
        {
            public static readonly StyledProperty<string> StyledProperty =
                MjonirProperty.Register<Class1, string>("Foo", "foodefault");

            public static readonly DirectProperty<Class1, string?> DirectProperty =
                MjonirProperty.RegisterDirect<Class1, string?>("Qux", _ => null, (o, v) => { });
        }
    }
}
