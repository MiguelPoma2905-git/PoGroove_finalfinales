using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace PoGroove.Desktop.Converters;

public class TimeSpanToFormattedStringConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
        {
            return timeSpan.TotalHours >= 1 ? 
                $"{(int)timeSpan.TotalHours}:{timeSpan:mm\\:ss}" : 
                $"{timeSpan:m\\:ss}";
        }
        return "0:00";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}