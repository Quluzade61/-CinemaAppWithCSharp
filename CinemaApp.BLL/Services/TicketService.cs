using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Enums;
using CinemaApp.DAL.Models;
using CinemaApp.BLL.Factories;
using CinemaApp.BLL.Exceptions;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.BLL.Services
{
    public class TicketService
    {
        private const int MaxRows = 5;
        private const int MaxSeatsPerRow = 8;
        private const int ReturnDeadlineMinutes = 60;

        private readonly IMovieRepository _movieRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITicketRepository _ticketRepository;

        public TicketService(StorageType storageType)
        {
            _movieRepository = RepositoryFactory.CreateMovieRepository(storageType);
            _sessionRepository = RepositoryFactory.CreateSessionRepository(storageType);
            _ticketRepository = RepositoryFactory.CreateTicketRepository(storageType);
        }

        public TicketDto? GetById(int id)
        {
            var ticket = _ticketRepository.GetById(id);

            if (ticket == null)
            {
                return null;
            }

            var session = _sessionRepository.GetById(ticket.SessionId);
            var movie = session == null ? null : _movieRepository.GetById(session.MovieId);
            return ToDto(ticket, session, movie);
        }

        public List<TicketDto> GetBySessionId(int sessionId)
        {
            var session = _sessionRepository.GetById(sessionId);

            if (session == null)
            {
                throw new BusinessException($"Session #{sessionId} not found.");
            }

            var movie = _movieRepository.GetById(session.MovieId);

            return _ticketRepository.GetAll()
                .Where(t => t.SessionId == sessionId)
                .OrderBy(t => t.Row)
                .ThenBy(t => t.Seat)
                .Select(t => ToDto(t, session, movie))
                .ToList();
        }

        public TicketDto SellTicket(int sessionId, int row, int seat, string customerName, int customerAge)
        {
            var session = _sessionRepository.GetById(sessionId);

            if (session == null)
            {
                throw new BusinessException($"Session #{sessionId} Not Found.");
            }

            var movie = _movieRepository.GetById(session.MovieId);

            if (movie == null)
            {
                throw new BusinessException($"Movie #{session.MovieId} Not Found.");
            }

            if (session.StartTime <= DateTime.Now)
            {
                throw new BusinessException("Session Has Already Started.");
            }

            if (row < 1 || row > MaxRows || seat < 1 || seat > MaxSeatsPerRow)
            {
                throw new BusinessException($"Row Must be 1-{MaxRows}, Seat Must be 1-{MaxSeatsPerRow}.");
            }

            bool isTaken = _ticketRepository.GetAll()
                .Any(t => t.SessionId == sessionId && t.Row == row && t.Seat == seat);

            if (isTaken)
            {
                throw new BusinessException($"Row {row}, Seat {seat} is Already Sold.");
            }

            if (customerAge < 0 || customerAge < movie.AgeLimit)
            {
                throw new BusinessException($"This Movie is Rated {movie.AgeLimit}+.");
            }

            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new BusinessException("Customer Name Cannot be Empty.");
            }

            if (customerName.Contains('|'))
            {
                throw new BusinessException("Customer Name Cannot Contain '|' Character.");
            }

            var ticket = new Ticket
            {
                SessionId = sessionId,
                Row = row,
                Seat = seat,
                CustomerName = customerName.Trim(),
                Price = session.Price,
                SoldAt = DateTime.Now
            };

            var added = _ticketRepository.Add(ticket);
            return ToDto(added, session, movie);
        }

        public void ReturnTicket(int ticketId)
        {
            var ticket = _ticketRepository.GetById(ticketId);

            if (ticket == null)
            {
                throw new BusinessException($"Ticket #{ticketId} Not Found.");
            }

            var session = _sessionRepository.GetById(ticket.SessionId);

            if (session == null)
            {
                throw new BusinessException($"Session #{ticket.SessionId} Not Found.");
            }

            double minutesUntilStart = (session.StartTime - DateTime.Now).TotalMinutes;

            if (minutesUntilStart < ReturnDeadlineMinutes)
            {
                throw new BusinessException("Less Than 60 Minutes Until the Session, Ticket Cannot be Returned.");
            }

            _ticketRepository.Delete(ticketId);
        }

        private static TicketDto ToDto(Ticket ticket, Session? session, Movie? movie)
        {
            return new TicketDto
            {
                Id = ticket.Id,
                SessionId = ticket.SessionId,
                Row = ticket.Row,
                Seat = ticket.Seat,
                CustomerName = ticket.CustomerName,
                Price = ticket.Price,
                SoldAt = ticket.SoldAt,
                MovieTitle = movie?.Title ?? "Unknown",
                Hall = session?.Hall ?? 0,
                SessionStartTime = session?.StartTime ?? DateTime.MinValue
            };
        }
    }
}