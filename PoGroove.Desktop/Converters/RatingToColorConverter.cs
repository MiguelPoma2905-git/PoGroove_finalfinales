using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace PoGroove.Desktop.Converters;

public class RatingToColorConverter : IValueConverter
{
    public static RatingToColorConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int rating && parameter is string starIndexStr && 
            int.TryParse(starIndexStr, out int starIndex))
        {
            return starIndex <= rating ? 
                new SolidColorBrush(Color.Parse("#FFD700")) : // Gold for filled stars
                new SolidColorBrush(Color.Parse("#64748B"));  // Gray for empty stars
        }
        
        return new SolidColorBrush(Color.Parse("#64748B"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}