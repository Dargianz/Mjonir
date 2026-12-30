using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ShadUI;

/// <summary>Automatically hosts the ShadUI keyboard for editable text fields in Android browsers.</summary>
public static class AndroidOnScreenKeyboard
{
    /// <summary>Controls whether a field uses the automatic Android browser keyboard.</summary>
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<TextBox, bool>("IsEnabled", typeof(AndroidOnScreenKeyboard), true);

    private static readonly ConditionalWeakTable<TopLevel, KeyboardHost> Hosts = new();
    private static bool _initialized;

    /// <summary>Gets whether the field allows automatic keyboard hosting.</summary>
    public static bool GetIsEnabled(TextBox field) => field.GetValue(IsEnabledProperty);

    /// <summary>Sets whether the field allows automatic keyboard hosting.</summary>
    public static void SetIsEnabled(TextBox field, bool value) => field.SetValue(IsEnabledProperty, value);

    /// <summary>Reports whether ShadUI handles touch text entry for an attached field.</summary>
    public static bool IsManaged(TextBox field) =>
        _initialized && GetIsEnabled(field) && !field.IsReadOnly && field.IsEffectivelyEnabled &&
        OverlayLayer.GetOverlayLayer(field) is not null;

    internal static void Initialize()
    {
        if (_initialized || !OperatingSystem.IsBrowser() || !DetectAndroid()) return;
        _initialized = true;

        InputElement.PointerPressedEvent.AddClassHandler<TextBox>((field, args) =>
        {
            if (args.Pointer.Type == PointerType.Touch && IsManaged(field) &&
                TopLevel.GetTopLevel(field) is { } root && OverlayLayer.GetOverlayLayer(field) is { } layer)
                Hosts.GetValue(root, _ => new KeyboardHost(root, layer)).BeginTouch(field);
        }, RoutingStrategies.Tunnel, handledEventsToo: true);

        InputElement.TappedEvent.AddClassHandler<TextBox>((field, args) =>
        {
            if (args.Pointer.Type == PointerType.Touch && IsManaged(field) &&
                TopLevel.GetTopLevel(field) is { } root && Hosts.TryGetValue(root, out var host))
                host.CompleteTouch(field);
        }, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    [SupportedOSPlatform("browser")]
    private static bool DetectAndroid()
    {
        using var navigator = JSHost.GlobalThis.GetPropertyAsJSObject("navigator");
        using var hints = navigator?.GetPropertyAsJSObject("userAgentData");
        var platform = hints?.GetPropertyAsString("platform");
        return !string.IsNullOrEmpty(platform)
            ? platform.Equals("Android", StringComparison.OrdinalIgnoreCase)
            : navigator?.GetPropertyAsString("userAgent")?.Contains("Android", StringComparison.OrdinalIgnoreCase) == true;
    }

    private sealed class KeyboardHost
    {
        private readonly TopLevel _root;
        private readonly OverlayLayer _layer;
        private readonly OnScreenKeyboard _keyboard = new() { IsVisible = false };
        private IDisposable? _padding;
        private double _reservedHeight;
        private TextBox? _pending;
        private int _touchGeneration;
        private IDisposable? _pendingInputMethod;
        private IDisposable? _activeInputMethod;

        public KeyboardHost(TopLevel root, OverlayLayer layer)
        {
            _root = root;
            _layer = layer;
            _keyboard.DoneRequested += (_, _) => Hide();
            Canvas.SetBottom(_keyboard, 0);
            _layer.Children.Add(_keyboard);
            _layer.SizeChanged += LayerSizeChanged;
            _layer.DetachedFromVisualTree += LayerDetached;
            _root.LostFocus += OnLostFocus;
        }

        public void BeginTouch(TextBox field)
        {
            CancelPending();
            _pending = field;
            _touchGeneration++;
            if (field != _keyboard.Target)
                _pendingInputMethod = field.SetValue(InputMethod.IsInputMethodEnabledProperty, false, BindingPriority.Animation);
            field.PointerReleased += OnTouchEnded;
            field.PointerCaptureLost += OnTouchEnded;
            field.DetachedFromVisualTree += OnTouchEnded;
        }

        public void CompleteTouch(TextBox field)
        {
            if (_pending != field || (!field.IsFocused && !field.Focus(NavigationMethod.Pointer))) return;
            if (_keyboard.Target != field)
            {
                if (_keyboard.Target is { } previous)
                    previous.DetachedFromVisualTree -= OnTargetDetached;
                _activeInputMethod?.Dispose();
                _activeInputMethod = _pendingInputMethod;
                _pendingInputMethod = null;
                field.DetachedFromVisualTree += OnTargetDetached;
                _keyboard.Target = field;
            }
            CancelPending();
            _keyboard.IsVisible = true;
            UpdateLayout();
            Dispatcher.UIThread.Post(() =>
            {
                if (_keyboard.Target == field)
                    field.BringIntoView();
            }, DispatcherPriority.Loaded);
        }

        private void OnTouchEnded(object? sender, EventArgs args)
        {
            var generation = _touchGeneration;
            Dispatcher.UIThread.Post(() =>
            {
                if (sender == _pending && generation == _touchGeneration)
                {
                    CancelPending();
                    CheckFocus();
                }
            }, DispatcherPriority.Input);
        }

        private void OnLostFocus(object? sender, RoutedEventArgs args) =>
            Dispatcher.UIThread.Post(CheckFocus, DispatcherPriority.Input);

        private void CheckFocus()
        {
            if (_keyboard.Target is { } target && !target.IsFocused && _pending is null)
                Close();
        }

        private void OnTargetDetached(object? sender, VisualTreeAttachmentEventArgs args) => Close();

        private void LayerSizeChanged(object? sender, SizeChangedEventArgs args) => UpdateLayout();

        private void CancelPending()
        {
            if (_pending is { } field)
            {
                field.PointerReleased -= OnTouchEnded;
                field.PointerCaptureLost -= OnTouchEnded;
                field.DetachedFromVisualTree -= OnTouchEnded;
            }
            _pending = null;
            _pendingInputMethod?.Dispose();
            _pendingInputMethod = null;
        }

        private void UpdateLayout()
        {
            if (!_keyboard.IsVisible || _layer.Bounds.Width <= 0 || _layer.Bounds.Height <= 0) return;
            var size = _layer.Bounds.Size;
            _keyboard.Width = size.Width;
            _keyboard.KeyHeight = Math.Clamp((size.Height * 0.48 - 28) / 5, 24, 42);
            _keyboard.Measure(new Size(size.Width, double.PositiveInfinity));
            var height = _keyboard.DesiredSize.Height;
            if (_reservedHeight == height) return;
            _padding?.Dispose();
            var padding = _root.Padding;
            _padding = _root.SetValue(TemplatedControl.PaddingProperty,
                new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom + height),
                BindingPriority.Animation);
            _reservedHeight = height;
        }

        private void Hide()
        {
            _keyboard.IsVisible = false;
            _padding?.Dispose();
            _padding = null;
            _reservedHeight = 0;
        }

        private void Close()
        {
            CancelPending();
            if (_keyboard.Target is { } field)
                field.DetachedFromVisualTree -= OnTargetDetached;
            _keyboard.Target = null;
            Hide();
            _activeInputMethod?.Dispose();
            _activeInputMethod = null;
        }

        private void LayerDetached(object? sender, VisualTreeAttachmentEventArgs args)
        {
            Close();
            _layer.SizeChanged -= LayerSizeChanged;
            _layer.DetachedFromVisualTree -= LayerDetached;
            _root.LostFocus -= OnLostFocus;
            Hosts.Remove(_root);
        }
    }
}
