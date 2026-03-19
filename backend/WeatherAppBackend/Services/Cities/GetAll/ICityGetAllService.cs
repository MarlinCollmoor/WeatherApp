using WeatherAppBackend.Models;

namespace WeatherAppBackend.Services.Cities.GetAll;

public interface ICityGetAllService
{
    Task<IEnumerable<City>> GetAll();
}