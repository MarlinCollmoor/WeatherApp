using WeatherAppBackend.Data.Cities.GetSelected;
using WeatherAppBackend.Data.WeatherEntries.Create;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

public class WeatherEntryGetFromSelectedCityService(
    ICityGetSelectedRepository cityGetSelectedRepository,
    IWeatherEntryGetFromApiByCityCoordinatesService weatherEntryGetFromApiByCityCoordinatesService,
    IWeatherEntryCreateRepository weatherEntryCreateRepository) : IWeatherEntryGetFromSelectedCityService
{
    public async Task<Result<WeatherEntry>> GetFromSelectedCity()
    {
        var selectedCityResult = await cityGetSelectedRepository.GetSelected();
        if (selectedCityResult is not Success<City> successCity)
        {
            return selectedCityResult switch
            {
                NotFound<City> notFound => new NotFound<WeatherEntry>(notFound.Message),
                _ => new InternalError<WeatherEntry>("Failed to retrieve selected city")
            };
        }

        var selectedCity = successCity.Data;

        var weatherEntryResult = await weatherEntryGetFromApiByCityCoordinatesService
            .GetFromApiByCityCoordinates(selectedCity!.Latitude, selectedCity.Longitude);

        if (weatherEntryResult is not Success<WeatherEntry> successWeatherEntry)
        {
            return weatherEntryResult switch
            {
                ExternalServiceError<WeatherEntry> externalError => new ExternalServiceError<WeatherEntry>(externalError.Message),
                _ => new InternalError<WeatherEntry>("Failed to retrieve weather data")
            };
        }

        var weatherEntry = successWeatherEntry.Data;
        weatherEntry!.CityId = selectedCity.Id;

        var createResult = await weatherEntryCreateRepository.Create(weatherEntry);
        return createResult switch
        {
            Success<WeatherEntry> success => success,
            InternalError<WeatherEntry> internalError => new InternalError<WeatherEntry>(internalError.Message),
            _ => new InternalError<WeatherEntry>("Failed to create weather entry")
        };
    }
}