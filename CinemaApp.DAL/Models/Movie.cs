namespace CinemaApp.DAL.Models
{
    public class Movie : BaseClass
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int DurationMinutes { get; set; }
        public int AgeLimit { get; set; }
    }
}