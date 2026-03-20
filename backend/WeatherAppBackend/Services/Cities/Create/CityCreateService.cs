using WeatherAppBackend.Data.Cities.Create;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Create;

public class CityCreateService(
    ICityCreateRepository cityCreateRepository,
    IGetCityCoordinatesByCityNameService getCityCoordinatesByCityNameService) : ICityCreateService
{
    public async Task<Result<City>> Create(City city)
    {
        var coordinatesResult = await getCityCoordinatesByCityNameService.GetCityCoordinatesByCityName(city.Name);
        
        if (coordinatesResult is Success<CityCoordinates> successCoordinates)
        {
            city.Latitude = successCoordinates.Data.Latitude;
            city.Longitude = successCoordinates.Data.Longitude;
        }
        else if (coordinatesResult is ExternalServiceError<CityCoordinates> externalError)
        {
            return new ExternalServiceError<City>(externalError.Message);
        }

        return await cityCreateRepository.Create(city);
    }
}