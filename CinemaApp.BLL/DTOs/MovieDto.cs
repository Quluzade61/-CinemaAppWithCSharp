using CinemaApp.DAL.Models;

namespace CinemaApp.BLL.DTOs
{
    public class MovieDto : BaseClass
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int DurationMinutes { get; set; }
        public int AgeLimit { get; set; }
    }
}