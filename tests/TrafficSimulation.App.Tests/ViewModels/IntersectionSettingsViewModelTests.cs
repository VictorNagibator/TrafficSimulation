using TrafficSimulation.App.ViewModels;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;
using TrafficSimulation.Engine.Randomness;
using TrafficSimulation.Engine.Simulation;

namespace TrafficSimulation.Tests.ViewModels;

public class IntersectionSettingsViewModelTests
{
    [Fact]
    public void NothingCanBeEditedUntilARoadIsSelected()
    {
        (City city, Intersection junction, Road _) = CreateJunction();
        IntersectionSettingsViewModel viewModel = new(junction, city);

        Assert.Equal("Select a road to configure it", viewModel.SelectedRoadCaption);
        Assert.False(viewModel.CanToggleLight);
        Assert.False(viewModel.IsLightEnabled);

        viewModel.IsLightEnabled = true;

        Assert.Equal(0, city.TrafficLights.Count);
    }

    [Fact]
    public void SelectingARoadShowsItsNameAndAllowsALight()
    {
        (City city, Intersection junction, Road road) = CreateJunction();
        road.Name = "Lenina";
        IntersectionSettingsViewModel viewModel = new(junction, city);

        viewModel.SelectRoad(road);

        Assert.Same(road, viewModel.SelectedRoad);
        Assert.Equal("Road: Lenina", viewModel.SelectedRoadCaption);
        Assert.True(viewModel.CanToggleLight);
    }

    [Fact]
    public void CheckingEnabledAddsALightAndUncheckingRemovesIt()
    {
        (City city, Intersection junction, Road road) = CreateJunction();
        IntersectionSettingsViewModel viewModel = new(junction, city);
        viewModel.SelectRoad(road);

        viewModel.IsLightEnabled = true;
        Assert.Equal(1, city.TrafficLights.Count);
        Assert.True(viewModel.IsLightEnabled);

        viewModel.IsLightEnabled = false;
        Assert.Equal(0, city.TrafficLights.Count);
        Assert.False(viewModel.IsLightEnabled);
    }

    [Fact]
    public void PhaseDurationsAreWrittenToTheLight()
    {
        (City city, Intersection junction, Road road) = CreateJunction();
        IntersectionSettingsViewModel viewModel = new(junction, city);
        viewModel.SelectRoad(road);
        viewModel.IsLightEnabled = true;

        viewModel.GreenDurationSeconds = 45;
        viewModel.RedDurationSeconds = 15;

        TrafficLight light = city.TrafficLights.Find(road, junction)!;
        Assert.Equal(45, light.GreenDurationSeconds);
        Assert.Equal(15, light.RedDurationSeconds);
        Assert.Equal(45, viewModel.GreenDurationSeconds);
        Assert.Equal(15, viewModel.RedDurationSeconds);
    }

    [Fact]
    public void CheckingASignalForcesItAndUncheckingIsIgnored()
    {
        (City city, Intersection junction, Road road) = CreateJunction();
        IntersectionSettingsViewModel viewModel = new(junction, city);
        viewModel.SelectRoad(road);
        viewModel.IsLightEnabled = true;

        viewModel.IsYellow = true;
        viewModel.IsRed = false;

        Assert.Equal(TrafficLightState.Yellow, city.TrafficLights.Find(road, junction)!.State);
        Assert.True(viewModel.IsYellow);
        Assert.False(viewModel.IsRed);
        Assert.False(viewModel.IsGreen);
    }

    [Fact]
    public void AnyChangeRefreshesEveryBinding()
    {
        (City city, Intersection junction, Road road) = CreateJunction();
        IntersectionSettingsViewModel viewModel = new(junction, city);
        List<string?> changed = [];
        viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        viewModel.SelectRoad(road);

        // An empty property name tells WPF that every property may have changed.
        Assert.Equal([string.Empty], changed);
    }

    private static (City City, Intersection Junction, Road Road) CreateJunction()
    {
        CitySettings settings = new() { RainChancePerTick = 0 };
        City city = new(settings, new ConstantRandomSource(0.5));

        Intersection junction = city.GetOrCreateIntersection(new Vector2(0, 0));
        Road road = city.CreateRoad(junction, city.GetOrCreateIntersection(new Vector2(100, 0)));

        return (city, junction, road);
    }
}
