using System.Text;
using System.Globalization;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InFile
{
    public class FileSessionRepository : ISessionRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm";
        private readonly string _filePath;

        public FileSessionRepository()
        {
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinemaApp");

            Directory.CreateDirectory(folderPath);
            _filePath = Path.Combine(folderPath, "sessions.txt");
        }

        public List<Session> GetAll()
        {
            var sessions = new List<Session>();

            if (!File.Exists(_filePath))
            {
                return sessions;
            }

            foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length < 5) continue;

                sessions.Add(new Session
                {
                    Id = int.Parse(parts[0]),
                    MovieId = int.Parse(parts[1]),
                    Hall = int.Parse(parts[2]),
                    StartTime = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture),
                    Price = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
                });
            }

            return sessions;
        }

        public Session? GetById(int id)
        {
            if (id <= 0) return null;

            return GetAll().FirstOrDefault(s => s.Id == id);
        }

        public Session Add(Session session)
        {
            var sessions = GetAll();

            session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;

            sessions.Add(session);
            SaveAll(sessions);

            return session;
        }

        public void Update(Session session)
        {
            var sessions = GetAll();
            var existing = sessions.FirstOrDefault(s => s.Id == session.Id);

            if (existing == null) return;

            existing.MovieId = session.MovieId;
            existing.Hall = session.Hall;
            existing.StartTime = session.StartTime;
            existing.Price = session.Price;

            SaveAll(sessions);
        }

        public void Delete(int id)
        {
            var sessions = GetAll();
            var existing = sessions.FirstOrDefault(s => s.Id == id);

            if (existing == null) return;

            sessions.Remove(existing);
            SaveAll(sessions);
        }

        private void SaveAll(List<Session> sessions)
        {
            var lines = sessions.Select(s =>
                $"{s.Id}|{s.MovieId}|{s.Hall}|" +
                $"{s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture)}|" +
                $"{s.Price.ToString("F2", CultureInfo.InvariantCulture)}");

            File.WriteAllLines(_filePath, lines, Encoding.UTF8);
        }
    }
}