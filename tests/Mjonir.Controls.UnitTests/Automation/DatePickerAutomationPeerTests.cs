using System;
using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.UnitTests;
using Xunit;

namespace Mjonir.Controls.UnitTests.Automation;

public class DatePickerAutomationPeerTests : ScopedTestBase
{
    [Fact]
    public void SetValue_Preserves_Style_Binding()
    {
        var target = new DatePicker();
        var peer = (IValueProvider)ControlAutomationPeer.CreatePeerForElement(target);
        var date = new DateTimeOffset(2026, 6, 5, 0, 0, 0, TimeSpan.Zero);

        AutomationPeerAssert.PreservesStyleBinding(
            target,
            DatePicker.SelectedDateProperty,
            null,
            date,
            () => peer.SetValue(date.ToString("O")));
    }
}
