using Avalonia.Data.Converters;
using PoGroove.Desktop.Views;
using System;
using System.Globalization;
using PoGroove.Desktop.ViewModels;

namespace PoGroove.Desktop.Converters;

/// <summary>
/// Convertidor que retorna true si CurrentView NO es una instancia de LoginViewModel.
/// </summary>
public class IsNotLoginViewConverter : IValueConverter
{
    public static readonly IsNotLoginViewConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is not LoginViewModel;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
