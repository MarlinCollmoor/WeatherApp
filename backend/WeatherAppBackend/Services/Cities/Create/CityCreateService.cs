using WeatherAppBackend.Data.Cities.Create;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;

namespace WeatherAppBackend.Services.Cities.Create;

public class CityCreateService(ICityCreateRepository cityCreateRepository, IGetCityCoordinatesByCityNameService getCityCoordinatesByCityNameService): ICityCreateService
{
    public async Task<City?> Create(City city)
    {
        var coordinates = await getCityCoordinatesByCityNameService.GetCityCoordinatesByCityName(city.Name);
        if (coordinates != null)
        {
            city.Latitude = coordinates.Latitude;
            city.Longitude = coordinates.Longitude;
        }
        return await cityCreateRepository.Create(city);
    }
}