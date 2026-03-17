using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.Cities.Create;

public interface ICityCreateService
{
    Task<City?> Create(City city);
}