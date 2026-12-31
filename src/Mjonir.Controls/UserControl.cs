using Mjonir.Automation.Peers;
using Mjonir.Controls.Automation.Peers;
using Mjonir.Styling;

namespace Mjonir.Controls
{
    /// <summary>
    /// Provides the base class for defining a new control that encapsulates related existing controls and provides its own logic.
    /// </summary>
    public class UserControl : ContentControl
    {
        protected override AutomationPeer OnCreateAutomationPeer() => new UserControlAutomationPeer(this);
    }
}
