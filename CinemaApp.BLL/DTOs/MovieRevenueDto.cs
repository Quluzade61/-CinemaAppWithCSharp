namespace CinemaApp.BLL.DTOs
{
    public class MovieRevenueDto
    {
        public string MovieTitle { get; set; } = string.Empty;
        public int TicketCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}