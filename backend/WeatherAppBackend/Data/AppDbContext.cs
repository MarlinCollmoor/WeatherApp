using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
    {
        public DbSet<City> Cities => Set<City>();
        public DbSet<WeatherData> WeatherEntries => Set<WeatherData>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>(city =>
            {
                city.HasKey(x => x.Id);
                city.Property(x => x.Id).ValueGeneratedOnAdd();
                city.Property(x => x.Name).IsRequired();

                city.HasMany(c => c.WeatherEntries)
                    .WithOne(w => w.City)
                    .HasForeignKey(w => w.CityId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<WeatherData>(weatherData =>
            {
                weatherData.HasKey(x => x.Id);
                weatherData.Property(x => x.Id).ValueGeneratedOnAdd();
            });
        }
    }
}