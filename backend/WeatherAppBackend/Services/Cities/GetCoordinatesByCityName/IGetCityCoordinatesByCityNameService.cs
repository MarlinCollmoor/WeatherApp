namespace WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;

public record CityCoordinates(double Latitude, double Longitude);

public interface IGetCityCoordinatesByCityNameService
{
    Task<CityCoordinates?> GetCityCoordinatesByCityName(string cityName);
}