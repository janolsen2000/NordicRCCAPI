using Microsoft.EntityFrameworkCore;

namespace NordicRCCAPI.Models
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder) => modelBuilder.Entity<TimeSerie>().HasData(
                new TimeSerie { Id = 1, Timestamp = DateTime.Today.AddDays(-1), BiddingZone = "Zone 3", Consumption = 10, Production = 100 },
                new TimeSerie { Id = 2, Timestamp = DateTime.Today.AddDays(-1), BiddingZone = "Zone 2", Consumption = 100, Production = 300 },
                new TimeSerie { Id = 3, Timestamp = DateTime.Today.AddDays(-7), BiddingZone = "Zone 1", Consumption = 200, Production = 500 },
                new TimeSerie { Id = 4, Timestamp = DateTime.Today.AddDays(-7), BiddingZone = "Zone 1", Consumption = 10, Production = 100 },
                new TimeSerie { Id = 5, Timestamp = DateTime.Today.AddDays(-14), BiddingZone = "Zone 2", Consumption = 100, Production = 300 },
                new TimeSerie { Id = 6, Timestamp = DateTime.Today.AddDays(-14), BiddingZone = "Zone 3", Consumption = 200, Production = 500 }
         );
    }
}
