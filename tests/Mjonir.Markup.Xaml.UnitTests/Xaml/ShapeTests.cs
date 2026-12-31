using Mjonir.Controls;
using Mjonir.Media;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class ShapeTests : XamlTestBase
    {
        [Fact]
        public void Can_Specify_DashStyle_In_XAML()
        {
            var xaml = @"
<Pen xmlns='https://github.com/Dargianz/Mjonir'>
    <Pen.DashStyle>
	    <DashStyle Offset='0' Dashes='1,3'/>
    </Pen.DashStyle>
</Pen>";

            var target = MjonirRuntimeXamlLoader.Parse<Pen>(xaml);

            Assert.NotNull(target);
        }
    }
}
