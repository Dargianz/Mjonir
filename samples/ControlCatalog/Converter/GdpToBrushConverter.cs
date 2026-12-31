using System;
using System.Globalization;
using Mjonir;
using Mjonir.Data.Converters;
using Mjonir.Media;
using Mjonir.Media.Immutable;

namespace ControlCatalog.Converter;

public sealed class GdpToBrushConverter : IValueConverter
{
    private readonly ImmutableSolidColorBrush _orangeBrush = new(Colors.Orange, 0.6);
    private readonly ImmutableSolidColorBrush _yellowBrush = new(Colors.Yellow, 0.6);
    private readonly ImmutableSolidColorBrush _greenBrush = new(Colors.LightGreen, 0.6);

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not int gdp)
            return MjonirProperty.UnsetValue;

        return gdp switch
        {
            <= 5000 => _orangeBrush,
            <= 10000 => _yellowBrush,
            _ => _greenBrush
        };
    }

    object IValueConverter.ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
