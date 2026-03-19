using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.GetAll;

public interface ICityGetAllRepository
{
    Task<IEnumerable<City>> GetAll();
}