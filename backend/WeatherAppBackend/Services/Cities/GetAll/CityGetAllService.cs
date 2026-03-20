using WeatherAppBackend.Data.Cities.GetAll;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.GetAll;

public class CityGetAllService(ICityGetAllRepository cityGetAllRepository) : ICityGetAllService
{
    public async Task<Result<IEnumerable<City>>> GetAll()
    {
        return await cityGetAllRepository.GetAll();
    }
}