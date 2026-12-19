using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InMemory
{
    public class InMemorySessionRepository : ISessionRepository
    {
        private static readonly List<Session> _sessions = new();

        public List<Session> GetAll()
        {
            return _sessions.ToList();
        }

        public Session? GetById(int id)
        {
            if (id == 0)
            {
                return null;
            }

            return _sessions.FirstOrDefault(s => s.Id == id);
        }

        public Session Add(Session session)
        {
            session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;

            _sessions.Add(session);

            return session;
        }

        public void Update(Session session)
        {
            var existSession = GetById(session.Id);

            if (existSession == null)
            {
                return;
            }

            existSession.MovieId = session.MovieId;
            existSession.Hall = session.Hall;
            existSession.Price = session.Price;
            existSession.StartTime = session.StartTime;
        }

        public void Delete(int id)
        {
            var existSession = GetById(id);

            if (existSession == null)
            {
                return;
            }

            _sessions.Remove(existSession);
        }
    }
}