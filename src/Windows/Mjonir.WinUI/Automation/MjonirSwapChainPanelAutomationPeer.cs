using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using global::Mjonir.Automation.Provider;
using Microsoft.UI.Xaml.Automation.Peers;
using AvPeer = global::Mjonir.Automation.Peers.AutomationPeer;
using AvControlPeer = global::Mjonir.Automation.Peers.ControlAutomationPeer;
using XamlAutomationPeer = Microsoft.UI.Xaml.Automation.Peers.AutomationPeer;
using XamlPoint = global::Windows.Foundation.Point;
using AvPoint = global::Mjonir.Point;
using AvRect = global::Mjonir.Rect;

namespace Mjonir.WinUI.Automation;

internal sealed partial class MjonirSwapChainPanelAutomationPeer : FrameworkElementAutomationPeer
{
    private readonly MjonirSwapChainPanel _panel;
    private IEmbeddedRootProvider? _embeddedRoot;
    private AvPeer? _embeddedRootPeer;

    public MjonirSwapChainPanelAutomationPeer(MjonirSwapChainPanel panel) : base(panel)
    {
        _panel = panel;
    }

    internal MjonirSwapChainPanel Panel => _panel;

    protected override string GetClassNameCore() => nameof(MjonirSwapChainPanel);

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Pane;

    protected override IList<XamlAutomationPeer> GetChildrenCore()
    {
        var list = base.GetChildrenCore() ?? new List<XamlAutomationPeer>();

        if (TryGetEmbeddedRootPeer() is { } rootPeer)
        {
            var proxy = MjonirToXamlPeerProxy.GetOrCreate(rootPeer, this);
            proxy.SetParent(this);
            list.Add(proxy);
        }

        return list;
    }

    protected override object GetFocusedElementCore()
    {
        EnsureSubscribed();
        var focused = _embeddedRoot?.GetFocus();
        return focused is null
            ? base.GetFocusedElementCore()
            : MjonirToXamlPeerProxy.GetOrCreate(focused, this);
    }

    protected override object GetElementFromPointCore(XamlPoint point)
    {
        EnsureSubscribed();
        var hit = _embeddedRoot?.GetPeerFromPoint(new AvPoint(point.X, point.Y));
        return hit is null
            ? base.GetElementFromPointCore(point)
            : MjonirToXamlPeerProxy.GetOrCreate(hit, this);
    }

    /// <summary>
    /// Translate an Mjonir rectangle (in embedded-root coordinates) to screen pixels.
    /// </summary>
    internal (double x, double y, double width, double height) TransformMjonirRectToScreen(AvRect rect)
    {
        var transform = _panel.TransformToVisual(null);
        var topLeft = transform.TransformPoint(new XamlPoint(rect.X, rect.Y));
        var bottomRight = transform.TransformPoint(new XamlPoint(rect.Right, rect.Bottom));

        var xamlRoot = _panel.XamlRoot;
        var scale = xamlRoot?.RasterizationScale ?? 1.0;

        var x = topLeft.X * scale;
        var y = topLeft.Y * scale;
        var w = (bottomRight.X - topLeft.X) * scale;
        var h = (bottomRight.Y - topLeft.Y) * scale;

        if (xamlRoot?.ContentIslandEnvironment is { } island)
        {
            var hwnd = Microsoft.UI.Win32Interop.GetWindowFromWindowId(island.AppWindowId);
            if (hwnd != IntPtr.Zero)
            {
                var pt = new POINT { x = 0, y = 0 };
                if (ClientToScreen(hwnd, ref pt))
                {
                    x += pt.x;
                    y += pt.y;
                }
            }
        }

        return (x, y, w, h);
    }

    private AvPeer? TryGetEmbeddedRootPeer()
    {
        EnsureSubscribed();
        return _embeddedRootPeer;
    }

    private void EnsureSubscribed()
    {
        if (_embeddedRootPeer is not null)
            return;

        var root = _panel.GetEmbeddedRootForAutomation();
        if (root is null)
            return;

        _embeddedRootPeer = AvControlPeer.CreatePeerForElement(root);
        _embeddedRoot = _embeddedRootPeer.GetProvider<IEmbeddedRootProvider>();

        if (_embeddedRoot is not null)
            _embeddedRoot.FocusChanged += OnEmbeddedFocusChanged;
    }

    private void OnEmbeddedFocusChanged(object? sender, EventArgs e)
    {
        if (!ListenerExists(AutomationEvents.AutomationFocusChanged))
            return;

        var focused = _embeddedRoot?.GetFocus();
        if (focused is null)
            return;

        var proxy = MjonirToXamlPeerProxy.GetOrCreate(focused, this);
        proxy.RaiseAutomationEvent(AutomationEvents.AutomationFocusChanged);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int x;
        public int y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
}
