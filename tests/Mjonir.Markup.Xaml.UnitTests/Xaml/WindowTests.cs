using Mjonir.Controls;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Markup.Xaml.UnitTests.Xaml
{
    public class WindowTests : XamlTestBase
    {
        [Fact]
        public void Can_Specify_TransparencyLevelHint()
        {
            using var app = UnitTestApplication.Start(TestServices.MockWindowingPlatform);
            var xaml = @"<Window xmlns='https://github.com/Dargianz/Mjonir' TransparencyLevelHint='Blur,Transparent,None'/>";

            var target = MjonirRuntimeXamlLoader.Parse<Window>(xaml);

            Assert.Equal(
                new[]
                {
                    WindowTransparencyLevel.Blur,
                    WindowTransparencyLevel.Transparent,
                    WindowTransparencyLevel.None,
                }, target.TransparencyLevelHint);
        }
    }
}
