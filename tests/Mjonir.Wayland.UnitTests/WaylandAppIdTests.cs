using Mjonir;
using Xunit;

namespace Mjonir.Wayland.UnitTests;

public class WaylandAppIdTests
{
    [Fact]
    public void WaylandPlatformOptions_CanSetAppId()
    {
        var options = new WaylandPlatformOptions
        {
            AppId = "org.avaloniaui.test"
        };

        Assert.Equal("org.avaloniaui.test", options.AppId);
    }
}
