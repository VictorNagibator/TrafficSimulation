using System.Windows;

namespace TrafficSimulation.App.Services;

/// <summary>
/// <see cref="IDialogService"/> implemented with WPF windows and message boxes.
/// </summary>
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

    /// <summary>The window the user is currently working in, used as the owner of new dialogs.</summary>
    private static Window? ActiveWindow
        => Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive)
           ?? Application.Current?.MainWindow;
}
