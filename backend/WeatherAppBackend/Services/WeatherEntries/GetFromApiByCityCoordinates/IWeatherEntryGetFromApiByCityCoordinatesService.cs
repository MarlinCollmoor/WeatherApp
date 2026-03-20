using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;

public interface IWeatherEntryGetFromApiByCityCoordinatesService
{
    Task<Result<WeatherEntry>> GetFromApiByCityCoordinates(double latitude, double longitude);
}