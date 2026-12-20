using Spectre.Console;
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
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]----- SHOWTIMES -----[/]")
                        .HighlightStyle(new Style(Color.Black, Color.Cyan1))
                        .AddChoices(
                            "1. List (By Time)",
                            "2. Today's Sessions",
                            "3. Add",
                            "4. Update",
                            "5. Delete",
                            "0. Back"));

                switch (choice)
                {
                    case "1. List (By Time)":
                        ListSessions();
                        break;
                    case "2. Today's Sessions":
                        ConsoleHelper.PrintHeader("TODAY'S SESSIONS");
                        PrintSessionsTable(_sessionService.GetTodaySessions());
                        break;
                    case "3. Add":
                        AddSession();
                        break;
                    case "4. Update":
                        UpdateSession();
                        break;
                    case "5. Delete":
                        DeleteSession();
                        break;
                    case "0. Back":
                        return;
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
            ConsoleHelper.PrintHeader("NEW SESSION");
            var movies = _movieService.GetAll();

            if (movies.Count == 0)
            {
                ConsoleHelper.PrintError("No Movies Available. Add A Movie First.");
                return;
            }

            MovieMenu.PrintMoviesTable(movies);

            var sessionDto = new SessionDto
            {
                MovieId = ConsoleHelper.ReadInt("Movie Id: "),
                Hall = ConsoleHelper.ReadInt("Hall (1-3): "),
                Price = ConsoleHelper.ReadDecimal("Price: "),
                StartTime = ConsoleHelper.ReadDateTime("Start Time (dd.MM.yyyy HH:mm): ")
            };

            try
            {
                var added = _sessionService.Add(sessionDto);
                ConsoleHelper.PrintSuccess(
                    $"Session Added: #{added.Id} | {added.MovieTitle} | Hall {added.Hall} | {added.StartTime:dd.MM.yyyy HH:mm}-{added.EndTime:HH:mm}");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void UpdateSession()
        {
            ConsoleHelper.PrintHeader("UPDATE SESSION");
            ListSessions();

            int id = ConsoleHelper.ReadInt("Session ID to Update: ");
            var existSession = _sessionService.GetById(id);

            if (existSession == null)
            {
                ConsoleHelper.PrintError($"Session #{id} Not Found.");
                return;
            }

            AnsiConsole.MarkupLine(
                $"[grey]Current:[/] {Markup.Escape(existSession.MovieTitle)} | Hall {existSession.Hall} | {existSession.StartTime:dd.MM.yyyy HH:mm} | {existSession.Price:0.00} AZN");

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
            ConsoleHelper.PrintHeader("DELETE SESSION");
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
                AnsiConsole.MarkupLine("[grey]No sessions found.[/]");
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            table.AddColumn("[bold]Id[/]");
            table.AddColumn("[bold]Movie[/]");
            table.AddColumn(new TableColumn("[bold]Hall[/]").Centered());
            table.AddColumn("[bold]Time[/]");
            table.AddColumn(new TableColumn("[bold]Price[/]").RightAligned());
            table.AddColumn(new TableColumn("[bold]Seats[/]").Centered());

            foreach (var session in sessions)
            {
                string timeRange = $"{session.StartTime:dd.MM HH:mm}-{session.EndTime:HH:mm}";
                string seatsColor = session.SoldCount >= 30 ? "red" : session.SoldCount > 0 ? "yellow" : "green";

                table.AddRow(
                    $"[grey]#{session.Id}[/]",
                    Markup.Escape(session.MovieTitle),
                    $"Hall {session.Hall}",
                    timeRange,
                    $"[green]{session.Price:0.00} AZN[/]",
                    $"[{seatsColor}]{session.SoldCount}/40[/]");
            }

            AnsiConsole.Write(table);
        }
    }
}