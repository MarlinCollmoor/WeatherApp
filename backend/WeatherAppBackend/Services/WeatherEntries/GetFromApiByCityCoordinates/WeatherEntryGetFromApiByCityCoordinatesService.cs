using System.Text.Json;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.DTOs;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;

public class WeatherEntryGetFromApiByCityCoordinatesService(HttpClient httpClient): IWeatherEntryGetFromApiByCityCoordinatesService
{
    public async Task<WeatherEntry?> GetFromApiByCityCoordinates(double latitude, double longitude)
    {
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}&longitude={longitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,wind_speed_10m,precipitation_probability";
        using var response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;
        
        OpenMeteoWeatherDtoWrapper? openMeteoCityDtoWrapper = 
                JsonSerializer.Deserialize<OpenMeteoWeatherDtoWrapper>(response.Content.ReadAsStringAsync().Result);
        if (openMeteoCityDtoWrapper?.CurrentWeather == null)
        {
            return null;
        }

        return new WeatherEntry
        {
            TemperatureInCelsius = openMeteoCityDtoWrapper.CurrentWeather.TemperatureInCelsius,
            WindSpeedInKilometersPerHour = openMeteoCityDtoWrapper.CurrentWeather.WindSpeedInKilometersPerHour,
            HumidityInPercent = openMeteoCityDtoWrapper.CurrentWeather.HumidityInPercent,
            PrecipitationProbabilityInPercent = openMeteoCityDtoWrapper.CurrentWeather.PrecipitationProbabilityInPercent,
            RetrievedAtUtc = DateTime.UtcNow,
        };
    }
}