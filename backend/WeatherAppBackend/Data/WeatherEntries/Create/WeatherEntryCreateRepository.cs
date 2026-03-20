using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.WeatherEntries.Create;

public class WeatherEntryCreateRepository(AppDbContext appDbContext) : IWeatherEntryCreateRepository
{
    public async Task<Result<WeatherEntry>> Create(WeatherEntry weatherEntry)
    {
        try
        {
            weatherEntry.Id = Guid.NewGuid();
            appDbContext.WeatherEntries.Add(weatherEntry.ToDbModel());
            await appDbContext.SaveChangesAsync();
            var dbWeatherEntry = await appDbContext.WeatherEntries.FirstOrDefaultAsync(dbWeatherEntry => dbWeatherEntry.Id == weatherEntry.Id);
            
            if (dbWeatherEntry == null)
            {
                return new InternalError<WeatherEntry>("Failed to retrieve created weather entry");
            }

            return new Success<WeatherEntry>(dbWeatherEntry.ToDomainModel());
        }
        catch (Exception ex)
        {
            return new InternalError<WeatherEntry>($"Failed to create weather entry: {ex.Message}");
        }
    }
}