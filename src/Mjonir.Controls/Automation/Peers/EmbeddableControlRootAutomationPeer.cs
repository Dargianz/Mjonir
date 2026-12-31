using System;
using Mjonir.Automation.Peers;
using Mjonir.Automation.Provider;
using Mjonir.Controls.Embedding;
using Mjonir.Platform;
using Mjonir.VisualTree;

namespace Mjonir.Controls.Automation.Peers
{
    public class EmbeddableControlRootAutomationPeer : ContentControlAutomationPeer, IEmbeddedRootProvider, IRootProvider
    {
        private readonly AutomationRootFocusTracker _focusTracker;

        public EmbeddableControlRootAutomationPeer(EmbeddableControlRoot owner) : base(owner)
        {
            _focusTracker = new AutomationRootFocusTracker(owner, () => FocusChanged?.Invoke(this, EventArgs.Empty));

            if (owner.IsVisible)
                _focusTracker.Start();
            else
                owner.Opened += OnOpened;
            owner.Closed += OnClosed;
        }

        public new EmbeddableControlRoot Owner => (EmbeddableControlRoot)base.Owner;

        ITopLevelImpl? IRootProvider.PlatformImpl => Owner.PlatformImpl;

        public event EventHandler? FocusChanged;

        public AutomationPeer? GetFocus() => _focusTracker.Focus is { } focus ? GetOrCreate(focus) : null;

        public AutomationPeer? GetPeerFromPoint(Point p)
        {
            var hit = Owner.GetVisualAt(p)?.FindAncestorOfType<Control>(includeSelf: true);

            if (hit is null)
                return null;

            var peer = GetOrCreate(hit);
            return peer;
        }

        private void OnOpened(object? sender, EventArgs e)
        {
            Owner.Opened -= OnOpened;
            _focusTracker.Start();
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            Owner.Closed -= OnClosed;
            _focusTracker.Stop();
        }

        private protected override Visual? GetVisualParent() => null;
    }
}
