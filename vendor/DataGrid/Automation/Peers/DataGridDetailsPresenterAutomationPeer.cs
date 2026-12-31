using Mjonir.Automation.Peers;
using Mjonir.Controls.Primitives;

namespace Mjonir.Controls.Automation.Peers;

#if !DATAGRID_INTERNAL
public
#endif
class DataGridDetailsPresenterAutomationPeer : ControlAutomationPeer
{
    public DataGridDetailsPresenterAutomationPeer(DataGridDetailsPresenter owner)
        : base(owner)
    {
    }

    public new DataGridDetailsPresenter Owner => (DataGridDetailsPresenter)base.Owner;
}
