using CommunityToolkit.Mvvm.ComponentModel;
using TrafficSimulation.Engine.Domain;
using TrafficSimulation.Engine.Simulation;

namespace TrafficSimulation.App.ViewModels;

/// <summary>
/// View model of the city settings window.
/// </summary>
/// <remarks>
/// The speed limit and the road quality are written through <see cref="City"/>, which also applies
/// them to every existing road; the remaining values only affect future events and go straight into
/// <see cref="CitySettings"/>.
/// </remarks>
public sealed class CitySettingsViewModel : ObservableObject
{
    private readonly City _city;

    /// <summary>Creates the view model of a city.</summary>
    /// <param name="city">City whose settings are edited.</param>
    public CitySettingsViewModel(City city) => _city = city ?? throw new ArgumentNullException(nameof(city));

    private CitySettings Settings => _city.Settings;

    /// <summary>Speed limit of every road, in whole km/h.</summary>
    public double SpeedLimitKph
    {
        get => _city.SpeedLimitKph;
        set => SetProperty(_city.SpeedLimitKph, Math.Round(value), _city, static (city, speed) => city.SpeedLimitKph = speed);
    }

    /// <summary>Pavement quality of every road, as a percentage.</summary>
    public double RoadQualityPercent
    {
        get => _city.RoadQuality * 100;
        set => SetProperty(_city.RoadQuality, Math.Round(value / 100, 2), _city, static (city, quality) => city.RoadQuality = quality);
    }

    /// <summary>Chance of an accident or a breakdown per second, as a percentage.</summary>
    public double AccidentChancePercent
    {
        get => Settings.AccidentChancePercent;
        set => SetProperty(Settings.AccidentChancePercent, Math.Round(value, 2), Settings, static (s, chance) => s.AccidentChancePercent = chance);
    }

    /// <summary>How long a vehicle stays put after an accident, in whole seconds.</summary>
    public double AccidentDurationSeconds
    {
        get => Settings.AccidentDurationSeconds;
        set => SetProperty(Settings.AccidentDurationSeconds, Math.Round(value), Settings, static (s, seconds) => s.AccidentDurationSeconds = seconds);
    }

    /// <summary>Chance per second that rain starts, as a percentage.</summary>
    public double RainChancePercent
    {
        get => Settings.RainChancePercent;
        set => SetProperty(Settings.RainChancePercent, Math.Round(value, 2), Settings, static (s, chance) => s.RainChancePercent = chance);
    }

    /// <summary>How long a rain period lasts, in whole seconds.</summary>
    public double RainDurationSeconds
    {
        get => Settings.RainDurationSeconds;
        set => SetProperty(Settings.RainDurationSeconds, Math.Round(value), Settings, static (s, seconds) => s.RainDurationSeconds = seconds);
    }
}
