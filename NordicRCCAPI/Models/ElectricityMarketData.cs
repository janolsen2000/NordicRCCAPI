using Microsoft.EntityFrameworkCore;

namespace NordicRCCAPI.Models
{
    public class ElectricityMarketDataContext : DbContext
    {
        public ElectricityMarketDataContext(DbContextOptions<ElectricityMarketDataContext> options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();
        }

        public DbSet<TimeSerie> TimeSeries { get; set; }

    }
}
