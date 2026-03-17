using Microsoft.EntityFrameworkCore;

namespace WeatherAppBackend.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> opts) : DbContext(opts)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}