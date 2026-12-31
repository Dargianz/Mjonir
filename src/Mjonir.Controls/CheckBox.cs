using Mjonir.Automation;
using Mjonir.Automation.Peers;
using Mjonir.Controls.Primitives;

namespace Mjonir.Controls
{
    /// <summary>
    /// A check box control.
    /// </summary>
    public class CheckBox : ToggleButton
    {
        static CheckBox()
        {
            AutomationProperties.ControlTypeOverrideProperty.OverrideDefaultValue<CheckBox>(AutomationControlType.CheckBox);
        }
    }
}
