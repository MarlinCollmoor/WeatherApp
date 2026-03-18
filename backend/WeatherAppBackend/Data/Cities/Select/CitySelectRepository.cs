using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Select;

public class CitySelectRepository(AppDbContext appDbContext) : ICitySelectRepository
{
    public async Task<City?> Select(Guid id)
    {
        var city = await appDbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);
        if (city == null) return null;

        var others = appDbContext.Cities.Where(c => c.IsSelected && c.Id != id);
        await foreach (var otherCity in others.AsAsyncEnumerable())
        {
            otherCity.IsSelected = false;
        }

        city.IsSelected = true;

        await appDbContext.SaveChangesAsync();

        var dbCity = await appDbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);
        return dbCity?.ToDomainModel();
    }
}