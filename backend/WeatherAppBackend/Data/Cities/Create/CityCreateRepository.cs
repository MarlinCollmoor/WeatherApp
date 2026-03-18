using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Create;

public class CityCreateRepository(AppDbContext appDbContext): ICityCreateRepository
{
    public async Task<City?> Create(City city)
    {
        city.Id = Guid.NewGuid();
        city.IsSelected = true;
        appDbContext.Cities.Add(city.ToDbModel());
        await appDbContext.SaveChangesAsync();
        var dbCity = await appDbContext.Cities.FirstOrDefaultAsync(dbCity => dbCity.Id == city.Id);
        return dbCity?.ToDomainModel();
    }
}