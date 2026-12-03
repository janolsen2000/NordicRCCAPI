using Microsoft.EntityFrameworkCore;
using NordicRCCAPI.Controllers;
using NordicRCCAPI.Models;

namespace NordicRCCAPI.Tests;

public class TimeSeriesControllerTests
{
    [Fact]
    public void GetTimeSeries_FiltersByZoneAndInclusiveDateRange()
    {
        var options = new DbContextOptionsBuilder<NordicRCC_Context>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new NordicRCC_Context(options);
        var controller = new TimeSeriesController(context);

        var from = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddDays(1);

        context.TimeSeries.AddRange(
            new TimeSerie { Id = 100, Timestamp = from, BiddingZone = "Zone A" },
            new TimeSerie { Id = 101, Timestamp = to, BiddingZone = "Zone A" },
            new TimeSerie { Id = 102, Timestamp = from.AddHours(1), BiddingZone = "Zone B" },
            new TimeSerie { Id = 103, Timestamp = from.AddTicks(-1), BiddingZone = "Zone A" });
        context.SaveChanges();

        var result = controller.GetTimeSeries("Zone A", from, to).ToArray();

        Assert.Equal(2, result.Length);
        Assert.Contains(result, item => item.Id == 100);
        Assert.Contains(result, item => item.Id == 101);
    }
}