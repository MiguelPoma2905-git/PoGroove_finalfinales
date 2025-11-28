using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace PoGroove.Desktop.Converters;

public class RatingToStarsConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int rating)
        {
            return rating switch
            {
                1 => "M12 2l-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1v20l1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1z",
                2 => "M12 2l1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1v20l-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1z",
                3 => "M12 2l1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1v16l-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1z",
                4 => "M12 2l1 1 1-1 1 1 1-1 1 1 1-1v16l-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1z",
                5 => "M12 2l1 1 1-1 1 1 1-1v16l-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1z",
                _ => "M12 2l-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1v20l1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1z"
            };
        }
        return "M12 2l-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1-1 1-1-1v20l1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1 1 1 1-1z";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}