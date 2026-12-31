using Mjonir.Automation.Peers;

namespace Mjonir.Controls.Automation.Peers
{
    public class ImageAutomationPeer : ControlAutomationPeer
    {
        public ImageAutomationPeer(Control owner) : base(owner)
        {
        }

        override protected string GetClassNameCore()
        {
            return "Image";
        }

        override protected AutomationControlType GetAutomationControlTypeCore()
        {
            return AutomationControlType.Image;
        }
    }
}
