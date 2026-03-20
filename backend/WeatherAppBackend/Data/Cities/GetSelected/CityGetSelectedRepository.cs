    using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.GetSelected;

public class CityGetSelectedRepository(AppDbContext appDbContext) : ICityGetSelectedRepository
{
    public async Task<Result<City>> GetSelected()
    {
        try
        {
            var dbCity = await appDbContext.Cities
                .Include(city => city.WeatherEntry)
                .FirstOrDefaultAsync(dbCity => dbCity.IsSelected);

            if (dbCity == null)
            {
                return new NotFound<City>("No city is currently selected");
            }

            return new Success<City>(dbCity.ToDomainModel());
        }
        catch (Exception ex)
        {
            return new InternalError<City>($"Failed to retrieve selected city: {ex.Message}");
        }
    }
}