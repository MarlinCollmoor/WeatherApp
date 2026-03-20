using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.GetAll;

public interface ICityGetAllRepository
{
    Task<Result<IEnumerable<City>>> GetAll();
}