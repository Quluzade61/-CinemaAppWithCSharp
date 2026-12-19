using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InMemory
{
    public class InMemoryTicketRepository : ITicketRepository
    {
        private static readonly List<Ticket> _tickets = new();

        public List<Ticket> GetAll()
        {
            _tickets.ToList();

            return _tickets;
        }

        public Ticket? GetById(int id)
        {
            if (id == 0)
            {
                return null;
            }

            return _tickets.FirstOrDefault(t => t.Id == id);
        }

        public Ticket Add(Ticket ticket)
        {
            ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(t => t.Id) + 1;

            _tickets.Add(ticket);

            return ticket;
        }

        public void Delete(int id)
        {
            var existTicket = GetById(id);

            if (existTicket == null)
            {
                return;
            }

            _tickets.Remove(existTicket);
        }
    }
}