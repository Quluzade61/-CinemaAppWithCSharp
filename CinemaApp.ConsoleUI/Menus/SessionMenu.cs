using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;
using CinemaApp.BLL.Exceptions;
using CinemaApp.ConsoleUI.Helpers;

namespace CinemaApp.ConsoleUI.Menus
{
    public class SessionMenu
    {
        private readonly MovieService _movieService;
        private readonly SessionService _sessionService;

        public SessionMenu(SessionService sessionService, MovieService movieService)
        {
            _movieService = movieService;
            _sessionService = sessionService;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("\n----- SHOW TIMES -----");
                Console.WriteLine("1. List (By Times)       2. Add       3. Update");
                Console.WriteLine("4. Delete                5. Today's Sessions       0. Back");

                int choice = ConsoleHelper.ReadInt("Selection: ");

                switch (choice)
                {
                    case 1:
                        ListSessions();
                        break;
                    case 2:
                        AddSession();
                        break;
                    case 3:
                        UpdateSession();
                        break;
                    case 4:
                        DeleteSession();
                        break;
                    case 5:
                        Console.WriteLine("\n----- TODAY'S SESSIONS -----");
                        PrintSessionsTable(_sessionService.GetTodaySessions());
                        break;
                    case 0:
                        return;
                    default:
                        ConsoleHelper.PrintError("Invalid Selection.");
                        break;
                }
            }
        }

        private void ListSessions()
        {
            var sessions = _sessionService.GetAll();
            PrintSessionsTable(sessions);
        }

        private void AddSession()
        {
            Console.WriteLine("\n----- NEW SESSION -----");
            var movies = _movieService.GetAll();

            if (movies.Count == 0)
            {
                ConsoleHelper.PrintError("No Movies Available. Add A Movie First.");
                return;
            }

            Console.WriteLine("Available Movies: ");
            foreach ( var movie in movies)
            {
                Console.WriteLine($"  #{movie.Id} - {movie.Title} ({movie.DurationMinutes} minutes, {movie.AgeLimit}+)");
            }

            var sessionDto = new SessionDto()
            {
                MovieId = ConsoleHelper.ReadInt("\nMovie Id: "),
                Hall = ConsoleHelper.ReadInt("Hall (1-3): "),
                Price = ConsoleHelper.ReadDecimal("Price: "),
                StartTime = ConsoleHelper.ReadDateTime("Start Time (dd.MM.yyyy HH:mm): ")
            };

            try
            {
                var added = _sessionService.Add(sessionDto);
                ConsoleHelper.PrintSuccess($"Session Added: #{added.Id} | {added.MovieTitle} | Hall {added.Hall} | {added.StartTime:dd.MM.yyyy HH:mm}-{added.EndTime:HH:mm}");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void UpdateSession()
        {
            Console.WriteLine("\n----- UPDATE SESSION -----");
            ListSessions();

            int id = ConsoleHelper.ReadInt("Session ID to Update: ");
            var existSession = _sessionService.GetById(id);

            if (existSession == null)
            {
                ConsoleHelper.PrintError($"Session #{id} Not Found.");
                return;
            }

            Console.WriteLine($"Current: {existSession.MovieTitle} | Hall {existSession.Hall} | {existSession.StartTime:dd.MM.yyyy HH:mm} | {existSession.Price:0.00} AZN");

            var sessionDto = new SessionDto
            {
                Id = id,
                MovieId = ConsoleHelper.ReadInt("New Movie Id: "),
                Hall = ConsoleHelper.ReadInt("New Hall (1-3): "),
                Price = ConsoleHelper.ReadDecimal("New Price: "),
                StartTime = ConsoleHelper.ReadDateTime("New Start Time (dd.MM.yyyy HH:mm): ")
            };

            try
            {
                _sessionService.Update(sessionDto);
                ConsoleHelper.PrintSuccess("Session Updated.");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void DeleteSession()
        {
            Console.WriteLine("\n----- DELETE SESSION -----");
            ListSessions();

            int id = ConsoleHelper.ReadInt("Session Id to Delete: ");

            try
            {
                _sessionService.Delete(id);
                ConsoleHelper.PrintSuccess("Session Deleted.");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        public static void PrintSessionsTable(List<SessionDto> sessions)
        {
            if (sessions.Count == 0)
            {
                Console.WriteLine("No Sessions Found.");
                return;
            }

            Console.WriteLine($"\n {"Id",-4}{"Movie",-22}{"Hall",-6}{"Time",-20}{"Price",-10}{"Seats"}");
            Console.WriteLine(" " + new string('-', 69));

            foreach (var session in sessions)
            {
                string timeRange = $"{session.StartTime:dd.MM HH:mm}-{session.EndTime:HH:mm}";
                string priceText = $"{session.Price:0.00} AZN";
                string seatsText = $"{session.SoldCount}/40";

                Console.WriteLine($" {session.Id,-4}{session.MovieTitle,-22}{session.Hall,-6}{timeRange,-20}{priceText,-10}{seatsText}");
            }
        }
    }
}