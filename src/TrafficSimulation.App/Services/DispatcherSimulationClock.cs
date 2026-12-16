using System.Windows.Threading;

namespace TrafficSimulation.App.Services;

/// <summary>
/// <see cref="ISimulationClock"/> backed by a <see cref="DispatcherTimer"/>, so that every tick runs
/// on the UI thread and may touch the canvas.
/// </summary>
public sealed class DispatcherSimulationClock : ISimulationClock
{
    private readonly DispatcherTimer _timer = new();

    /// <summary>Creates a stopped clock.</summary>
    /// <param name="interval">Time between two ticks.</param>
    public DispatcherSimulationClock(TimeSpan interval)
    {
        _timer.Interval = interval;
        _timer.Tick += (_, e) => Tick?.Invoke(this, e);
    }

    /// <inheritdoc/>
    public event EventHandler? Tick;

    /// <inheritdoc/>
    public bool IsRunning => _timer.IsEnabled;

    /// <inheritdoc/>
    public void Start() => _timer.Start();

    /// <inheritdoc/>
    public void Stop() => _timer.Stop();
}
