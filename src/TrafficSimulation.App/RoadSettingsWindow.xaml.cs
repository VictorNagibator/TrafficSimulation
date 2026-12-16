using System.Windows;
using TrafficSimulation.App.ViewModels;

namespace TrafficSimulation.App;

/// <summary>
/// Settings of a single road. All the behaviour lives in <see cref="RoadSettingsViewModel"/>.
/// </summary>
public partial class RoadSettingsWindow : Window
{
    /// <summary>Creates the window for a road.</summary>
    /// <param name="viewModel">View model of the road to edit.</param>
    public RoadSettingsWindow(RoadSettingsViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.CloseRequested += (_, _) => Close();
    }
}
