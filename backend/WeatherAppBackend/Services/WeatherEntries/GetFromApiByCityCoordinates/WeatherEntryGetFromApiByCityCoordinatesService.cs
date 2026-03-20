using System.Text.Json;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.DTOs;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;

public class WeatherEntryGetFromApiByCityCoordinatesService(HttpClient httpClient) : IWeatherEntryGetFromApiByCityCoordinatesService
{
    public async Task<Result<WeatherEntry>> GetFromApiByCityCoordinates(double latitude, double longitude)
    {
        try
        {
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}&longitude={longitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,wind_speed_10m,precipitation_probability";
            using var response = await httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                return new ExternalServiceError<WeatherEntry>($"Open-Meteo API returned status code {response.StatusCode}");
            }

            var openMeteoCityDtoWrapper = JsonSerializer.Deserialize<OpenMeteoWeatherDtoWrapper>(
                await response.Content.ReadAsStringAsync());
            
            if (openMeteoCityDtoWrapper?.CurrentWeather == null)
            {
                return new ExternalServiceError<WeatherEntry>("Invalid response format from Open-Meteo API");
            }

            var weatherEntry = new WeatherEntry
            {
                TemperatureInCelsius = openMeteoCityDtoWrapper.CurrentWeather.TemperatureInCelsius,
                WindSpeedInKilometersPerHour = openMeteoCityDtoWrapper.CurrentWeather.WindSpeedInKilometersPerHour,
                HumidityInPercent = openMeteoCityDtoWrapper.CurrentWeather.HumidityInPercent,
                PrecipitationProbabilityInPercent = openMeteoCityDtoWrapper.CurrentWeather.PrecipitationProbabilityInPercent,
                RetrievedAtUtc = DateTime.UtcNow,
            };

            return new Success<WeatherEntry>(weatherEntry);
        }
        catch (Exception ex)
        {
            return new ExternalServiceError<WeatherEntry>($"Failed to retrieve weather data from API: {ex.Message}");
        }
    }
}