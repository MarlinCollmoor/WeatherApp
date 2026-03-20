using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.GetSelected;

public interface ICityGetSelectedRepository
{
    Task<Result<City>> GetSelected();
}