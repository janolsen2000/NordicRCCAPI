namespace NordicRCCAPI.Models
{
    public class TimeSerie
    {
        public int Id { get; set; }

        public DateTime Timestamp { get; set; }

        public required string BiddingZone { get; set; } = string.Empty;

        public decimal Production { get; set; }

        public decimal Consumption { get; set; }
    }
}
