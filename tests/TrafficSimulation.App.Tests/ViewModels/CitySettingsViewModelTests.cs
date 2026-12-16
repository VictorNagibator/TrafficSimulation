using TrafficSimulation.App.ViewModels;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;

namespace TrafficSimulation.Tests.ViewModels;

public class CitySettingsViewModelTests
{
    [Fact]
    public void SpeedLimitIsRoundedAndAppliedToEveryRoad()
    {
        City city = new();
        Road road = city.CreateRoad(
            city.GetOrCreateIntersection(new Vector2(0, 0)),
            city.GetOrCreateIntersection(new Vector2(100, 0)));
        CitySettingsViewModel viewModel = new(city);

        viewModel.SpeedLimitKph = 44.7;

        Assert.Equal(45, city.SpeedLimitKph);
        Assert.Equal(45, road.SpeedLimitKph);
    }

    [Fact]
    public void RoadQualityIsEditedAsAPercentage()
    {
        City city = new();
        CitySettingsViewModel viewModel = new(city);

        viewModel.RoadQualityPercent = 62.3;

        Assert.Equal(0.62, city.RoadQuality, precision: 6);
        Assert.Equal(62, viewModel.RoadQualityPercent, precision: 6);
    }

    [Fact]
    public void ChancesAndDurationsAreWrittenToTheSettings()
    {
        City city = new();
        CitySettingsViewModel viewModel = new(city);

        viewModel.AccidentChancePercent = 1.234;
        viewModel.AccidentDurationSeconds = 59.6;
        viewModel.RainChancePercent = 5.5;
        viewModel.RainDurationSeconds = 120.2;

        Assert.Equal(1.23, city.Settings.AccidentChancePercent, precision: 6);
        Assert.Equal(60, city.Settings.AccidentDurationSeconds, precision: 6);
        Assert.Equal(5.5, city.Settings.RainChancePercent, precision: 6);
        Assert.Equal(120, city.Settings.RainDurationSeconds, precision: 6);
    }

    [Fact]
    public void ChangingAValueNotifiesTheView()
    {
        CitySettingsViewModel viewModel = new(new City());
        List<string?> changed = [];
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        viewModel.RainChancePercent = 10;

        Assert.Equal([nameof(CitySettingsViewModel.RainChancePercent)], changed);
    }
}
