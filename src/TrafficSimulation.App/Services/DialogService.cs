using System.Windows;
using TrafficSimulation.App.ViewModels;

namespace TrafficSimulation.App.Services;

/// <summary>
/// <see cref="IDialogService"/> implemented with WPF windows and message boxes.
/// </summary>
/// <remarks>
/// This is the one place that knows which window displays which view model, so the view models only
/// ever deal with each other.
/// </remarks>
public sealed class DialogService : IDialogService
{
    /// <inheritdoc/>
    public bool Confirm(string message, string title, bool isWarning = false)
    {
        MessageBoxImage icon = isWarning ? MessageBoxImage.Warning : MessageBoxImage.Question;

        MessageBoxResult result = ActiveWindow is { } owner
            ? MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, icon)
            : MessageBox.Show(message, title, MessageBoxButton.YesNo, icon);

        return result == MessageBoxResult.Yes;
    }

    /// <inheritdoc/>
    public void ShowDialog(object viewModel)
    {
        Window window = viewModel switch
        {
            RoadSettingsViewModel road => new RoadSettingsWindow(road),
            CitySettingsViewModel city => new CitySettingsWindow(city),
            IntersectionSettingsViewModel intersection => new IntersectionSettingsWindow(intersection),
            _ => throw new ArgumentException($"No window is registered for {viewModel.GetType().Name}.", nameof(viewModel)),
        };

        window.Owner = ActiveWindow;
        window.ShowDialog();
    }

    /// <summary>The window the user is currently working in, used as the owner of new dialogs.</summary>
    private static Window? ActiveWindow
        => Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive)
           ?? Application.Current?.MainWindow;
}
