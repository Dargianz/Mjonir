using Microsoft.UI.Xaml.Automation.Provider;
using AvInvoke = global::Mjonir.Automation.Provider.IInvokeProvider;

namespace Mjonir.WinUI.Automation;

internal sealed partial class MjonirToXamlPeerProxy : IInvokeProvider
{
    void IInvokeProvider.Invoke() => _peer.GetProvider<AvInvoke>()?.Invoke();
}
