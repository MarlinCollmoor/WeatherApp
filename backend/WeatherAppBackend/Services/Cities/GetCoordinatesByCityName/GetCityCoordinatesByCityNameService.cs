using System.Text.Json;
using WeatherAppBackend.Services.DTOs;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;

public class GetCityCoordinatesByCityNameService(HttpClient httpClient) : IGetCityCoordinatesByCityNameService
{
    public async Task<Result<CityCoordinates>> GetCityCoordinatesByCityName(string cityName)
    {
        try
        {
            var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityName)}&count=1";
            using var response = await httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                return new ExternalServiceError<CityCoordinates>($"Geocoding API returned status code {response.StatusCode}");
            }

            var openMeteoCityDtoWrapper = JsonSerializer.Deserialize<OpenMeteoCityDtoWrapper>(
                await response.Content.ReadAsStringAsync());
            
            if (openMeteoCityDtoWrapper?.Results == null || openMeteoCityDtoWrapper.Results.Count == 0)
            {
                return new NotFound<CityCoordinates>($"No coordinates found for city: {cityName}");
            }

            var result = openMeteoCityDtoWrapper.Results.First();
            return new Success<CityCoordinates>(new CityCoordinates(Latitude: result.Latitude, Longitude: result.Longitude));
        }
        catch (Exception ex)
        {
            return new ExternalServiceError<CityCoordinates>($"Failed to retrieve coordinates: {ex.Message}");
        }
    }
}