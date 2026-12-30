using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IconPath = Avalonia.Controls.Shapes.Path;

namespace ShadUI;

/// <summary>The two primary layouts of an <see cref="OnScreenKeyboard"/>.</summary>
public enum OnScreenKeyboardMode
{
    /// <summary>QWERTY, with a number row and long-press alternatives.</summary>
    Letters,
    /// <summary>Numbers and two pages of punctuation and symbols.</summary>
    Symbols
}

/// <summary>A dockable touch keyboard that edits an Avalonia <see cref="TextBox"/>.</summary>
public sealed partial class OnScreenKeyboard : UserControl
{
    private const double AlternativeKeyHeight = 30;
    private const double AlternativesFrameSize = 6;
    private const double AlternativesGap = 4;

    /// <summary>Defines <see cref="Target"/>.</summary>
    public static readonly StyledProperty<TextBox?> TargetProperty =
        AvaloniaProperty.Register<OnScreenKeyboard, TextBox?>(nameof(Target));

    /// <summary>Defines <see cref="NextTarget"/>.</summary>
    public static readonly StyledProperty<TextBox?> NextTargetProperty =
        AvaloniaProperty.Register<OnScreenKeyboard, TextBox?>(nameof(NextTarget));

    /// <summary>Defines <see cref="Mode"/>.</summary>
    public static readonly StyledProperty<OnScreenKeyboardMode> ModeProperty =
        AvaloniaProperty.Register<OnScreenKeyboard, OnScreenKeyboardMode>(nameof(Mode));

    /// <summary>Defines <see cref="KeyHeight"/>.</summary>
    public static readonly StyledProperty<double> KeyHeightProperty =
        AvaloniaProperty.Register<OnScreenKeyboard, double>(nameof(KeyHeight), 42,
            validate: value => double.IsFinite(value) && value > 0);

    private static readonly string[][] Letters =
        [["1","2","3","4","5","6","7","8","9","0"], ["q","w","e","r","t","y","u","i","o","p"],
         ["a","s","d","f","g","h","j","k","l"], ["","z","x","c","v","b","n","m",""], ["",","," ",".",""]];
    private static readonly string[][] Symbols =
        [Letters[0], ["@","#","$","%","&","-","+","(",")","/"], ["~","^","*","=","_","[","]","{","}"],
         ["","!","?",":",";","'","\"","\\",""], Letters[4]];
    private static readonly string[][] MoreSymbols =
        [Letters[0], ["€","£","¥","¢","©","®","™","°","•","…"], ["±","×","÷","≠","≈","≤","≥","√","∞"],
         ["","<",">","|","§","“","”","`",""], Letters[4]];
    private static readonly Dictionary<string, string[]> AlternativesByKey = new()
    {
        ["a"] = ["á","à","â","ä","ã","å","æ"], ["c"] = ["ç","ć","č"], ["e"] = ["é","è","ê","ë","ē"],
        ["i"] = ["í","ì","î","ï","ī"], ["n"] = ["ñ","ń"], ["o"] = ["ó","ò","ô","ö","õ","ø","œ"],
        ["s"] = ["ś","š","ß"], ["u"] = ["ú","ù","û","ü","ū"], ["y"] = ["ý","ÿ"], ["z"] = ["ź","ż","ž"],
        ["."] = ["…","?","!"], ["-"] = ["–","—","−"], ["$"] = ["€","£","¥","¢"]
    };
    private static readonly Dictionary<string, string[]> LetterAlternatives = BuildLetterAlternatives();
    private static readonly Geometry ShiftIcon = Geometry.Parse("M2 10 L10 2 L18 10 H14 V18 H6 V10 Z");
    private static readonly Geometry CapsLockIcon = Geometry.Parse("M2 9 L10 1 L18 9 H14 V14 H6 V9 Z M6 18 H14");
    private static readonly Geometry BackspaceIcon = Geometry.Parse(
        "M1 10 L7 3 H19 V17 H7 Z M10 7 L15 13 M15 7 L10 13");
    private static readonly Geometry ReturnIcon = Geometry.Parse("M19 3 V12 H2 M8 6 L2 12 L8 18");

