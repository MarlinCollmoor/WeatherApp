using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Select;

public class CitySelectRepository(AppDbContext appDbContext) : ICitySelectRepository
{
    public async Task<Result<City>> Select(Guid id)
    {
        try
        {
            var city = await appDbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);
            if (city == null)
            {
                return new NotFound<City>($"City with id {id} not found");
            }

            var others = appDbContext.Cities.Where(c => c.IsSelected && c.Id != id);
            await foreach (var otherCity in others.AsAsyncEnumerable())
            {
                otherCity.IsSelected = false;
            }

            city.IsSelected = true;
            await appDbContext.SaveChangesAsync();

            var dbCity = await appDbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);
            return new Success<City>(dbCity!.ToDomainModel());
        }
        catch (Exception ex)
        {
            return new InternalError<City>($"Failed to select city: {ex.Message}");
        }
    }
}