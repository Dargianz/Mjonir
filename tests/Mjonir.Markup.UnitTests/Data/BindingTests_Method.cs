using Mjonir.Controls;
using Mjonir.Data;
using Mjonir.Input;
using Mjonir.Interactivity;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.UnitTests.Data
{
    public class BindingTests_Method : ScopedTestBase
    {
        [Fact]
        public void Binding_To_Private_Methods_Shouldnt_Work()
        {
            var vm = new TestClass();
            var target = new Button
            {
                DataContext = vm,
                [!Button.CommandProperty] = new Binding("MyMethod"),
            };
            target.RaiseEvent(new AccessKeyEventArgs("b", false));

            Assert.False(vm.IsSet);
        }


        class TestClass
        {
            public bool IsSet { get; set; }
            private void MyMethod() => IsSet = true;
        }
    }
}
