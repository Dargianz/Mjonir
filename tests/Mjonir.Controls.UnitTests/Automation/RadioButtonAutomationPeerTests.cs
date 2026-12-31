using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.Controls.Primitives;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class RadioButtonAutomationPeerTests : ScopedTestBase
{
    [Fact]
    public void Select_Preserves_Style_Binding()
    {
        var target = new RadioButton();
        var peer = (ISelectionItemProvider)ControlAutomationPeer.CreatePeerForElement(target);

        AutomationPeerAssert.PreservesStyleBinding(target, ToggleButton.IsCheckedProperty, false, true, peer.Select);
    }
}
