using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrafficSimulation.App.Services;
using TrafficSimulation.Engine.Domain;

namespace TrafficSimulation.App.ViewModels;

/// <summary>
/// View model of the road settings window.
/// </summary>
/// <remarks>
/// The properties read and write the road directly, so the window shows the live state of the model
/// and every change takes effect immediately. The type and the number of lanes go through
/// <see cref="City"/> rather than the road, because changing them changes the topology of the network
/// and has to be repaired centrally: vehicles may have to be removed or re-routed, and the
/// intersections have to be told which side of the traffic the road now belongs to.
/// </remarks>
public sealed partial class RoadSettingsViewModel : ObservableObject
{
    private readonly Road _road;
    private readonly City _city;
    private readonly IDialogService _dialogs;

    /// <summary>Creates the view model of a road.</summary>
    /// <param name="road">Road to edit.</param>
    /// <param name="city">City the road belongs to.</param>
    /// <param name="dialogs">Service used to confirm the deletion of the road.</param>
    public RoadSettingsViewModel(Road road, City city, IDialogService dialogs)
    {
        _road = road ?? throw new ArgumentNullException(nameof(road));
        _city = city ?? throw new ArgumentNullException(nameof(city));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
    }

    /// <summary>Raised when the road was deleted and the window has nothing left to show.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Display name of the road.</summary>
    public string? Name
    {
        get => _road.Name;
        set => SetProperty(_road.Name, value, _road, static (road, name) => road.Name = name);
    }

    /// <summary>Speed limit of the road, in whole km/h.</summary>
    public double SpeedLimitKph
    {
        get => _road.SpeedLimitKph;
        set => SetProperty(_road.SpeedLimitKph, Math.Round(value), _road, static (road, speed) => road.SpeedLimitKph = speed);
    }

    /// <summary>Pavement quality of the road, as a percentage.</summary>
    public double QualityPercent
    {
        get => _road.Quality * 100;
        set => SetProperty(_road.Quality, Math.Round(value / 100, 2), _road, static (road, quality) => road.Quality = quality);
    }

    /// <summary>Number of lanes in each direction of travel.</summary>
    public int LanesPerDirection
    {
        get => _road.LanesPerDirection;
        set
        {
            if (value == _road.LanesPerDirection)
            {
                return;
            }

            _city.SetLanesPerDirection(_road, value);
            OnPropertyChanged();
        }
    }

    /// <summary>Whether the road can only be driven in one direction.</summary>
    /// <remarks>
    /// Only <see langword="true"/> is acted upon: a radio button reports <see langword="false"/> when
    /// its neighbour is checked, and that must not undo the user's choice.
    /// </remarks>
    public bool IsOneWay
    {
        get => _road.Type == RoadType.OneWay;
        set
        {
            if (value)
            {
                SetRoadType(RoadType.OneWay);
            }
        }
    }

    /// <summary>Whether the road can be driven in both directions.</summary>
    /// <remarks>See <see cref="IsOneWay"/> for why <see langword="false"/> is ignored.</remarks>
    public bool IsTwoWay
    {
        get => _road.Type == RoadType.TwoWay;
        set
        {
            if (value)
            {
                SetRoadType(RoadType.TwoWay);
            }
        }
    }

    /// <summary>Deletes the road after asking the user, then asks the window to close.</summary>
    [RelayCommand]
    private void DeleteRoad()
    {
        if (!_dialogs.Confirm("Are you sure you want to delete this road?", "Delete road", isWarning: true))
        {
            return;
        }

        _city.RemoveRoad(_road);
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void SetRoadType(RoadType type)
    {
        if (_road.Type == type)
        {
            return;
        }

        _city.SetRoadType(_road, type);
        OnPropertyChanged(nameof(IsOneWay));
        OnPropertyChanged(nameof(IsTwoWay));
    }
}
