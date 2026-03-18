using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Select;

public interface ICitySelectRepository
{
    Task<City?> Select(Guid id);
}