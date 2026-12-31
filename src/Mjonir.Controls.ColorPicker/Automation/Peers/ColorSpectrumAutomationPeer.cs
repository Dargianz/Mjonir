using Mjonir;
using Mjonir.Automation;
using Mjonir.Automation.Provider;
using Mjonir.Controls;
using Mjonir.Controls.Primitives;
using Mjonir.Media;

namespace Mjonir.Automation.Peers;

public class ColorSpectrumAutomationPeer : ControlAutomationPeer, IValueProvider
{
    public ColorSpectrumAutomationPeer(ColorSpectrum owner)
        : base(owner)
    {
        owner.ColorChanged += OwnerOnColorChanged;
    }

    public bool IsReadOnly => false;
    public new ColorSpectrum Owner => (ColorSpectrum)base.Owner;
    public string? Value => Owner.Color.ToString();

    public void SetValue(string? value)
    {
        if (!Color.TryParse(value, out var color))
        {
            throw new System.FormatException($"Invalid color string: '{value}'.");
        }

        Owner.SetCurrentValue(ColorSpectrum.ColorProperty, color);
    }

    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Custom;

    protected override string GetClassNameCore() => nameof(ColorSpectrum);
 
    private void OwnerOnColorChanged(object? sender, ColorChangedEventArgs e)
    {
        RaisePropertyChangedEvent(ValuePatternIdentifiers.ValueProperty, e.OldColor.ToString(), e.NewColor.ToString());
    }
}
