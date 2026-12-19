using System.Text;
using System.Globalization;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.Interfaces;

namespace CinemaApp.DAL.Repositories.InFile
{
    public class FileTicketRepository : ITicketRepository
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm";
        private readonly string _filePath;

        public FileTicketRepository()
        {
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CinemaApp");

            Directory.CreateDirectory(folderPath);
            _filePath = Path.Combine(folderPath, "tickets.txt");
        }

        public List<Ticket> GetAll()
        {
            var tickets = new List<Ticket>();

            if (!File.Exists(_filePath))
            {
                return tickets;
            }

            foreach (var line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');

                if (parts.Length < 7) continue;

                tickets.Add(new Ticket
                {
                    Id = int.Parse(parts[0]),
                    SessionId = int.Parse(parts[1]),
                    Row = int.Parse(parts[2]),
                    Seat = int.Parse(parts[3]),
                    CustomerName = parts[4],
                    Price = decimal.Parse(parts[5], CultureInfo.InvariantCulture),
                    SoldAt = DateTime.ParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture)
                });
            }

            return tickets;
        }

        public Ticket? GetById(int id)
        {
            if (id <= 0) return null;

            return GetAll().FirstOrDefault(t => t.Id == id);
        }

        public Ticket Add(Ticket ticket)
        {
            var tickets = GetAll();

            ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;

            tickets.Add(ticket);
            SaveAll(tickets);

            return ticket;
        }

        public void Delete(int id)
        {
            var tickets = GetAll();

            var existTicket = tickets.FirstOrDefault(t => t.Id == id);

            if (existTicket == null) return;

            tickets.Remove(existTicket);
            SaveAll(tickets);
        }

        private void SaveAll(List<Ticket> tickets)
        {
            var lines = tickets.Select(t =>
                $"{t.Id}|{t.SessionId}|{t.Row}|{t.Seat}|{t.CustomerName}|" +
                $"{t.Price.ToString("F2", CultureInfo.InvariantCulture)}|" +
                $"{t.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture)}");

            File.WriteAllLines(_filePath, lines, Encoding.UTF8);
        }
    }
}