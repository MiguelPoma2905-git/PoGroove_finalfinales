using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace PoGroove.Desktop.Converters;

public class PlayPauseIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isPlaying)
        {
            return isPlaying ? 
                "M6 19h4V5H6v14zm8-14v14h4V5h-4z" : // Pause icon
                "M8 5v14l11-7z"; // Play icon
        }
        return "M8 5v14l11-7z";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}