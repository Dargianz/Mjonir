using System.Linq;
using Mjonir.Controls;
using Mjonir.Controls.Presenters;
using Mjonir.Media;
using Mjonir.Themes.Fluent2;
using Mjonir.Themes.UnitTests.Utilities;
using Mjonir.Threading;
using Mjonir.VisualTree;
using Xunit;

namespace Mjonir.Themes.UnitTests;

public class Fluent2ContentPageTests() : ThemeTestBase(typeof(Fluent2Theme))
{
    [Fact]
    public void Page_Background_Wraps_The_Command_Bar_Presenters()
    {
        CreateAttachedTheme();
        var background = new SolidColorBrush(Colors.Lime);
        var target = new ContentPage
        {
            Background = background,
            TopCommandBar = new Border(),
            BottomCommandBar = new Border(),
        };
        var window = new Window { Content = target };
        window.Show();
        Dispatcher.UIThread.RunJobs(null, TestContext.Current.CancellationToken);

        var presenters = target.GetVisualDescendants().OfType<ContentPresenter>()
            .Where(x => x.Name is "PART_TopCommandBar" or "PART_BottomCommandBar")
            .ToList();

        Assert.Equal(2, presenters.Count);

        foreach (var presenter in presenters)
        {
            Assert.Contains(presenter.GetVisualAncestors(), x =>
                x is Border border
                && ReferenceEquals(border.Background, background)
                && x.Parent == target);
        }
    }
}
