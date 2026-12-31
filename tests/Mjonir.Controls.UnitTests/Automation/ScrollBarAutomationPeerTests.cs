using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.Controls.Primitives;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class ScrollBarAutomationPeerTests : ScopedTestBase
{
    [Fact]
    public void SetValue_Preserves_Style_Binding()
    {
        var target = new ScrollBar();
        var peer = (IRangeValueProvider)ControlAutomationPeer.CreatePeerForElement(target);

        AutomationPeerAssert.PreservesStyleBinding(target, RangeBase.ValueProperty, 10.0, 42.0, () => peer.SetValue(42));
    }
}
