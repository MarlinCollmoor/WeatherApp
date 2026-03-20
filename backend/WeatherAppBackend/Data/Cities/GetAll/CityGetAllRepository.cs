using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.GetAll;

public class CityGetAllRepository(AppDbContext appDbContext) : ICityGetAllRepository
{
    public async Task<Result<IEnumerable<City>>> GetAll()
    {
        try
        {
            var dbCities = await appDbContext.Cities.ToListAsync();
            var cities = dbCities.Select(dbCity => dbCity.ToDomainModel());
            return new Success<IEnumerable<City>>(cities);
        }
        catch (Exception ex)
        {
            return new InternalError<IEnumerable<City>>($"Failed to retrieve cities: {ex.Message}");
        }
    }
}