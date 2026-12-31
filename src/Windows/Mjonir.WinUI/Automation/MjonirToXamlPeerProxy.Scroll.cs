using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Provider;
using AvScroll = global::Mjonir.Automation.Provider.IScrollProvider;
using AvScrollAmount = global::Mjonir.Automation.Provider.ScrollAmount;

namespace Mjonir.WinUI.Automation;

internal sealed partial class MjonirToXamlPeerProxy : IScrollProvider, IScrollItemProvider
{
    bool IScrollProvider.HorizontallyScrollable => _peer.GetProvider<AvScroll>()?.HorizontallyScrollable ?? false;
    double IScrollProvider.HorizontalScrollPercent => _peer.GetProvider<AvScroll>()?.HorizontalScrollPercent ?? -1;
    double IScrollProvider.HorizontalViewSize => _peer.GetProvider<AvScroll>()?.HorizontalViewSize ?? 100;
    bool IScrollProvider.VerticallyScrollable => _peer.GetProvider<AvScroll>()?.VerticallyScrollable ?? false;
    double IScrollProvider.VerticalScrollPercent => _peer.GetProvider<AvScroll>()?.VerticalScrollPercent ?? -1;
    double IScrollProvider.VerticalViewSize => _peer.GetProvider<AvScroll>()?.VerticalViewSize ?? 100;

    void IScrollProvider.Scroll(ScrollAmount horizontalAmount, ScrollAmount verticalAmount)
        => _peer.GetProvider<AvScroll>()?.Scroll(ToMjonir(horizontalAmount), ToMjonir(verticalAmount));

    void IScrollProvider.SetScrollPercent(double horizontalPercent, double verticalPercent)
        => _peer.GetProvider<AvScroll>()?.SetScrollPercent(horizontalPercent, verticalPercent);

    void IScrollItemProvider.ScrollIntoView() => _peer.BringIntoView();

    private static AvScrollAmount ToMjonir(ScrollAmount amount) => amount switch
    {
        ScrollAmount.LargeDecrement => AvScrollAmount.LargeDecrement,
        ScrollAmount.SmallDecrement => AvScrollAmount.SmallDecrement,
        ScrollAmount.LargeIncrement => AvScrollAmount.LargeIncrement,
        ScrollAmount.SmallIncrement => AvScrollAmount.SmallIncrement,
        _ => AvScrollAmount.NoAmount,
    };
}
