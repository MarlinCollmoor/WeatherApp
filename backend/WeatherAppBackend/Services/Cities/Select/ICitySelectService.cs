using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Select;

public interface ICitySelectService
{
    Task<Result<City>> Select(Guid id);
}