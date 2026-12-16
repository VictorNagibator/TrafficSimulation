namespace TrafficSimulation.App.Services;

/// <summary>
/// Shows dialogs on behalf of the view models.
/// </summary>
/// <remarks>
/// View models must not create windows or call <c>MessageBox</c> themselves: that would tie them to
/// WPF and make them impossible to test. They ask this service instead, and the tests replace it with
/// a fake that answers immediately.
/// </remarks>
public interface IDialogService
{
    /// <summary>Asks the user a yes/no question.</summary>
    /// <param name="message">Question to ask.</param>
    /// <param name="title">Caption of the dialog.</param>
    /// <param name="isWarning">Whether the action is destructive and deserves a warning icon.</param>
    /// <returns><see langword="true"/> when the user answered yes.</returns>
    bool Confirm(string message, string title, bool isWarning = false);

    /// <summary>Shows the window that belongs to a view model and waits until it is closed.</summary>
    /// <param name="viewModel">View model of the dialog, such as a <c>RoadSettingsViewModel</c>.</param>
    void ShowDialog(object viewModel);
}
