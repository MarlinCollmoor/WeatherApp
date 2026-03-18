using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.WeatherEntries.Create;

public class WeatherEntryCreateRepository(AppDbContext appDbContext): IWeatherEntryCreateRepository
{
    public async Task<WeatherEntry?> Create(WeatherEntry weatherEntry)
    {
        weatherEntry.Id = Guid.NewGuid();
        appDbContext.WeatherEntries.Add(weatherEntry);
        await appDbContext.SaveChangesAsync();
        return await appDbContext.WeatherEntries.FirstOrDefaultAsync(dbWeatherEntry => dbWeatherEntry.Id == weatherEntry.Id);
    }
}