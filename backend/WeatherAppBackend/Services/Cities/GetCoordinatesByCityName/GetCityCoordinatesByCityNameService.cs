using System.Text.Json;
using WeatherAppBackend.Services.DTOs;

namespace WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;


public class GetCityCoordinatesByCityNameService(HttpClient httpClient): IGetCityCoordinatesByCityNameService
{
    public async Task<CityCoordinates?> GetCityCoordinatesByCityName(string cityName)
    {
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityName)}&count=1";
        using var response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;

        OpenMeteoCityDtoWrapper? openMeteoCityDtoWrapper = 
                JsonSerializer.Deserialize<OpenMeteoCityDtoWrapper>(response.Content.ReadAsStringAsync().Result);
        if (openMeteoCityDtoWrapper?.Results == null || openMeteoCityDtoWrapper.Results.Count == 0)
        {
            return null;
        }
        return new CityCoordinates(Latitude: openMeteoCityDtoWrapper.Results.First().Latitude, Longitude: openMeteoCityDtoWrapper.Results.First().Longitude);
    }
}