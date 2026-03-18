using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.Cities.Select;

public interface ICitySelectService
{
    Task<City?> Select(Guid id);
}