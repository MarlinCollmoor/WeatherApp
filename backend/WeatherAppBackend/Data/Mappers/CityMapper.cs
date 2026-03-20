using WeatherAppBackend.Data.DbModels;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Mappers;

public static class CityMapper
{
    public static City ToDomainModel(this DbCity dbModel)
    {
        return new City
        {
            Id = dbModel.Id,
            Name = dbModel.Name,
            Latitude = dbModel.Latitude,
            Longitude = dbModel.Longitude,
            IsSelected = dbModel.IsSelected
        };
    }

    public static DbCity ToDbModel(this City domain)
    {
        return new DbCity
        {
            Id = domain.Id,
            Name = domain.Name,
            Latitude = domain.Latitude,
            Longitude = domain.Longitude,
            IsSelected = domain.IsSelected
        };
    }
}