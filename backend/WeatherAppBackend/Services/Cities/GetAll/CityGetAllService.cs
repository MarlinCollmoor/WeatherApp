using WeatherAppBackend.Data.Cities.GetAll;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.Cities.GetAll;

public class CityGetAllService(ICityGetAllRepository cityGetAllRepository) : ICityGetAllService
{
    public async Task<IEnumerable<City>> GetAll()
    {
        return await cityGetAllRepository.GetAll();
    }
}