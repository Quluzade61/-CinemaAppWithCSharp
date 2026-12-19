using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Enums;
using CinemaApp.BLL.Factories;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Services
{
    public class ReportService
    {
        private const int TotalSeatsPerHall = 40;

        private readonly IMovieRepository _movieRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITicketRepository _ticketRepository;

        public ReportService(StorageType storageType)
        {
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
            _sessionRepository = RepositoryFactory.CreateSessionRepository(storageType);
            _ticketRepository = RepositoryFactory.CreateTicketRepository(storageType);
        }

        public List<MovieRevenueDto> GetRevenueByMovie()
        {
            var movies = _movieRepository.GetAll();
            var sessions = _sessionRepository.GetAll();
            var tickets = _ticketRepository.GetAll();

            var sessionToMovie = sessions.ToDictionary(s => s.Id, s => s.MovieId);

            var statsByMovie = tickets
                .Where(t => sessionToMovie.ContainsKey(t.SessionId))
                .GroupBy(t => sessionToMovie[t.SessionId])
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Count = g.Count(),
                        Revenue = g.Sum(t => t.Price)
                    });

            return movies
                .Select(m =>
                {
                    statsByMovie.TryGetValue(m.Id, out var stat);
                    return new MovieRevenueDto
                    {
                        MovieTitle = m.Title,
                        TicketCount = stat?.Count ?? 0,
                        TotalRevenue = stat?.Revenue ?? 0m
                    };
                })
                .OrderByDescending(r => r.TotalRevenue)
                .ThenByDescending(r => r.TicketCount)
                .ToList();
        }

        public List<SessionOccupancyDto> GetSessionOccupancy()
        {
            var movies = _movieRepository.GetAll().ToDictionary(m => m.Id, m => m.Title);
            var sessions = _sessionRepository.GetAll();
            var tickets = _ticketRepository.GetAll();

            var soldBySession = tickets
                .GroupBy(t => t.SessionId)
                .ToDictionary(g => g.Key, g => g.Count());

            return sessions
                .OrderBy(s => s.StartTime)
                .Select(s =>
                {
                    soldBySession.TryGetValue(s.Id, out int soldCount);
                    movies.TryGetValue(s.MovieId, out string? title);

                    return new SessionOccupancyDto
                    {
                        SessionId = s.Id,
                        MovieTitle = title ?? "Unknown",
                        Hall = s.Hall,
                        StartTime = s.StartTime,
                        SoldCount = soldCount,
                        TotalSeats = TotalSeatsPerHall,
                        OccupancyPercent = (double)soldCount / TotalSeatsPerHall * 100.0
                    };
                })
                .ToList();
        }
    }
}