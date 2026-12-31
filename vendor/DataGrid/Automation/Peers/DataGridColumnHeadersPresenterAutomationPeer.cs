using Mjonir.Automation.Peers;
using Mjonir.Controls.Primitives;

namespace Mjonir.Controls.Automation.Peers;

#if !DATAGRID_INTERNAL
public
#endif
class DataGridColumnHeadersPresenterAutomationPeer : ControlAutomationPeer
{
    public DataGridColumnHeadersPresenterAutomationPeer(DataGridColumnHeadersPresenter owner)
        : base(owner)
    {
    }

    public new DataGridColumnHeadersPresenter Owner => (DataGridColumnHeadersPresenter)base.Owner;

    protected override AutomationControlType GetAutomationControlTypeCore()
    {
        return AutomationControlType.Header;
    }

    protected override bool IsContentElementCore() => false;

    protected override bool IsControlElementCore() => true;
}
