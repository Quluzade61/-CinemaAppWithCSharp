using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Models;
using CinemaApp.BLL.Factories;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Services
{
    public class SessionService
    {
        private const int CleaningMinutes = 15;

        private readonly IMovieRepository _movieRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITicketRepository _ticketRepository;

        public SessionService(StorageType storageType)
        {
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
            _sessionRepository = RepositoryFactory.CreateSessionRepository(storageType);
            _ticketRepository = RepositoryFactory.CreateTicketRepository(storageType);
        }

        public List<SessionDto> GetAll()
        {
            var movies = _movieRepository.GetAll();

            var tickets = _ticketRepository.GetAll();

            return _sessionRepository.GetAll()
                .OrderBy(s => s.StartTime)
                .Select(s =>
            {
                var movie = movies.FirstOrDefault(m => m.Id == s.MovieId);
                int soldCount = tickets.Count(t => t.SessionId == s.Id);
                return ToDto(s, movie, soldCount);
            })
            .ToList();
        }

        public SessionDto? GetById(int id)
        {
            var session = _sessionRepository.GetById(id);

            if (session == null)
            {
                return null;
            }

            var tickets = _ticketRepository.GetAll();

            var movie = _movieRepository.GetById(session.MovieId);
            var soldCount = tickets.Count(t => t.SessionId == session.Id);
            return ToDto(session, movie, soldCount);
        }

        public List<SessionDto> GetTodaySessions()
        {
            return GetAll().Where(s => s.StartTime.Date == DateTime.Today).ToList();
        }

        public SessionDto Add(SessionDto sessionDto)
        {
            var movie = ValidateSession(sessionDto);

            var session = new Session
            {
                MovieId = sessionDto.MovieId,
                Hall = sessionDto.Hall,
                Price = sessionDto.Price,
                StartTime = sessionDto.StartTime
            };

            var added = _sessionRepository.Add(session);
            return ToDto(added, movie, 0);
        }

        public void Update(SessionDto sessionDto)
        {
            var existSession = _sessionRepository.GetById(sessionDto.Id);

            if (existSession == null)
            {
                throw new BusinessException($"Session #{sessionDto.Id} Not Found.");
            }

            int soldCount = _ticketRepository.GetAll().Count(t => t.SessionId == sessionDto.Id);

            if (soldCount > 0 && (sessionDto.MovieId != existSession.MovieId || sessionDto.Hall != existSession.Hall))
            {
                throw new BusinessException($"This Session Has {soldCount} Sold Ticket(s); Movie or Hall Cannot be Changed.");
            }

            ValidateSession(sessionDto, excludeId: sessionDto.Id);

            var updated = new Session
            {
                Id = sessionDto.Id,
                MovieId = sessionDto.MovieId,
                Hall = sessionDto.Hall,
                Price = sessionDto.Price,
                StartTime = sessionDto.StartTime
            };

            _sessionRepository.Update(updated);
        }

        public void Delete(int id)
        {
            var existSession = _sessionRepository.GetById(id);

            if (existSession == null)
            {
                throw new BusinessException($"Session #{id} Not Found.");
            }

            int soldCount = _ticketRepository.GetAll().Count(t => t.SessionId == id);

            if (soldCount > 0)
            {
                throw new BusinessException($"This Session Has {soldCount} Sold Ticket(s) And Cannot be Deleted.");
            }

            _sessionRepository.Delete(id);
        }

        private Movie ValidateSession(SessionDto sessionDto, int? excludeId = null)
        {
            var movie = _movieRepository.GetById(sessionDto.MovieId);

            if (movie == null)
            {
                throw new BusinessException($"Movie #{sessionDto.MovieId} Not Found.");
            }

            if (sessionDto.Hall < 1 || sessionDto.Hall > 3)
            {
                throw new BusinessException("Hall Must be 1, 2, or 3.");
            }

            if (sessionDto.Price <= 0)
            {
                throw new BusinessException("Price Must be Greater Than 0.");
            }

            if (sessionDto.StartTime < DateTime.Now)
            {
                throw new BusinessException("Session Cannot be Scheduled in the Past.");
            }

            DateTime newStart = sessionDto.StartTime;
            DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + CleaningMinutes);

            var movies = _movieRepository.GetAll();
            var sameHallSessions = _sessionRepository.GetAll()
                .Where(s => s.Hall == sessionDto.Hall && s.Id != excludeId);

            foreach (var existing in sameHallSessions)
            {
                var existMovie = movies.FirstOrDefault(m => m.Id == existing.MovieId);

                if (existMovie == null) continue;

                DateTime existStart = existing.StartTime;
                DateTime existEnd = existStart.AddMinutes(existMovie.DurationMinutes + CleaningMinutes);

                if (newStart < existEnd && existStart < newEnd)
                {
                    throw new BusinessException($"Hall {sessionDto.Hall} is Busy at this Time: {existStart:HH:mm}-{existEnd:HH:mm} '{existMovie.Title}'");
                }
            }

            return movie;
        }

        private static SessionDto ToDto(Session session, Movie? movie, int soldCount)
        {
            int durationMinutes = movie?.DurationMinutes ?? 0;
            int movieAgeLimit = movie?.AgeLimit ?? 0;

            return new SessionDto
            {
                Id = session.Id,
                MovieId = session.MovieId,
                Hall = session.Hall,
                Price = session.Price,
                StartTime = session.StartTime,

                MovieTitle = movie?.Title ?? "Unknown",
                MovieAgeLimit = movieAgeLimit,
                SoldCount = soldCount,
                EndTime = session.StartTime.AddMinutes(durationMinutes + CleaningMinutes)
            };
        }
    }
}