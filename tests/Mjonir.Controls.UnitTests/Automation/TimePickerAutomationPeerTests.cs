using System;
using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class TimePickerAutomationPeerTests : ScopedTestBase
{
    [Fact]
    public void SetValue_Preserves_Style_Binding()
    {
        var target = new TimePicker();
        var peer = (IValueProvider)ControlAutomationPeer.CreatePeerForElement(target);
        var time = new TimeSpan(13, 37, 0);

        AutomationPeerAssert.PreservesStyleBinding(target, TimePicker.SelectedTimeProperty, null, time,
            () => peer.SetValue(time.ToString()));
    }
}