    private readonly List<KeyButton> _keys = [];
    private readonly DispatcherTimer _hold = new();
    private readonly ControlTheme _keyTheme;
    private TextBox? _observedTarget;
    private KeyButton? _pressedKey;
    private TextBox? _pressTarget;
    private IPointer? _pointer;
    private bool _holdTriggered;
    private bool _moreSymbols;
    private bool _shift;
    private bool _capsLock;
    private long _lastShiftTap;

    /// <summary>Creates an on-screen keyboard with matching key geometry in both layouts.</summary>
    public OnScreenKeyboard()
    {
        InitializeComponent();
        _keyTheme = (ControlTheme)Resources["OnScreenKeyboardKeyTheme"]!;
        BuildKeys();
        _hold.Tick += OnHold;
        RefreshKeys();
    }

    /// <summary>The field that owns keyboard input. Set this on field handoff.</summary>
    public TextBox? Target { get => GetValue(TargetProperty); set => SetValue(TargetProperty, value); }

    /// <summary>An optional next field for the single-line action key.</summary>
    public TextBox? NextTarget { get => GetValue(NextTargetProperty); set => SetValue(NextTargetProperty, value); }

    /// <summary>The active keyboard layout.</summary>
    public OnScreenKeyboardMode Mode { get => GetValue(ModeProperty); set => SetValue(ModeProperty, value); }

    /// <summary>Height of a main keyboard key, in device-independent pixels.</summary>
    public double KeyHeight { get => GetValue(KeyHeightProperty); set => SetValue(KeyHeightProperty, value); }

