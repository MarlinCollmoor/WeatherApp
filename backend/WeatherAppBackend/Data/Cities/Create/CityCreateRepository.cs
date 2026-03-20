using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Create;

public class CityCreateRepository(AppDbContext appDbContext) : ICityCreateRepository
{
    public async Task<Result<City>> Create(City city)
    {
        try
        {
            city.Id = Guid.NewGuid();
            appDbContext.Cities.Add(city.ToDbModel());
            await appDbContext.SaveChangesAsync();
            var dbCity = await appDbContext.Cities.FirstOrDefaultAsync(dbCity => dbCity.Id == city.Id);
            
            if (dbCity == null)
            {
                return new InternalError<City>("Failed to retrieve created city");
            }

            return new Success<City>(dbCity.ToDomainModel());
        }
        catch (Exception ex)
        {
            return new InternalError<City>($"Failed to create city: {ex.Message}");
        }
    }
}