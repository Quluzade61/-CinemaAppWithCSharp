using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.Interfaces
{
    public interface ISessionRepository
    {
        List<Session> GetAll();
        Session? GetById(int id);
        Session Add(Session session);
        void Update(Session session);
        void Delete(int id);
    }
}