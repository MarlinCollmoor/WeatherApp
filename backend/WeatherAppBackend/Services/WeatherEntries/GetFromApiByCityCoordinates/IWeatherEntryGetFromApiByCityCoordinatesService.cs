using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;

public interface IWeatherEntryGetFromApiByCityCoordinatesService
{
    Task<WeatherEntry?> GetFromApiByCityCoordinates(double latitude, double longitude);
}