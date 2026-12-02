using Microsoft.AspNetCore.Mvc;
using NordicRCCAPI.Models;

namespace NordicRCCAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class TimeSerieController : ControllerBase
    {

        private readonly TimeSeriesContext _context;


        public TimeSerieController(TimeSeriesContext context)
        {
            _context = context;
            _context.Database.EnsureCreated(); // Ensure the database is created

        }

        [HttpGet(Name = "GetTimeSeries")]
        public IEnumerable<TimeSerie> GetTimeSeries()

        {
            return _context.TimeSeries.ToArray(); // Implement your logic to retrieve time series data here
        }
    }
}
