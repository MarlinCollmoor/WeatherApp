using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Delete;

public class CityDeleteRepository(AppDbContext appDbContext) : ICityDeleteRepository
{
    public async Task<Result<bool>> Delete(Guid id)
    {
        try
        {
            var city = await appDbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);

            if (city == null)
            {
                return new NotFound<bool>($"City with id {id} not found");
            }

            appDbContext.Cities.Remove(city);
            await appDbContext.SaveChangesAsync();
            return new Success<bool>(true);
        }
        catch (Exception ex)
        {
            return new InternalError<bool>($"Failed to delete city: {ex.Message}");
        }
    }
}