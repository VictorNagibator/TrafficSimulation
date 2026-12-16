using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TrafficSimulation.App.Converters;

/// <summary>
/// Turns a <see cref="bool"/> of a view model into a <see cref="Visibility"/>.
/// </summary>
/// <remarks>
/// Unlike the built-in <see cref="BooleanToVisibilityConverter"/>, both results are configurable, so
/// the same class covers the inverted case (a "Start" button hidden while the simulation runs) and
/// the case where an element must keep its place in the layout (<see cref="Visibility.Hidden"/>).
/// </remarks>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    /// <summary>Visibility returned for <see langword="true"/>.</summary>
    public Visibility TrueValue { get; set; } = Visibility.Visible;

    /// <summary>Visibility returned for <see langword="false"/>.</summary>
    public Visibility FalseValue { get; set; } = Visibility.Collapsed;

    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? TrueValue : FalseValue;

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is Visibility visibility && visibility == TrueValue;
}
