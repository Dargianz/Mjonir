using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using global::Mjonir.Controls.Automation.Peers;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using AvPeer = global::Mjonir.Automation.Peers.AutomationPeer;
using XamlAutomationPeer = Microsoft.UI.Xaml.Automation.Peers.AutomationPeer;
using XamlRect = global::Windows.Foundation.Rect;

namespace Mjonir.WinUI.Automation;

/// <summary>
/// Wraps an Mjonir <see cref="AvPeer"/> so it can be exposed to Microsoft UI Automation
/// through WinUI XAML's automation infrastructure. Mirrors the role of
/// <c>Mjonir.Win32.Automation.AutomationNode</c> but for WinUI hosts.
/// </summary>
internal sealed partial class MjonirToXamlPeerProxy : XamlAutomationPeer
{
    private static readonly ConditionalWeakTable<AvPeer, MjonirToXamlPeerProxy> s_cache = new();
    private static long s_nextId;

    private readonly MjonirSwapChainPanelAutomationPeer _host;
    private readonly AvPeer _peer;
    private readonly bool _isEmbeddedRoot;
    private readonly string _uniqueId;

    private MjonirToXamlPeerProxy(AvPeer peer, MjonirSwapChainPanelAutomationPeer host)
    {
        _peer = peer;
        _host = host;
        _isEmbeddedRoot = peer is EmbeddableControlRootAutomationPeer;
        _uniqueId = "Mjonir.WinUI.Peer:" + System.Threading.Interlocked.Increment(ref s_nextId).ToString(
            System.Globalization.CultureInfo.InvariantCulture);
    }

    internal AvPeer Peer => _peer;

    public static MjonirToXamlPeerProxy GetOrCreate(AvPeer peer, MjonirSwapChainPanelAutomationPeer host)
    {
        return s_cache.GetValue(peer, p => new MjonirToXamlPeerProxy(p, host));
    }

    internal static MjonirToXamlPeerProxy? TryGet(AvPeer? peer)
    {
        if (peer is null)
            return null;
        return s_cache.TryGetValue(peer, out var proxy) ? proxy : null;
    }

    protected override IList<XamlAutomationPeer> GetChildrenCore()
    {
        var list = new List<XamlAutomationPeer>();
        var children = _peer.GetChildren();
        if (children is null)
            return list;

        foreach (var child in children)
        {
            var childProxy = GetOrCreate(child, _host);
            childProxy.SetParent(this);
            list.Add(childProxy);
        }

        return list;
    }

    protected override string GetClassNameCore() => _peer.GetClassName() ?? string.Empty;

    protected override string GetNameCore() => _peer.GetName() ?? string.Empty;

    protected override string GetAutomationIdCore() => _peer.GetAutomationId() ?? string.Empty;

    protected override string GetHelpTextCore() => _peer.GetHelpText() ?? string.Empty;

    protected override string GetAcceleratorKeyCore() => _peer.GetAcceleratorKey() ?? string.Empty;

    protected override string GetAccessKeyCore() => _peer.GetAccessKey() ?? string.Empty;

    protected override string GetItemStatusCore() => _peer.GetItemStatus() ?? string.Empty;

    protected override string GetItemTypeCore() => _peer.GetItemType() ?? string.Empty;

    protected override string GetLocalizedControlTypeCore()
        => _peer.GetLocalizedControlType() ?? base.GetLocalizedControlTypeCore();

    protected override AutomationControlType GetAutomationControlTypeCore()
        => ControlTypeMap.ToXaml(_peer.GetAutomationControlType());

    protected override XamlRect GetBoundingRectangleCore()
    {
        var rect = _peer.GetBoundingRectangle();
        if (rect.Width <= 0 && rect.Height <= 0)
            return default;

        var (screenX, screenY, w, h) = _host.TransformMjonirRectToScreen(rect);
        return new XamlRect(screenX, screenY, w, h);
    }

    protected override bool HasKeyboardFocusCore() => _peer.HasKeyboardFocus();

    protected override bool IsKeyboardFocusableCore() => _peer.IsKeyboardFocusable();

    protected override bool IsEnabledCore() => _peer.IsEnabled();

    // Collapse the redundant Pane → Pane: the embedded root sits beneath the
    // panel's own peer and adds nothing to the screen reader's view.
    protected override bool IsContentElementCore() => !_isEmbeddedRoot && _peer.IsContentElement();

    protected override bool IsControlElementCore() => !_isEmbeddedRoot && _peer.IsControlElement();

    protected override bool IsOffscreenCore() => _peer.IsOffscreen();

    protected override bool IsPasswordCore() => _peer.IsPassword();

    protected override void SetFocusCore() => _peer.SetFocus();

    protected override object GetPatternCore(PatternInterface patternInterface)
    {
        return patternInterface switch
        {
            PatternInterface.Invoke
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IInvokeProvider>() is not null => this,
            PatternInterface.Toggle
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IToggleProvider>() is not null => this,
            PatternInterface.Value
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IValueProvider>() is not null => this,
            PatternInterface.RangeValue
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IRangeValueProvider>() is not null => this,
            PatternInterface.Scroll
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IScrollProvider>() is not null => this,
            // Every peer supports BringIntoView, so ScrollItem is always available.
            PatternInterface.ScrollItem => this,
            PatternInterface.Selection
                when _peer.GetProvider<global::Mjonir.Automation.Provider.ISelectionProvider>() is not null => this,
            PatternInterface.SelectionItem
                when _peer.GetProvider<global::Mjonir.Automation.Provider.ISelectionItemProvider>() is not null => this,
            PatternInterface.ExpandCollapse
                when _peer.GetProvider<global::Mjonir.Automation.Provider.IExpandCollapseProvider>() is not null => this,
            _ => null!,
        };
    }
}
