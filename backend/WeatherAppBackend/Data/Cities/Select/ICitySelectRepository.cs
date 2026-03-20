using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Select;

public interface ICitySelectRepository
{
    Task<Result<City>> Select(Guid id);
}