using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.WeatherEntries.Create;

public interface IWeatherEntryCreateRepository
{
    Task<WeatherEntry?> Create(WeatherEntry weatherEntry);
}