using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.Mappers;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data.WeatherEntries.Create;

public class WeatherEntryCreateRepository(AppDbContext appDbContext): IWeatherEntryCreateRepository
{
    public async Task<WeatherEntry?> Create(WeatherEntry weatherEntry)
    {
        weatherEntry.Id = Guid.NewGuid();
        appDbContext.WeatherEntries.Add(weatherEntry.ToDbModel());
        await appDbContext.SaveChangesAsync();
        var dbWeatherEntry = await appDbContext.WeatherEntries.FirstOrDefaultAsync(dbWeatherEntry => dbWeatherEntry.Id == weatherEntry.Id);
        return dbWeatherEntry?.ToDomainModel();
    }
}