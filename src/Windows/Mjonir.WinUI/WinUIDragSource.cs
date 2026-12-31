using System.Threading.Tasks;
using global::Mjonir.Controls;
using global::Mjonir.Input;
using global::Mjonir.Input.Platform;
using global::Mjonir.Logging;

namespace Mjonir.WinUI;

/// <summary>
/// <see cref="IPlatformDragSource"/> implementation that initiates native WinUI
/// drags (via <see cref="Microsoft.UI.Xaml.UIElement.StartDragAsync"/>) for
/// content hosted inside an <see cref="MjonirSwapChainPanel"/>. WinUI only
/// permits starting a drag with a <see cref="Microsoft.UI.Input.PointerPoint"/>
/// captured during an active pointer interaction; the panel caches the most
/// recent pointer point (regardless of pointer id) and uses it to start the drag.
/// </summary>
internal sealed class WinUIDragSource : IPlatformDragSource
{
    public async Task<DragDropEffects> DoDragDropAsync(
        PointerPressedEventArgs triggerEvent,
        IDataTransfer dataTransfer,
        DragDropEffects allowedEffects)
    {
        // Resolve the panel that hosts the visual that started the drag.
        var topLevel = TopLevel.GetTopLevel(triggerEvent.Source as Visual);
        var panel = topLevel?.PlatformImpl is { } impl
            ? MjonirSwapChainPanel.GetPanelFor(impl)
            : null;

        if (panel is null)
        {
            Logger.TryGet(LogEventLevel.Warning, LogArea.WinUIPlatform)?.Log(this,
                "Could not resolve MjonirSwapChainPanel for drag source. " +
                "TopLevel={TopLevel}, PlatformImpl={PlatformImpl}.",
                topLevel?.GetType().Name ?? "null",
                topLevel?.PlatformImpl?.GetType().Name ?? "null");
            return DragDropEffects.None;
        }

        return await panel.StartOutgoingDragAsync(dataTransfer, allowedEffects);
    }
}
