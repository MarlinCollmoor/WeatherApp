using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.GetSelected;

public class CityGetSelectedRepository(AppDbContext appDbContext): ICityGetSelectedRepository
{
    public async Task<City?> GetSelected()
    {
        var dbCity = await appDbContext.Cities
                                 .Include(city => city.WeatherEntry)
                                 .FirstOrDefaultAsync(dbCity => dbCity.IsSelected);
        return dbCity?.ToDomainModel();
    }
}