using Microsoft.EntityFrameworkCore;

namespace NordicRCCAPI.Models
{
    public class NordicRCC_Context: DbContext 
    {

        public NordicRCC_Context(DbContextOptions<NordicRCC_Context> options) : base(options)
        {}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();
        }

        public DbSet<TimeSerie> TimeSeries { get; set; }
    }
}
