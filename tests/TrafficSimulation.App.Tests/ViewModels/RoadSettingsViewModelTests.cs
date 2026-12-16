using System.ComponentModel;
using TrafficSimulation.App.ViewModels;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;
using TrafficSimulation.Tests.Helpers;

namespace TrafficSimulation.Tests.ViewModels;

public class RoadSettingsViewModelTests
{
    [Fact]
    public void ShowsTheCurrentStateOfTheRoad()
    {
        (City city, Road road) = CreateRoad();
        road.Name = "Lenina";
        road.SpeedLimitKph = 40;
        road.Quality = 0.5;

        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService());

        Assert.Equal("Lenina", viewModel.Name);
        Assert.Equal(40, viewModel.SpeedLimitKph);
        Assert.Equal(50, viewModel.QualityPercent, precision: 6);
        Assert.True(viewModel.IsTwoWay);
        Assert.False(viewModel.IsOneWay);
    }

    [Fact]
    public void EditsAreWrittenToTheRoadImmediately()
    {
        (City city, Road road) = CreateRoad();
        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService());

        viewModel.Name = "Pavlovskiy Trakt";
        viewModel.SpeedLimitKph = 59.6;
        viewModel.QualityPercent = 73.4;

        Assert.Equal("Pavlovskiy Trakt", road.Name);
        Assert.Equal(60, road.SpeedLimitKph);
        Assert.Equal(0.73, road.Quality, precision: 6);
    }

    [Fact]
    public void ChangingTheNumberOfLanesGoesThroughTheCity()
    {
        (City city, Road road) = CreateRoad();
        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService());

        viewModel.LanesPerDirection = 3;

        Assert.Equal(3, road.LanesPerDirection);
        Assert.Equal(3, viewModel.LanesPerDirection);
    }

    [Fact]
    public void CheckingOneWayMakesTheRoadOneWayAndUpdatesBothRadioButtons()
    {
        (City city, Road road) = CreateRoad();
        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService());
        List<string?> changed = RecordChanges(viewModel);

        viewModel.IsOneWay = true;

        Assert.Equal(RoadType.OneWay, road.Type);
        Assert.Contains(nameof(RoadSettingsViewModel.IsOneWay), changed);
        Assert.Contains(nameof(RoadSettingsViewModel.IsTwoWay), changed);
    }

    [Fact]
    public void UncheckingARadioButtonDoesNotChangeTheRoad()
    {
        // WPF reports false for the radio button that loses the check; only true carries a choice.
        (City city, Road road) = CreateRoad();
        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService());

        viewModel.IsTwoWay = false;

        Assert.Equal(RoadType.TwoWay, road.Type);
    }

    [Fact]
    public void DeletingAfterConfirmationRemovesTheRoadAndClosesTheWindow()
    {
        (City city, Road road) = CreateRoad();
        FakeDialogService dialogs = new() { ConfirmAnswer = true };
        RoadSettingsViewModel viewModel = new(road, city, dialogs);
        bool closeRequested = false;
        viewModel.CloseRequested += (_, _) => closeRequested = true;

        viewModel.DeleteRoadCommand.Execute(null);

        Assert.Single(dialogs.Confirmations);
        Assert.Empty(city.Roads);
        Assert.True(closeRequested);
    }

    [Fact]
    public void DeclinedDeletionKeepsTheRoad()
    {
        (City city, Road road) = CreateRoad();
        RoadSettingsViewModel viewModel = new(road, city, new FakeDialogService { ConfirmAnswer = false });
        bool closeRequested = false;
        viewModel.CloseRequested += (_, _) => closeRequested = true;

        viewModel.DeleteRoadCommand.Execute(null);

        Assert.Single(city.Roads);
        Assert.False(closeRequested);
    }

    private static (City City, Road Road) CreateRoad()
    {
        City city = new();
        Road road = city.CreateRoad(
            city.GetOrCreateIntersection(new Vector2(0, 0)),
            city.GetOrCreateIntersection(new Vector2(100, 0)));
        return (city, road);
    }

    private static List<string?> RecordChanges(INotifyPropertyChanged source)
    {
        List<string?> names = [];
        source.PropertyChanged += (_, e) => names.Add(e.PropertyName);
        return names;
    }
}
