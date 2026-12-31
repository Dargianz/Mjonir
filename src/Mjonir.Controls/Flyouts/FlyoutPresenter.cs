using Mjonir.Controls.Primitives;
using Mjonir.Input;
using Mjonir.LogicalTree;

namespace Mjonir.Controls
{
    public class FlyoutPresenter : ContentControl
    {
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                var host = this.FindLogicalAncestorOfType<Popup>();
                if (host != null)
                {
                    host.IsOpen = false;
                    e.Handled = true;
                }
            }

            base.OnKeyDown(e);
        }
    }
}
