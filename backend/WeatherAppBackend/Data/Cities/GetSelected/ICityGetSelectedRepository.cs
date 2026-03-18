using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.GetSelected;

public interface ICityGetSelectedRepository
{
    Task<City?> GetSelected();
}