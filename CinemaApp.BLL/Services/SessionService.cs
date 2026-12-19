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

        private readonly ISessionRepository _sessionRepository;
        private readonly IMovieRepository _movieRepository;

        public SessionService(StorageType storageType)
        {
            _sessionRepository = RepositoryFactory.CreateSessionRepository(storageType);
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
        }

        public List<SessionDto> GetAll()
        {
            var movies = _movieRepository.GetAll();

            return _sessionRepository.GetAll()
                .OrderBy(s => s.StartTime)
                .Select(s =>
            {
                var movie = movies.FirstOrDefault(m => m.Id == s.MovieId);
                return ToDto(s, movie);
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

            var movie = _movieRepository.GetById(session.MovieId);
            return ToDto(session, movie);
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
            return ToDto(added, movie);
        }

        public void Update(SessionDto sessionDto)
        {
            var existSession = _sessionRepository.GetById(sessionDto.Id);

            if (existSession == null)
            {
                throw new BusinessException($"Session #{sessionDto.Id} Not Found.");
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

        private static SessionDto ToDto(Session session, Movie? movie)
        {
            int durationMinutes = movie?.DurationMinutes ?? 0;

            return new SessionDto
            {
                Id = session.Id,
                MovieId = session.MovieId,
                Hall = session.Hall,
                Price = session.Price,
                StartTime = session.StartTime,

                MovieTitle = movie?.Title ?? "Unknown",
                SoldCount = 0,
                EndTime = session.StartTime.AddMinutes(durationMinutes + CleaningMinutes)
            };
        }
    }
}