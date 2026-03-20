using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.GetAll;

public interface ICityGetAllService
{
    Task<Result<IEnumerable<City>>> GetAll();
}