using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data.DbModels;

namespace WeatherAppBackend.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
    {
        public DbSet<DbCity> Cities => Set<DbCity>();
        public DbSet<DbWeatherEntry> WeatherEntries => Set<DbWeatherEntry>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DbCity>(city =>
            {
                city.HasKey(x => x.Id);
                city.Property(x => x.Name).IsRequired();

                city.HasOne(c => c.WeatherEntry)
                    .WithOne(w => w.City)
                    .HasForeignKey<DbWeatherEntry>(e => e.CityId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            
            modelBuilder.Entity<DbWeatherEntry>(weatherEntries =>
            {
                weatherEntries.HasKey(x => x.Id);
            });
        }
    }
}