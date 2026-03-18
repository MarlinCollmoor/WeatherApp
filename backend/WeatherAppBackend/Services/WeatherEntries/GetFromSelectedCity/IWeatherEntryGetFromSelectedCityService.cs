using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

public interface IWeatherEntryGetFromSelectedCityService
{
    Task<WeatherEntry?> GetFromSelectedCity();
}