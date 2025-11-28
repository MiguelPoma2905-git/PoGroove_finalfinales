using Avalonia.Data.Converters;
using PoGroove.Desktop.Views;
using System;
using System.Globalization;
using PoGroove.Desktop.ViewModels;

namespace PoGroove.Desktop.Converters;

/// <summary>
/// Convertidor que retorna true si CurrentView es una instancia de LoginViewModel.
/// </summary>
public class IsLoginViewConverter : IValueConverter
{
    public static readonly IsLoginViewConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is LoginViewModel;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
