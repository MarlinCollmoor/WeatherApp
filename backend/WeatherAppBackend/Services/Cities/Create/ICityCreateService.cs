using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Create;

public interface ICityCreateService
{
    Task<Result<City>> Create(City city);
}