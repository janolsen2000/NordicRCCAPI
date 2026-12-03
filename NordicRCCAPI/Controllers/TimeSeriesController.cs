using NordicRCCAPI.Models;
using Microsoft.AspNetCore.Mvc;


namespace NordicRCCAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimeSeriesController : ControllerBase
    {
 
        private readonly NordicRCC_Context _context;


        public TimeSeriesController(NordicRCC_Context context)
        {
            _context = context;

            _context.Database.EnsureCreated();
        }


        [HttpGet]
        public IEnumerable<TimeSerie> GetTimeSeries(
        [FromQuery] string? biddingZone,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
        {
            var query = _context.TimeSeries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(biddingZone))
                query = query.Where(x => x.BiddingZone == biddingZone);
            if (from.HasValue)
                query = query.Where(x => x.Timestamp >= from.Value);
            if (to.HasValue)
                query = query.Where(x => x.Timestamp <= to.Value);

            return query.ToArray();
        }


        [HttpGet, Route("{id}")]
        public ActionResult<TimeSerie> GetTimeSerieById(int id)
        {
            var timeSerie = _context.TimeSeries.FirstOrDefault(x => x.Id == id);
            if (timeSerie == null)
                return NotFound();
            return Ok(timeSerie);
        }

        [HttpPost]
        public ActionResult<TimeSerie> AddTimeSerie(TimeSerie newTimeSerie)
        {
            if (newTimeSerie == null)
                return BadRequest();
            if (_context.TimeSeries.Any(ts => ts.Id == newTimeSerie.Id))
            {
                return Conflict($"A TimeSerie with id {newTimeSerie.Id} already exists.");
            }
            _context.TimeSeries.Add(newTimeSerie);
            _context.SaveChanges();
            var antal = _context.TimeSeries.Count();
            return CreatedAtAction(nameof(GetTimeSerieById), new { id = newTimeSerie.Id }, newTimeSerie);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTimeSerie(int id, TimeSerie updatedTimeSerie)
        {
            var timeSerie = _context.TimeSeries.FirstOrDefault(x => x.Id == id);
            if (timeSerie == null)
                return NotFound();
            if (!_context.TimeSeries.Any(ts => ts.Id == updatedTimeSerie.Id))
            {
                return Conflict($"A TimeSerie with id {updatedTimeSerie.Id} doesn't exist.");
            }
            timeSerie.Id = updatedTimeSerie.Id;
            timeSerie.Timestamp = updatedTimeSerie.Timestamp;
            timeSerie.BiddingZone = updatedTimeSerie.BiddingZone;
            timeSerie.Production = updatedTimeSerie.Production;
            timeSerie.Consumption = updatedTimeSerie.Consumption;
            _context.TimeSeries.Update(timeSerie);
            _context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteTimeSerie(int id)
        {
            var timeSerie = _context.TimeSeries.FirstOrDefault(x => x.Id == id);
            if (timeSerie == null)
                return NotFound();

            _context.TimeSeries.Remove(timeSerie);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
