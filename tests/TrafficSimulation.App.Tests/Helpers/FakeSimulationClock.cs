using TrafficSimulation.App.Services;

namespace TrafficSimulation.Tests.Helpers;

/// <summary>
/// <see cref="ISimulationClock"/> that only ticks when the test says so.
/// </summary>
internal sealed class FakeSimulationClock : ISimulationClock
{
    /// <inheritdoc/>
    public event EventHandler? Tick;

    /// <inheritdoc/>
    public bool IsRunning { get; private set; }

    /// <inheritdoc/>
    public void Start() => IsRunning = true;

    /// <inheritdoc/>
    public void Stop() => IsRunning = false;

    /// <summary>Raises <see cref="Tick"/> once, as the real clock would after one interval.</summary>
    public void RaiseTick() => Tick?.Invoke(this, EventArgs.Empty);
}
