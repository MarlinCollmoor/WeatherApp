using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.Cities.Delete;

public class CityDeleteRepository(AppDbContext appDbContext) : ICityDeleteRepository
{
    public async Task<bool> Delete(Guid id)
    {
        var city = await appDbContext.Cities
            .FirstOrDefaultAsync(c => c.Id == id);

        if (city == null) return false;

        appDbContext.Cities.Remove(city);
        await appDbContext.SaveChangesAsync();
        return true;
    }
}