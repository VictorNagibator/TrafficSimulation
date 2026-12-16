using System.Windows;
using TrafficSimulation.App.ViewModels;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;
using TrafficSimulation.Engine.Randomness;
using TrafficSimulation.Tests.Helpers;

namespace TrafficSimulation.Tests.ViewModels;

public class MainViewModelTests
{
    private readonly City _city = new(new SystemRandomSource(1));
    private readonly FakeSimulationClock _clock = new();
    private readonly FakeDialogService _dialogs = new();
    private readonly MainViewModel _viewModel;
    private int _redraws;

    public MainViewModelTests()
    {
        _viewModel = new MainViewModel(_city, _clock, _dialogs);
        _viewModel.RedrawRequested += (_, _) => _redraws++;
    }

    [Fact]
    public void StartAndStopControlTheClockAndNotifyTheToolbar()
    {
        List<string?> changed = RecordChanges();

        _viewModel.StartSimulationCommand.Execute(null);
        Assert.True(_clock.IsRunning);
        Assert.True(_viewModel.IsRunning);

        _viewModel.StopSimulationCommand.Execute(null);
        Assert.False(_clock.IsRunning);
        Assert.False(_viewModel.IsRunning);

        Assert.Equal(2, changed.Count(name => name == nameof(MainViewModel.IsRunning)));
    }

    [Fact]
    public void EveryTickOfTheClockRedrawsTheMap()
    {
        _clock.RaiseTick();
        _clock.RaiseTick();

        Assert.Equal(2, _redraws);
    }

    [Fact]
    public void AddingAVehicleNeedsARoad()
    {
        _viewModel.AddVehicleCommand.Execute(null);
        Assert.Empty(_city.Vehicles);

        AddRoad();
        _viewModel.AddVehicleCommand.Execute(null);
        Assert.Single(_city.Vehicles);
    }

    [Fact]
    public void RemovingAllVehiclesAsksFirst()
    {
        AddRoad();
        _city.CreateVehicle();
        _dialogs.ConfirmAnswer = false;

        _viewModel.RemoveAllVehiclesCommand.Execute(null);
        Assert.Single(_city.Vehicles);

        _dialogs.ConfirmAnswer = true;
        _viewModel.RemoveAllVehiclesCommand.Execute(null);
        Assert.Empty(_city.Vehicles);
        Assert.Equal(2, _dialogs.Confirmations.Count);
    }

    [Fact]
    public void ClearingTheMapKeepsTheCitySettings()
    {
        AddRoad();
        _city.SpeedLimitKph = 40;

        _viewModel.ClearMapCommand.Execute(null);

        Assert.Empty(_city.Roads);
        Assert.Equal(40, _city.SpeedLimitKph);
    }

    [Fact]
    public void TheRoadToolSwapsTheToolbarButtonsAndFinishesOnItsOwn()
    {
        _viewModel.BeginRoadPlacementCommand.Execute(null);
        Assert.True(_viewModel.IsPlacingRoad);

        _viewModel.PressMap(new Point(100, 100));
        _viewModel.MoveOverMap(new Point(400, 100), isLeftButtonPressed: false);
        _viewModel.PressMap(new Point(400, 100));

        Assert.Single(_city.Roads);
        Assert.False(_viewModel.IsPlacingRoad);
    }

    [Fact]
    public void CancellingTheRoadToolBringsBackAddRoad()
    {
        _viewModel.BeginRoadPlacementCommand.Execute(null);

        _viewModel.CancelRoadPlacementCommand.Execute(null);

        Assert.False(_viewModel.IsPlacingRoad);
    }

    [Fact]
    public void ClickingARoadOpensItsSettings()
    {
        AddRoad();

        bool gestureStarted = _viewModel.PressMap(_viewModel.Viewport.ToScreen(new Vector2(50, 0)));

        Assert.False(gestureStarted);
        Assert.IsType<RoadSettingsViewModel>(Assert.Single(_dialogs.Dialogs));
    }

    [Fact]
    public void ClickingAnIntersectionOpensItsSettings()
    {
        AddRoad();

        _viewModel.PressMap(_viewModel.Viewport.ToScreen(new Vector2(0, 0)));

        Assert.IsType<IntersectionSettingsViewModel>(Assert.Single(_dialogs.Dialogs));
    }

    [Fact]
    public void ClickingEmptySpaceStartsPanningInsteadOfOpeningAnything()
    {
        bool gestureStarted = _viewModel.PressMap(new Point(300, 300));

        Assert.True(gestureStarted);
        Assert.True(_viewModel.IsPanning);
        Assert.Empty(_dialogs.Dialogs);
    }

    [Fact]
    public void TheSimulationIsPausedWhileASettingsWindowIsOpen()
    {
        bool? wasRunningInsideDialog = null;
        _dialogs.WhileDialogIsOpen = _ => wasRunningInsideDialog = _clock.IsRunning;
        _viewModel.StartSimulationCommand.Execute(null);

        _viewModel.OpenCitySettingsCommand.Execute(null);

        Assert.False(wasRunningInsideDialog);
        Assert.True(_clock.IsRunning);
        Assert.IsType<CitySettingsViewModel>(Assert.Single(_dialogs.Dialogs));
    }

    [Fact]
    public void ASimulationThatWasStoppedStaysStoppedAfterADialog()
    {
        _viewModel.OpenCitySettingsCommand.Execute(null);

        Assert.False(_clock.IsRunning);
    }

    [Fact]
    public void TheTrafficOverlayIsPartOfTheRenderState()
    {
        _viewModel.ToggleTrafficJamsCommand.Execute(null);

        Assert.True(_viewModel.IsWatchingTrafficJams);
        Assert.True(_viewModel.RenderState.IsWatchingTrafficJams);
        Assert.Equal(1, _redraws);
    }

    [Fact]
    public void ZoomCommandsChangeTheViewport()
    {
        double initial = _viewModel.Viewport.PixelsPerMetre;

        _viewModel.ZoomInCommand.Execute(null);
        Assert.True(_viewModel.Viewport.PixelsPerMetre > initial);

        _viewModel.ResetViewCommand.Execute(null);
        Assert.Equal(initial, _viewModel.Viewport.PixelsPerMetre);
    }

    private Road AddRoad()
        => _city.CreateRoad(
            _city.GetOrCreateIntersection(new Vector2(0, 0)),
            _city.GetOrCreateIntersection(new Vector2(100, 0)));

    private List<string?> RecordChanges()
    {
        List<string?> names = [];
        _viewModel.PropertyChanged += (_, e) => names.Add(e.PropertyName);
        return names;
    }
}
