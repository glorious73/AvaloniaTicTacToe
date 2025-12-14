using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AvaloniaTicTacToe.Converters;

public class SymbolToColorConverter : IValueConverter
{
    public static readonly SymbolToColorConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "X" => new SolidColorBrush(Color.Parse("#2196F3")), // Blue
            "O" => new SolidColorBrush(Color.Parse("#F44336")), // Red
            _ => new SolidColorBrush(Colors.Transparent)
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class WinningCellBackgroundConverter : IValueConverter
{
    public static readonly WinningCellBackgroundConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is true)
            return new SolidColorBrush(Color.Parse("#4CAF50")) { Opacity = 0.3 }; // Green highlight
        return new SolidColorBrush(Colors.Transparent);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class EmptyCellToHoverTextConverter : IMultiValueConverter
{
    public static readonly EmptyCellToHoverTextConverter Instance = new();

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count < 2) return string.Empty;

        var cellValue = values[0]?.ToString() ?? string.Empty;
        var currentPlayer = values[1]?.ToString() ?? "X";

        // Only show ghost if cell is empty
        return string.IsNullOrEmpty(cellValue) ? currentPlayer : string.Empty;
    }
}

public class IsEmptyConverter : IValueConverter
{
    public static readonly IsEmptyConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return string.IsNullOrEmpty(value?.ToString());
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}