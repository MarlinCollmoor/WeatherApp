using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Create;

public class CityCreateRepository(AppDbContext appDbContext): ICityCreateRepository
{
    public async Task<City?> Create(City city)
    {
        city.Id = Guid.NewGuid();
        city.IsSelected = true;
        appDbContext.Cities.Add(city);
        await appDbContext.SaveChangesAsync();
        return await appDbContext.Cities.FirstOrDefaultAsync(dbCity => dbCity.Id == city.Id);
    }
}