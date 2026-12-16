using TrafficSimulation.App.Services;

namespace TrafficSimulation.Tests.Helpers;

/// <summary>
/// <see cref="IDialogService"/> that answers every question with a preset answer and records what
/// it was asked to show.
/// </summary>
internal sealed class FakeDialogService : IDialogService
{
    /// <summary>Answer given to every confirmation.</summary>
    public bool ConfirmAnswer { get; set; } = true;

    /// <summary>Messages of the confirmations shown so far.</summary>
    public List<string> Confirmations { get; } = [];

    /// <summary>View models of the dialogs shown so far.</summary>
    public List<object> Dialogs { get; } = [];

    /// <summary>Called while a dialog is "open", to observe the state the dialog sees.</summary>
    public Action<object>? WhileDialogIsOpen { get; set; }

    /// <inheritdoc/>
    public bool Confirm(string message, string title, bool isWarning = false)
    {
        Confirmations.Add(message);
        return ConfirmAnswer;
    }

    /// <inheritdoc/>
    public void ShowDialog(object viewModel)
    {
        Dialogs.Add(viewModel);
        WhileDialogIsOpen?.Invoke(viewModel);
    }
}
