using Mjonir.Automation.Peers;
using Mjonir.Controls.Primitives;

namespace Mjonir.Controls.Automation.Peers
{
    public class ThumbAutomationPeer : ControlAutomationPeer
    {
        public ThumbAutomationPeer(Thumb owner) : base(owner) { }
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Thumb;
        protected override bool IsContentElementCore() => false;
    }
}
