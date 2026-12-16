using System.Windows;
using TrafficSimulation.App.ViewModels;

namespace TrafficSimulation.App;

/// <summary>
/// Settings that apply to the whole city. All the behaviour lives in <see cref="CitySettingsViewModel"/>.
/// </summary>
public partial class CitySettingsWindow : Window
{
    /// <summary>Creates the window for a city.</summary>
    /// <param name="viewModel">View model of the city settings.</param>
    public CitySettingsWindow(CitySettingsViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
    }
}
