using System.Threading.Tasks;
using Mjonir.Controls;

namespace Mjonir.Headless.UnitTests;

public class ServicesTests
{
    [Fact]
    public Task Can_Access_Screens() => TestSession.Run(() =>
    {
        var window = new Window();
        var screens = window.Screens;
        Assert.NotNull(screens);

        var currentScreenFromWindow = screens.ScreenFromWindow(window);
        var currentScreenFromVisual = screens.ScreenFromVisual(window);

        Assert.Same(currentScreenFromWindow, currentScreenFromVisual);
    });
}
