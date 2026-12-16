using TrafficSimulation.App.Services;

namespace TrafficSimulation.Tests.Helpers;

/// <summary>
/// <see cref="IDialogService"/> that answers every question with a preset answer and records what
/// it was asked.
/// </summary>
internal sealed class FakeDialogService : IDialogService
{
    /// <summary>Answer given to every confirmation.</summary>
    public bool ConfirmAnswer { get; set; } = true;

    /// <summary>Messages of the confirmations shown so far.</summary>
    public List<string> Confirmations { get; } = [];

    /// <inheritdoc/>
    public bool Confirm(string message, string title, bool isWarning = false)
    {
        Confirmations.Add(message);
        return ConfirmAnswer;
    }
}
