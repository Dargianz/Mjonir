using Mjonir.Controls;
using Mjonir.Controls.Presenters;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class IgnoredDirectivesTests : XamlTestBase
    {
        [Fact]
        public void Ignored_Directives_Should_Compile()
        {
            using (UnitTestApplication.Start(TestServices.StyledWindow))
            {
                const string xaml = @"
<Window xmlns='https://github.com/Dargianz/Mjonir'
        xmlns:sys='clr-namespace:System;assembly=netstandard'
        xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
    <TextBlock x:Name='target' x:FieldModifier='Public' Text='Foo'/>
</Window>";
                var window = (Window)MjonirRuntimeXamlLoader.Load(xaml);
                var target = window.GetControl<TextBlock>("target");

                window.ApplyTemplate();
                target.ApplyTemplate();

                Assert.Equal("Foo", target.Text);
            }
        }
    }
}
