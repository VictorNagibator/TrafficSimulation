namespace TrafficSimulation.App.Services;

/// <summary>
/// Drives the simulation loop: raises <see cref="Tick"/> at a fixed interval while running.
/// </summary>
/// <remarks>
/// The main view model depends on this interface instead of <c>DispatcherTimer</c>, so that tests can
/// start, stop and tick the simulation by hand without a running WPF dispatcher.
/// </remarks>
public interface ISimulationClock
{
    /// <summary>Raised once per simulation step while the clock is running.</summary>
    event EventHandler? Tick;

    /// <summary>Whether the clock is currently raising <see cref="Tick"/>.</summary>
    bool IsRunning { get; }

    /// <summary>Starts raising <see cref="Tick"/>.</summary>
    void Start();

    /// <summary>Stops raising <see cref="Tick"/>.</summary>
    void Stop();
}
