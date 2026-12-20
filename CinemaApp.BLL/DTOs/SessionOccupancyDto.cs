namespace CinemaApp.BLL.DTOs
{
    public class SessionOccupancyDto
    {
        public int SessionId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public int Hall { get; set; }
        public DateTime StartTime { get; set; }

        public int SoldCount { get; set; }
        public int TotalSeats { get; set; } = 40;
        public double OccupancyPercent { get; set; }
    }
}