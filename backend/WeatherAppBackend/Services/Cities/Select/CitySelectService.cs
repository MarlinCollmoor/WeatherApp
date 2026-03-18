using WeatherAppBackend.Data.Cities.Select;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.Cities.Select;

public class CitySelectService(ICitySelectRepository citySelectRepository) : ICitySelectService
{
    public async Task<City?> Select(Guid id)
    {
        return await citySelectRepository.Select(id);
    }
}