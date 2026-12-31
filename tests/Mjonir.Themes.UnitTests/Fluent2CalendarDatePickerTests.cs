using System;
using Mjonir.Controls;
using Mjonir.Themes.Fluent2;
using Mjonir.Themes.UnitTests.Utilities;
using Mjonir.Threading;
using Xunit;

namespace Mjonir.Themes.UnitTests;

public class Fluent2CalendarDatePickerTests() : ThemeTestBase(typeof(Fluent2Theme))
{
    [Theory]
    [InlineData(DensityStyle.Normal)]
    [InlineData(DensityStyle.Compact)]
    public void Height_Matches_TextBox(DensityStyle density)
    {
        var theme = Assert.IsType<Fluent2Theme>(CreateAttachedTheme());
        theme.DensityStyle = density;
        var textBox = new TextBox { Text = "Text" };
        var target = new CalendarDatePicker { SelectedDate = new DateTime(2026, 3, 14) };
        var window = new Window { Content = new StackPanel { Children = { textBox, target } } };
        window.Show();
        Dispatcher.UIThread.RunJobs(null, TestContext.Current.CancellationToken);

        Assert.Equal(textBox.Bounds.Height, target.Bounds.Height);
    }
}
