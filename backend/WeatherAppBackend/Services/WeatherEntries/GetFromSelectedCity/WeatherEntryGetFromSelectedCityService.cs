using WeatherAppBackend.Data.Cities.GetSelected;
using WeatherAppBackend.Data.WeatherEntries.Create;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;

namespace WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

public class WeatherEntryGetFromSelectedCityService(ICityGetSelectedRepository cityGetSelectedRepository, 
                                                    IWeatherEntryGetFromApiByCityCoordinatesService weatherEntryGetFromApiByCityCoordinatesService,
                                                    IWeatherEntryCreateRepository weatherEntryCreateRepository): IWeatherEntryGetFromSelectedCityService
{
    public async Task<WeatherEntry?> GetFromSelectedCity()
    {
        var selectedCity = await cityGetSelectedRepository.GetSelected();
        if (selectedCity == null)
        {
            return null;
        }

        var isLastRetrievedWeatherYoungerThan15Minutes = selectedCity.WeatherEntry?.RetrievedAtUtc > DateTime.UtcNow - TimeSpan.FromMinutes(15);
        if (isLastRetrievedWeatherYoungerThan15Minutes)
        {
            return selectedCity.WeatherEntry;
        }

        var weatherEntry = await weatherEntryGetFromApiByCityCoordinatesService.GetFromApiByCityCoordinates(selectedCity.Latitude, selectedCity.Longitude);

        if (weatherEntry == null)
        {
            return null;
        }
        
        weatherEntry.CityId = selectedCity.Id;
        
        return await weatherEntryCreateRepository.Create(weatherEntry);
    }
}