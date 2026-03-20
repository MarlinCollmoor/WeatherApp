using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.WeatherEntries.Create;

public interface IWeatherEntryCreateRepository
{
    Task<Result<WeatherEntry>> Create(WeatherEntry weatherEntry);
}