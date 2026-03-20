using WeatherAppBackend.Data.DbModels;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Mappers;

public static class WeatherEntryMapper
{
    public static WeatherEntry ToDomainModel(this DbWeatherEntry dbModel)
    {
        return new WeatherEntry
        {
            Id = dbModel.Id,
            CityId = dbModel.CityId,
            TemperatureInCelsius = dbModel.TemperatureInCelsius,
            WindSpeedInKilometersPerHour = dbModel.WindSpeedInKilometersPerHour,
            HumidityInPercent = dbModel.HumidityInPercent,
            PrecipitationProbabilityInPercent = dbModel.PrecipitationProbabilityInPercent,
            RetrievedAtUtc = dbModel.RetrievedAtUtc
        };
    }

    public static DbWeatherEntry ToDbModel(this WeatherEntry domain)
    {
        return new DbWeatherEntry
        {
            Id = domain.Id,
            CityId = domain.CityId,
            TemperatureInCelsius = domain.TemperatureInCelsius,
            WindSpeedInKilometersPerHour = domain.WindSpeedInKilometersPerHour,
            HumidityInPercent = domain.HumidityInPercent,
            PrecipitationProbabilityInPercent = domain.PrecipitationProbabilityInPercent,
            RetrievedAtUtc = domain.RetrievedAtUtc
        };
    }
}