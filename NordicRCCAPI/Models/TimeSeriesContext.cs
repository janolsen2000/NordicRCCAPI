using Microsoft.EntityFrameworkCore;

namespace NordicRCCAPI.Models
{
    public class TimeSeriesContext:DbContext
    {
        public TimeSeriesContext(DbContextOptions<TimeSeriesContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();
        }

        public DbSet<TimeSerie> TimeSeries { get; set; }
    }
}
