using System;
using Mjonir.Automation;
using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class ItemsControlAutomationPeerTests : ScopedTestBase
{
    [Theory]
    [InlineData(typeof(ItemsControl))]
    [InlineData(typeof(ComboBox))]
    [InlineData(typeof(TabControl))]
    [InlineData(typeof(TreeView))]
    [InlineData(typeof(TreeViewItem))]
    public void ItemsControl_Without_Scroller_Reports_Not_Scrollable(Type type)
    {
        var target = (ItemsControl)Activator.CreateInstance(type)!;
        var peer = ControlAutomationPeer.CreatePeerForElement(target);
        var provider = Assert.IsAssignableFrom<IScrollProvider>(peer);

        Assert.False(provider.HorizontallyScrollable);
        Assert.False(provider.VerticallyScrollable);
        Assert.Equal(ScrollPatternIdentifiers.NoScroll, provider.HorizontalScrollPercent);
        Assert.Equal(ScrollPatternIdentifiers.NoScroll, provider.VerticalScrollPercent);
    }
}
