using System.Windows;
using TrafficSimulation.App.Services;
using TrafficSimulation.App.ViewModels;
using TrafficSimulation.Engine;
using TrafficSimulation.Engine.Domain;

namespace TrafficSimulation.App;

/// <summary>
/// Entry point of the WPF application.
/// </summary>
/// <remarks>
/// This is the composition root: the only place where the concrete services are chosen and the
/// object graph is put together. Everything below it receives its dependencies through the
/// constructor, which is what lets the tests substitute fakes.
/// </remarks>
public partial class App : Application
{
    /// <inheritdoc/>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainViewModel viewModel = new(
            new City(),
            new DispatcherSimulationClock(TimeSpan.FromSeconds(SimulationConstants.TickSeconds)),
            new DialogService());

        MainWindow = new MainWindow(viewModel);
        MainWindow.Show();
    }
}
