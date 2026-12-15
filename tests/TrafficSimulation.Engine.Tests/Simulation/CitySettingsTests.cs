using TrafficSimulation.Engine;
using TrafficSimulation.Engine.Simulation;

namespace TrafficSimulation.Tests.Simulation;

public class CitySettingsTests
{
    [Fact]
    public void DefaultChancesArePerSecondValuesScaledToOneTick()
    {
        CitySettings settings = new();
        double tick = SimulationConstants.TickSeconds;

        Assert.Equal(0.003 * tick, settings.AccidentChancePerTick, 12);
        Assert.Equal(0.003 * tick, settings.BreakdownChancePerTick, 12);
        Assert.Equal(0.005 * tick, settings.RainAccidentChancePerTick, 12);
        Assert.Equal(0.01 * tick, settings.RainChancePerTick, 12);
        Assert.Equal(0.05 * tick, settings.LaneChangeChancePerTick, 12);
    }

    [Fact]
    public void PercentagesAreExpressedPerSecond()
    {
        CitySettings settings = new();

        Assert.Equal(0.3, settings.AccidentChancePercent, 12);
        Assert.Equal(1, settings.RainChancePercent, 12);

        settings.AccidentChancePercent = 2;
        settings.RainChancePercent = 10;

        Assert.Equal(0.02 * settings.TickSeconds, settings.AccidentChancePerTick, 12);
        Assert.Equal(0.1 * settings.TickSeconds, settings.RainChancePerTick, 12);
    }
}
