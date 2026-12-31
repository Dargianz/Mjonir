using Mjonir.Reactive;
using Mjonir.Automation;
using Mjonir.Automation.Peers;

namespace Mjonir.Controls
{
    /// <summary>
    /// A selectable item in a <see cref="ComboBox"/>.
    /// </summary>
    public class ComboBoxItem : ListBoxItem
    {
        public ComboBoxItem()
        {
            this.GetObservable(ComboBoxItem.IsFocusedProperty)
                .Subscribe(focused =>
                {
                    if (focused)
                    {
                        (Parent as ComboBox)?.ItemFocused(this);
                    }
                });
        }

        static ComboBoxItem()
        {
            AutomationProperties.ControlTypeOverrideProperty.OverrideDefaultValue<ComboBoxItem>(AutomationControlType.ComboBoxItem);
        }
    }
}
