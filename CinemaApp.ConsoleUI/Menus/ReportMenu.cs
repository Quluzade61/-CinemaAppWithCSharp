using Spectre.Console;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Helpers;

namespace CinemaApp.ConsoleUI.Menus
{
    public class ReportMenu
    {
        private readonly SessionService _sessionService;
        private readonly ReportService _reportService;

        public ReportMenu(SessionService sessionService, ReportService reportService)
        {
            _sessionService = sessionService;
            _reportService = reportService;
        }

        public void Show()
        {
            while (true)
            {
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]----- REPORTS -----[/]")
                        .HighlightStyle(new Style(Color.Black, Color.Cyan1))
                        .AddChoices(
                            "1. Revenue By Movie",
                            "2. Today's Sessions",
                            "3. Session Occupancy",
                            "0. Back"));

                switch (choice)
                {
                    case "1. Revenue By Movie":
                        ShowRevenueByMovie();
                        break;
                    case "2. Today's Sessions":
                        ConsoleHelper.PrintHeader("TODAY'S SESSIONS");
                        SessionMenu.PrintSessionsTable(_sessionService.GetTodaySessions());
                        break;
                    case "3. Session Occupancy":
                        ShowSessionOccupancy();
                        break;
                    case "0. Back":
                        return;
                }
            }
        }

        private void ShowRevenueByMovie()
        {
            ConsoleHelper.PrintHeader("REVENUE BY MOVIE");
            var report = _reportService.GetRevenueByMovie();

            if (report.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No movies found.[/]");
                return;
            }

            int totalTickets = report.Sum(r => r.TicketCount);
            decimal totalRevenue = report.Sum(r => r.TotalRevenue);

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            table.AddColumn(new TableColumn("[bold]Movie[/]").Footer("[bold yellow]TOTAL[/]"));
            table.AddColumn(new TableColumn("[bold]Tickets[/]").RightAligned().Footer($"[bold yellow]{totalTickets}[/]"));
            table.AddColumn(new TableColumn("[bold]Revenue[/]").RightAligned().Footer($"[bold green]{totalRevenue:0.00} AZN[/]"));

            foreach (var item in report)
            {
                table.AddRow(
                    Markup.Escape(item.MovieTitle),
                    item.TicketCount.ToString(),
                    $"{item.TotalRevenue:0.00} AZN");
            }

            AnsiConsole.Write(table);
        }

        private void ShowSessionOccupancy()
        {
            ConsoleHelper.PrintHeader("SESSION OCCUPANCY");
            var report = _reportService.GetSessionOccupancy();

            if (report.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No sessions found.[/]");
                return;
            }

            var table = new Table()
                .Border(TableBorder.Rounded)
                .BorderColor(Color.Grey);

            table.AddColumn("[bold]Movie[/]");
            table.AddColumn("[bold]Date & Time[/]");
            table.AddColumn(new TableColumn("[bold]Hall[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Seats[/]").Centered());
            table.AddColumn(new TableColumn("[bold]Fill[/]").RightAligned());

            foreach (var item in report)
            {
                string color = item.OccupancyPercent >= 50
                    ? "green"
                    : item.OccupancyPercent > 0 ? "yellow" : "red";

                table.AddRow(
                    Markup.Escape(item.MovieTitle),
                    $"{item.StartTime:dd.MM HH:mm}",
                    $"Hall {item.Hall}",
                    $"{item.SoldCount}/{item.TotalSeats}",
                    $"[{color}]{item.OccupancyPercent:0}%[/]");
            }

            AnsiConsole.Write(table);
        }
    }
}