using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        List<Ticket> GetAll();
        Ticket? GetById(int id);
        Ticket Add(Ticket ticket);
        void Delete(int id);
    }
}