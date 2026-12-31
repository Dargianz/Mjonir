using Mjonir.Automation;
using Mjonir.Automation.Peers;

namespace Mjonir.Controls.Automation.Peers;

public class UserControlAutomationPeer : ControlAutomationPeer
{
    public UserControlAutomationPeer(UserControl owner)
        : base(owner)
    {
    }
    
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Custom;
}