    /// <summary>Raised for a single-line field when there is no editable next field.</summary>
    public event EventHandler? DoneRequested;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ObserveTarget(Target);
        RefreshKeys();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelPress();
        ObserveTarget(null);
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_keys is not { Count: > 0 }) return;
        if (change.Property == TargetProperty || change.Property == ModeProperty ||
            change.Property == IsVisibleProperty || change.Property == IsEnabledProperty)
        {
            CancelPress();
            if (change.Property == TargetProperty && this.IsAttachedToVisualTree()) ObserveTarget(Target);
            if (change.Property == ModeProperty) _moreSymbols = false;
            RefreshKeys();
        }
        else if (change.Property == NextTargetProperty || change.Property == KeyHeightProperty)
        {
            RefreshKeys();
        }
    }

    private void ObserveTarget(TextBox? target)
    {
        if (_observedTarget != null) _observedTarget.PropertyChanged -= TargetChanged;
        _observedTarget = target;
        if (_observedTarget != null) _observedTarget.PropertyChanged += TargetChanged;
    }

    private void TargetChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.AcceptsReturnProperty || e.Property == TextBox.IsReadOnlyProperty ||
            e.Property == IsEffectivelyEnabledProperty)
        {
            if (!IsEditable(Target)) CancelPress();
            RefreshKeys();
        }
    }

    private void BuildKeys()
    {
        for (var row = 0; row < Letters.Length; row++)
        {
            var grid = new Grid { ColumnSpacing = 4 };
            if (row == 2) grid.Margin = new Thickness(12, 0);
            KeyRows.Children.Add(grid);
            for (var column = 0; column < Letters[row].Length; column++)
            {
                var weight = row switch
                {
                    3 when column is 0 or 8 => 1.4,
                    4 when column is 0 or 4 => 1.6,
                    4 when column == 2 => 4.5,
                    _ => 1
                };
                grid.ColumnDefinitions.Add(new ColumnDefinition(weight, GridUnitType.Star));
                var key = new KeyButton(this, row, column) { Theme = _keyTheme, Focusable = false };
                Grid.SetColumn(key, column);
                grid.Children.Add(key);
                _keys.Add(key);
            }
        }
    }

    private void RefreshKeys()
    {
        var letters = Mode == OnScreenKeyboardMode.Letters;
        var layout = letters ? Letters : _moreSymbols ? MoreSymbols : Symbols;
        foreach (var key in _keys)
        {
            key.Height = KeyHeight;
            key.IsEnabled = IsEditable(Target);
            key.Text = layout[key.Row][key.Column];
            key.Action = KeyAction.Text;
            string label;
            string? name = null;
            Geometry? icon = null;
            if (key.Row == 3 && key.Column == 0)
            {
                key.Action = KeyAction.ShiftOrPage;
                label = letters ? _capsLock ? "⇪" : "⇧" : _moreSymbols ? "2/2" : "1/2";
                name = letters ? _capsLock ? "Caps lock" : "Shift" : "Switch symbol page";
                if (letters) icon = _capsLock ? CapsLockIcon : ShiftIcon;
            }
            else if (key.Row == 3 && key.Column == 8)
            {
                key.Action = KeyAction.Backspace;
                label = "⌫";
                name = "Backspace";
                icon = BackspaceIcon;
            }
            else if (key.Row == 4 && key.Column == 0)
            {
                key.Action = KeyAction.SwitchMode;
                label = letters ? "?123" : "ABC";
                name = letters ? "Numbers and symbols" : "Letters";
            }
            else if (key.Row == 4 && key.Column == 4)
            {
                key.Action = KeyAction.Return;
                label = Target?.AcceptsReturn == true ? "↵" : CanAdvance() ? "Next" : "Done";
                name = label == "↵" ? "Return" : label;
                if (label == "↵") icon = ReturnIcon;
            }
            else
            {
                label = letters && (_shift || _capsLock) ? key.Text.ToUpperInvariant() : key.Text;
                key.Text = label;
                if (label == " ") name = "Space";
            }
            key.SetLabel(label, icon);
            key.Tag = GetAlternatives(key) is { } options ? FormatAlternative(options[0]) : null;
            key.Classes.Set("utility", key.Action == KeyAction.SwitchMode || label.Length > 2);
            key.Classes.Set("action", key.Action == KeyAction.Return);
            key.Classes.Set("selected", key.Action == KeyAction.ShiftOrPage && letters && (_shift || _capsLock));
            AutomationProperties.SetName(key, name ?? label);
        }
    }

    private void Press(KeyButton key, PointerPressedEventArgs e)
    {
        if (_pointer != null || !IsEditable(Target) || !e.GetCurrentPoint(key).Properties.IsLeftButtonPressed) return;
        CloseAlternatives();
        _pressedKey = key;
        _pressTarget = Target;
        _pointer = e.Pointer;
        _holdTriggered = false;
        key.Classes.Set("held", true);
        e.Pointer.Capture(key);
        if (key.Action == KeyAction.Backspace || GetAlternatives(key) != null)
        {
            _hold.Interval = TimeSpan.FromMilliseconds(420);
            _hold.Start();
        }
        e.Handled = true;
    }

    private void Release(KeyButton key, PointerReleasedEventArgs e)
    {
        if (key != _pressedKey || e.Pointer != _pointer) return;
        var target = _pressTarget;
        var held = _holdTriggered;
        var inside = new Rect(key.Bounds.Size).Contains(e.GetPosition(key));
        var selected = held ? FindAlternative(key, e) : null;
        CancelPress();
        e.Handled = true;
        if (target != Target || !IsEditable(target)) return;
        if (selected != null) Activate(selected, target!);
        else if (inside && (!held || key.Action == KeyAction.Text)) Activate(key, target!);
    }

    private void Move(KeyButton key, PointerEventArgs e)
    {
        if (key != _pressedKey || e.Pointer != _pointer || !_holdTriggered || !Alternatives.IsVisible) return;
        var selected = FindAlternative(key, e);
        foreach (var child in AlternativeKeys.Children)
            child.Classes.Set("selected", child == selected);
    }

    private void OnHold(object? sender, EventArgs e)
    {
        if (_pressedKey == null || _pressTarget != Target || !IsEditable(_pressTarget))
        {
            CancelPress();
            return;
        }
        _holdTriggered = true;
        if (_pressedKey.Action == KeyAction.Backspace)
        {
            Backspace(_pressTarget!);
            _hold.Interval = TimeSpan.FromMilliseconds(65);
        }
        else
        {
            _hold.Stop();
            OpenAlternatives(_pressedKey);
        }
    }

    private void CancelPress()
    {
        _hold.Stop();
        _pressedKey?.Classes.Set("held", false);
        var key = _pressedKey;
        var pointer = _pointer;
        _pressedKey = null;
        _pointer = null;
        _pressTarget = null;
        CloseAlternatives();
        if (key != null && pointer?.Captured == key) pointer.Capture(null);
    }

    private static Dictionary<string, string[]> BuildLetterAlternatives()
    {
        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        for (var row = 1; row <= 3; row++)
        {
            for (var column = 0; column < Letters[row].Length; column++)
            {
                var letter = Letters[row][column];
                if (letter.Length == 0) continue;
                var symbol = Symbols[row][column];
                result[letter] = AlternativesByKey.TryGetValue(letter, out var accents)
                    ? [symbol, .. accents]
                    : [symbol];
            }
        }
        return result;
    }

    private string[]? GetAlternatives(KeyButton key)
    {
        if (key.Action != KeyAction.Text) return null;
        if (Mode == OnScreenKeyboardMode.Letters && LetterAlternatives.TryGetValue(key.Text, out var options))
            return options;
        return AlternativesByKey.GetValueOrDefault(key.Text);
    }

    private string FormatAlternative(string option) =>
        Mode == OnScreenKeyboardMode.Letters && (_shift || _capsLock) ? option.ToUpperInvariant() : option;

    private void OpenAlternatives(KeyButton key)
    {
        var options = GetAlternatives(key);
        if (options == null || key.TranslatePoint(default, AlternativesLayer) is not { } position) return;
        AlternativeKeys.Children.Clear();
        var chromeWidth = AlternativesFrameSize + (options.Length - 1) * 2;
        var keyWidth = Math.Min(42, (AlternativesLayer.Bounds.Width - chromeWidth) / options.Length);
        if (keyWidth <= 0) return;
        foreach (var option in options)
        {
            var text = FormatAlternative(option);
            var button = new KeyButton(this, -1, -1)
            {
                Theme = _keyTheme, Text = text, Content = text, Action = KeyAction.Alternative,
                Focusable = false, Width = keyWidth, Height = AlternativeKeyHeight
            };
            AutomationProperties.SetName(button, text);
            AlternativeKeys.Children.Add(button);
        }
        AlternativeKeys.Children[0].Classes.Set("selected", true);
        var width = keyWidth * options.Length + chromeWidth;
        var height = AlternativeKeyHeight + AlternativesFrameSize;
        var top = position.Y - height - AlternativesGap;
        if (top < 0) top = position.Y + key.Bounds.Height + AlternativesGap;
        Canvas.SetLeft(Alternatives, Math.Clamp(position.X + key.Bounds.Width / 2 - width / 2,
            0, Math.Max(0, AlternativesLayer.Bounds.Width - width)));
        Canvas.SetTop(Alternatives, Math.Clamp(top, 0, Math.Max(0, AlternativesLayer.Bounds.Height - height)));
        Alternatives.IsVisible = true;
    }

    private KeyButton? FindAlternative(KeyButton key, PointerEventArgs e)
    {
        if (!Alternatives.IsVisible) return null;
        if (new Rect(key.Bounds.Size).Contains(e.GetPosition(key)))
            return (KeyButton)AlternativeKeys.Children[0];
        var position = e.GetPosition(AlternativesLayer);
        foreach (var child in AlternativeKeys.Children)
            if (child is KeyButton button && button.TranslatePoint(default, AlternativesLayer) is { } start &&
                new Rect(start, button.Bounds.Size).Contains(position)) return button;
        return null;
    }

    private void CloseAlternatives() => Alternatives.IsVisible = false;

    private static bool IsEditable(TextBox? target) => target is { IsReadOnly: false, IsEffectivelyEnabled: true };

    private bool CanAdvance() => NextTarget != Target && IsEditable(NextTarget);

    private void Activate(KeyButton key, TextBox target)
    {
        CloseAlternatives();
        switch (key.Action)
        {
            case KeyAction.SwitchMode:
                SetCurrentValue(ModeProperty, Mode == OnScreenKeyboardMode.Letters
                    ? OnScreenKeyboardMode.Symbols : OnScreenKeyboardMode.Letters);
                return;
            case KeyAction.ShiftOrPage:
                if (Mode == OnScreenKeyboardMode.Symbols) _moreSymbols = !_moreSymbols;
                else ToggleShift();
                RefreshKeys();
                return;
            case KeyAction.Backspace:
                Backspace(target);
                return;
            case KeyAction.Return:
                if (target.AcceptsReturn) Insert(target, target.NewLine);
                else if (CanAdvance())
                {
                    var next = NextTarget!;
                    SetCurrentValue(TargetProperty, next);
                    next.Focus();
                }
                else
                {
                    SetCurrentValue(IsVisibleProperty, false);
                    DoneRequested?.Invoke(this, EventArgs.Empty);
                }
                return;
            default:
                Insert(target, key.Text);
                if (_shift && !_capsLock)
                {
                    _shift = false;
                    _lastShiftTap = 0;
                    RefreshKeys();
                }
                return;
        }
    }

    private void ToggleShift()
    {
        var now = Stopwatch.GetTimestamp();
        if (_capsLock) _shift = _capsLock = false;
        else if (_shift && _lastShiftTap != 0 && Stopwatch.GetElapsedTime(_lastShiftTap, now).TotalMilliseconds < 350)
            _capsLock = true;
        else _shift = !_shift;
        _lastShiftTap = now;
    }

    private static void Insert(TextBox target, string text)
    {
        // Respect the TextBox's selection, input sanitization, undo and bindings.
        var selectionLength = Math.Abs(target.SelectionStart - target.SelectionEnd);
        if (target.MaxLength > 0 && (target.Text?.Length ?? 0) - selectionLength + text.Length > target.MaxLength)
            return;
        target.SelectedText = text;
    }

    private static void Backspace(TextBox target)
    {
        if (target.SelectionStart == target.SelectionEnd)
        {
            var caret = target.CaretIndex;
            if (caret == 0 || target.Text is not { } text) return;
            var elements = StringInfo.ParseCombiningCharacters(text);
            var index = Array.BinarySearch(elements, caret);
            if (index >= 0)
                target.SetCurrentValue(TextBox.SelectionStartProperty, elements[index - 1]);
            else
            {
                index = ~index;
                target.SetCurrentValue(TextBox.SelectionStartProperty, elements[index - 1]);
                target.SetCurrentValue(TextBox.SelectionEndProperty, index < elements.Length ? elements[index] : text.Length);
            }
        }
        target.SelectedText = string.Empty;
    }

    private enum KeyAction { Text, SwitchMode, ShiftOrPage, Backspace, Return, Alternative }

    private sealed class KeyButton(OnScreenKeyboard owner, int row, int column) : Button
    {
        private IconPath? _icon;
        public int Row { get; } = row;
        public int Column { get; } = column;
        public string Text { get; set; } = string.Empty;
        public KeyAction Action { get; set; }

        public void SetLabel(string label, Geometry? icon)
        {
            if (icon == null)
            {
                Content = label;
                return;
            }
            if (_icon == null)
            {
                _icon = new IconPath
                {
                    Width = 18, Height = 18, Stretch = Stretch.Uniform,
                    StrokeThickness = 1.8, IsHitTestVisible = false
                };
                _icon.Bind(IconPath.StrokeProperty, this.GetObservable(ForegroundProperty));
            }
            _icon.Data = icon;
            Content = _icon;
        }

        protected override Type StyleKeyOverride => typeof(Button);
        protected override void OnPointerPressed(PointerPressedEventArgs e) => owner.Press(this, e);
        protected override void OnPointerMoved(PointerEventArgs e) => owner.Move(this, e);
        protected override void OnPointerReleased(PointerReleasedEventArgs e) => owner.Release(this, e);
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            if (owner._pressedKey == this) owner.CancelPress();
        }
        protected override void OnClick()
        {
            // Automation invokes the same key action without assigning keyboard focus.
            if (owner.Target is { } target && IsEditable(target)) owner.Activate(this, target);
        }
    }
}
