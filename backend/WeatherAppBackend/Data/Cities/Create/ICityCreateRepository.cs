using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Create;

public interface ICityCreateRepository
{
    Task<City?> Create(City city);
}