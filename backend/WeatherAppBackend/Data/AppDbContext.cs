using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Models;

namespace WeatherAppBackend.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
    {
        public DbSet<City> Cities => Set<City>();
        public DbSet<WeatherEntry> WeatherEntries => Set<WeatherEntry>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>(city =>
            {
                city.HasKey(x => x.Id);
                city.Property(x => x.Name).IsRequired();

                city.HasOne(c => c.WeatherEntry)
                    .WithOne(w => w.City)
                    .HasForeignKey<WeatherEntry>(e => e.CityId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<WeatherEntry>(weatherEntries =>
            {
                weatherEntries.HasKey(x => x.Id);
            });
        }
    }
}