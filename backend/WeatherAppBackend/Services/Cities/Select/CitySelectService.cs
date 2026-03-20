using WeatherAppBackend.Data.Cities.Select;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Select;

public class CitySelectService(ICitySelectRepository citySelectRepository) : ICitySelectService
{
    public async Task<Result<City>> Select(Guid id)
    {
        return await citySelectRepository.Select(id);
    }
}