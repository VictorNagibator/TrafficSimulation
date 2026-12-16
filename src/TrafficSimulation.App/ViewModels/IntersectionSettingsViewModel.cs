using CommunityToolkit.Mvvm.ComponentModel;
using TrafficSimulation.App.Interaction;
using TrafficSimulation.Engine.Domain;

namespace TrafficSimulation.App.ViewModels;

/// <summary>
/// View model of the intersection settings window.
/// </summary>
/// <remarks>
/// <para>
/// The rules about traffic lights live in <see cref="TrafficLightEditor"/>; this class adapts it to
/// data binding. Whenever the editor reports a change, every property is refreshed at once, which
/// keeps the controls in step with the selected road and its light.
/// </para>
/// <para>
/// The close-up of the intersection is not part of the view model: it is drawn imperatively by the
/// window, which listens to <see cref="ObservableObject.PropertyChanged"/> to know when to redraw.
/// </para>
/// </remarks>
public sealed class IntersectionSettingsViewModel : ObservableObject
{
    /// <summary>Phase duration shown while no light is selected, in seconds.</summary>
    public const double DefaultPhaseSeconds = 30;

    private readonly TrafficLightEditor _editor;

    /// <summary>Creates the view model of an intersection.</summary>
    /// <param name="intersection">Intersection to edit.</param>
    /// <param name="city">City the intersection belongs to.</param>
    public IntersectionSettingsViewModel(Intersection intersection, City city)
    {
        Intersection = intersection ?? throw new ArgumentNullException(nameof(intersection));
        City = city ?? throw new ArgumentNullException(nameof(city));

        _editor = new TrafficLightEditor(city, intersection);
        _editor.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    /// <summary>City the intersection belongs to.</summary>
    public City City { get; }

    /// <summary>Intersection being edited.</summary>
    public Intersection Intersection { get; }

    /// <summary>Road whose light is being edited, if any.</summary>
    public Road? SelectedRoad => _editor.SelectedRoad;

    /// <summary>Caption above the traffic-light controls.</summary>
    public string SelectedRoadCaption => SelectedRoad is null
        ? "Select a road to configure it"
        : $"Road: {SelectedRoad.Name ?? "(unnamed)"}";

    /// <summary>Whether a road is selected, so that its light can be switched on or off.</summary>
    public bool CanToggleLight => SelectedRoad is not null;

    /// <summary>Whether the selected road has a traffic light at this intersection.</summary>
    public bool IsLightEnabled
    {
        get => _editor.HasSelectedLight;
        set => _editor.SetLightEnabled(value);
    }

    /// <summary>Duration of the green phase of the selected light, in seconds.</summary>
    public double GreenDurationSeconds
    {
        get => _editor.SelectedLight?.GreenDurationSeconds ?? DefaultPhaseSeconds;
        set => _editor.SetGreenDuration(value);
    }

    /// <summary>Duration of the red phase of the selected light, in seconds.</summary>
    public double RedDurationSeconds
    {
        get => _editor.SelectedLight?.RedDurationSeconds ?? DefaultPhaseSeconds;
        set => _editor.SetRedDuration(value);
    }

    /// <summary>Whether the selected light currently shows red.</summary>
    public bool IsRed
    {
        get => IsState(TrafficLightState.Red);
        set => SetStateIfChecked(value, TrafficLightState.Red);
    }

    /// <summary>Whether the selected light currently shows yellow.</summary>
    public bool IsYellow
    {
        get => IsState(TrafficLightState.Yellow);
        set => SetStateIfChecked(value, TrafficLightState.Yellow);
    }

    /// <summary>Whether the selected light currently shows green.</summary>
    public bool IsGreen
    {
        get => IsState(TrafficLightState.Green);
        set => SetStateIfChecked(value, TrafficLightState.Green);
    }

    /// <summary>Selects the road to edit, usually because the user clicked it in the close-up.</summary>
    /// <param name="road">Road to select, or <see langword="null"/> to clear the selection.</param>
    public void SelectRoad(Road? road) => _editor.SelectRoad(road);

    private bool IsState(TrafficLightState state) => _editor.SelectedLight?.State == state;

    /// <summary>
    /// Forces the signal of the selected light. Only a checked radio button carries a choice; the one
    /// that loses the check reports <see langword="false"/>, which is ignored.
    /// </summary>
    private void SetStateIfChecked(bool isChecked, TrafficLightState state)
    {
        if (isChecked)
        {
            _editor.SetState(state);
        }
    }
}
