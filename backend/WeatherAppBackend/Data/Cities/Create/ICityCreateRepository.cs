using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Create;

public interface ICityCreateRepository
{
    Task<Result<City>> Create(City city);
}