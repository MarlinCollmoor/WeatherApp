using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.GetAll;

public class CityGetAllRepository(AppDbContext appDbContext) : ICityGetAllRepository
{
    public async Task<IEnumerable<City>> GetAll()
    {
        var dbCities = await appDbContext.Cities.ToListAsync();
        return dbCities.Select(dbCity => dbCity.ToDomainModel());
    }
}