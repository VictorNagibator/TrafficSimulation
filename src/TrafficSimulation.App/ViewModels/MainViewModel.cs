using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrafficSimulation.App.Interaction;
using TrafficSimulation.App.Rendering;
using TrafficSimulation.App.Services;
using TrafficSimulation.Engine;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Geometry;

namespace TrafficSimulation.App.ViewModels;

/// <summary>
/// View model of the main window: the toolbar commands, the simulation loop and the map gestures.
/// </summary>
/// <remarks>
/// <para>
/// The toolbar is ordinary MVVM: buttons are bound to commands, and their visibility to properties
/// such as <see cref="IsRunning"/> and <see cref="IsPlacingRoad"/>.
/// </para>
/// <para>
/// The map is deliberately not data bound. It consists of thousands of shapes redrawn every tick,
/// which <see cref="CityMapRenderer"/> does far more cheaply by drawing straight onto the canvas than
/// WPF could do through item templates. The view model therefore only says <em>when</em> to redraw
/// (<see cref="RedrawRequested"/>) and <em>what</em> (<see cref="RenderState"/>); the window does the
/// drawing. Mouse gestures come in the other way, already translated into canvas coordinates.
/// </para>
/// </remarks>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly City _city;
    private readonly ISimulationClock _clock;
    private readonly IDialogService _dialogs;
    private readonly MapInputController _input;

    /// <summary>Creates the view model of the main window.</summary>
    /// <param name="city">City shown and simulated by the window.</param>
    /// <param name="clock">Clock that drives the simulation loop.</param>
    /// <param name="dialogs">Service used for confirmations and settings windows.</param>
    public MainViewModel(City city, ISimulationClock clock, IDialogService dialogs)
    {
        _city = city ?? throw new ArgumentNullException(nameof(city));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _input = new MapInputController(city);

        _input.RedrawRequested += (_, _) => Refresh();
        _input.RoadSelected += (_, road) => OpenRoadSettings(road);
        _input.IntersectionSelected += (_, intersection) => OpenIntersectionSettings(intersection);
        _city.Changed += (_, _) => Refresh();
        _clock.Tick += (_, _) => Step();
    }

    /// <summary>Raised when the map has to be drawn again.</summary>
    public event EventHandler? RedrawRequested;

    /// <summary>Zoom and pan of the map.</summary>
    public MapViewport Viewport { get; } = new();

    /// <summary>Everything the renderer needs to draw the map in its current state.</summary>
    public MapRenderState RenderState => new(_city, Viewport, IsWatchingTrafficJams, _input.Preview);

    /// <summary>Whether the simulation loop is running.</summary>
    public bool IsRunning => _clock.IsRunning;

    /// <summary>Whether the road tool is active, so the toolbar offers Cancel instead of Add road.</summary>
    public bool IsPlacingRoad => _input.Tool != MapTool.Select;

    /// <summary>Whether it is raining in the city, which the window shows with an animation.</summary>
    public bool IsRaining => _city.IsRaining;

    /// <summary>Whether roads are coloured by how full they are.</summary>
    [ObservableProperty]
    public partial bool IsWatchingTrafficJams { get; set; }

    /// <summary>Whether the left mouse button is dragging the map.</summary>
    public bool IsPanning => _input.IsPanning;

    /// <summary>Advances the simulation by one tick.</summary>
    public void Step()
    {
        _city.Update();
        Refresh();
    }

    // ----- Toolbar ---------------------------------------------------------------------------

    /// <summary>Starts the simulation loop.</summary>
    [RelayCommand]
    private void StartSimulation()
    {
        _clock.Start();
        OnPropertyChanged(nameof(IsRunning));
    }

    /// <summary>Stops the simulation loop.</summary>
    [RelayCommand]
    private void StopSimulation()
    {
        _clock.Stop();
        OnPropertyChanged(nameof(IsRunning));
    }

    /// <summary>Spawns a vehicle at a random place, if there is a road to put it on.</summary>
    [RelayCommand]
    private void AddVehicle()
    {
        if (_city.Roads.Count != 0)
        {
            _city.CreateVehicle();
        }

        Refresh();
    }

    /// <summary>Removes every vehicle after asking the user.</summary>
    [RelayCommand]
    private void RemoveAllVehicles()
    {
        if (_dialogs.Confirm("Do you want to remove every vehicle?", "Remove vehicles"))
        {
            _city.RemoveAllVehicles();
            Refresh();
        }
    }

    /// <summary>Switches to the road tool.</summary>
    [RelayCommand]
    private void BeginRoadPlacement() => _input.BeginRoadPlacement();

    /// <summary>Leaves the road tool, discarding a road that was being placed.</summary>
    [RelayCommand]
    private void CancelRoadPlacement() => _input.CancelRoadPlacement();

    /// <summary>Deletes every road and vehicle after asking the user.</summary>
    /// <remarks>
    /// Clearing the existing city keeps the user's city settings (speed limit, weather, accident
    /// rates); creating a new <see cref="City"/> would silently reset them to the defaults.
    /// </remarks>
    [RelayCommand]
    private void ClearMap()
    {
        if (!_dialogs.Confirm("Do you want to clear the whole map?", "Clear city", isWarning: true))
        {
            return;
        }

        _input.CancelRoadPlacement();
        Viewport.Reset();
        _city.Clear();
        Refresh();
    }

    /// <summary>Opens the settings of the whole city.</summary>
    [RelayCommand]
    private void OpenCitySettings() => OpenSettings(new CitySettingsViewModel(_city));

    /// <summary>Zooms the map in by one step.</summary>
    [RelayCommand]
    private void ZoomIn()
    {
        if (Viewport.ZoomIn())
        {
            Refresh();
        }
    }

    /// <summary>Zooms the map out by one step.</summary>
    [RelayCommand]
    private void ZoomOut()
    {
        if (Viewport.ZoomOut())
        {
            Refresh();
        }
    }

    /// <summary>Returns to the default zoom and pan.</summary>
    [RelayCommand]
    private void ResetView()
    {
        Viewport.Reset();
        Refresh();
    }

    /// <summary>Turns the traffic-density overlay on or off.</summary>
    [RelayCommand]
    private void ToggleTrafficJams() => IsWatchingTrafficJams = !IsWatchingTrafficJams;

    partial void OnIsWatchingTrafficJamsChanged(bool value) => Refresh();

    // ----- Map gestures ----------------------------------------------------------------------

    /// <summary>Handles a press of the left mouse button on the map.</summary>
    /// <param name="position">Cursor position in canvas pixels.</param>
    /// <returns>
    /// <see langword="true"/> when a gesture started and the view should capture the mouse;
    /// <see langword="false"/> when the press opened an object instead.
    /// </returns>
    public bool PressMap(Point position)
    {
        // In selection mode a press over an existing object opens it instead of starting a drag.
        if (_input.Tool == MapTool.Select && TryOpenObjectAt(position))
        {
            return false;
        }

        _input.OnLeftButtonDown(position, Viewport);
        return true;
    }

    /// <summary>Handles a movement of the mouse over the map.</summary>
    /// <param name="position">Cursor position in canvas pixels.</param>
    /// <param name="isLeftButtonPressed">Whether the left button is held down.</param>
    public void MoveOverMap(Point position, bool isLeftButtonPressed)
    {
        if (_input.OnMouseMove(position, Viewport, isLeftButtonPressed))
        {
            Refresh();
        }
    }

    /// <summary>Handles the release of the left mouse button, or the cursor leaving a drag.</summary>
    public void ReleaseMap() => _input.OnLeftButtonUp();

    /// <summary>Opens the settings of whatever object lies under a point of the map.</summary>
    /// <param name="position">Cursor position in canvas pixels.</param>
    /// <returns><see langword="true"/> when an object was found and opened.</returns>
    private bool TryOpenObjectAt(Point position)
    {
        Vector2 point = Viewport.ToWorld(position);

        Intersection? intersection = _city.Editor.FindIntersectionAt(
            point, Viewport.ToMetres(MapInputController.IntersectionHitRadiusPixels));
        if (intersection is not null)
        {
            OpenIntersectionSettings(intersection);
            return true;
        }

        // A vehicle wins over the road it drives on, so that a car can be clicked at all.
        Vehicle? vehicle = FindVehicleAt(point);
        if (vehicle is not null)
        {
            OfferToRemoveVehicle(vehicle);
            return true;
        }

        Road? road = _city.Editor.FindRoadAt(
            point, Viewport.ToMetres(MapInputController.RoadHitTolerancePixels));
        if (road is not null)
        {
            OpenRoadSettings(road);
            return true;
        }

        return false;
    }

    /// <summary>Finds the vehicle drawn under a point of the map.</summary>
    /// <param name="point">Point in world coordinates.</param>
    /// <returns>The closest vehicle within reach, or <see langword="null"/>.</returns>
    private Vehicle? FindVehicleAt(Vector2 point)
    {
        double tolerance = Viewport.ToMetres(MapInputController.RoadHitTolerancePixels)
            + (SimulationConstants.VehicleLengthMetres / 2);

        Vehicle? closest = null;
        double closestDistance = double.MaxValue;

        foreach (Vehicle vehicle in _city.Vehicles)
        {
            double distance = point.DistanceTo(CityMapRenderer.GetVehicleCentre(vehicle));
            if (distance <= tolerance && distance < closestDistance)
            {
                closestDistance = distance;
                closest = vehicle;
            }
        }

        return closest;
    }

    private void OpenRoadSettings(Road road) => OpenSettings(new RoadSettingsViewModel(road, _city, _dialogs));

    private void OpenIntersectionSettings(Intersection intersection)
        => OpenSettings(new IntersectionSettingsViewModel(intersection, _city));

    /// <summary>Asks whether a vehicle should be removed, with the simulation paused meanwhile.</summary>
    private void OfferToRemoveVehicle(Vehicle vehicle) => WhilePaused(() =>
    {
        if (_dialogs.Confirm("Do you want to remove this vehicle?", "Remove vehicle"))
        {
            _city.RemoveVehicle(vehicle);
        }
    });

    /// <summary>Opens a settings dialog with the simulation paused.</summary>
    /// <remarks>
    /// Running the simulation while a settings window is open would let the user edit a road that a
    /// vehicle is in the middle of using, so the simulation is suspended for the duration.
    /// </remarks>
    private void OpenSettings(object viewModel) => WhilePaused(() => _dialogs.ShowDialog(viewModel));

    /// <summary>Runs an action with the simulation stopped, then resumes it if it was running.</summary>
    private void WhilePaused(Action action)
    {
        bool wasRunning = IsRunning;
        if (wasRunning)
        {
            StopSimulation();
        }

        action();
        Refresh();

        if (wasRunning)
        {
            StartSimulation();
        }
    }

    /// <summary>Updates the toolbar state and asks the window to redraw the map.</summary>
    /// <remarks>
    /// <see cref="IsPlacingRoad"/> is refreshed here because the road tool can finish on its own: after
    /// the second click of a road the controller returns to the selection tool, so the "Add road"
    /// button has to come back without anybody pressing Cancel. <see cref="IsRaining"/> changes on a
    /// tick of the simulation.
    /// </remarks>
    private void Refresh()
    {
        OnPropertyChanged(nameof(IsPlacingRoad));
        OnPropertyChanged(nameof(IsRaining));
        RedrawRequested?.Invoke(this, EventArgs.Empty);
    }
}
