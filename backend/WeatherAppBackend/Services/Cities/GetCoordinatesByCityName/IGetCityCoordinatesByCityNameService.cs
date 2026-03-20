using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;

public record CityCoordinates(double Latitude, double Longitude);

public interface IGetCityCoordinatesByCityNameService
{
    Task<Result<CityCoordinates>> GetCityCoordinatesByCityName(string cityName);
}