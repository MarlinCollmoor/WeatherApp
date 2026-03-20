using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

public interface IWeatherEntryGetFromSelectedCityService
{
    Task<Result<WeatherEntry>> GetFromSelectedCity();
}