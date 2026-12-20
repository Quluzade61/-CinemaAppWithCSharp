using System.Text;
using Spectre.Console;
using CinemaApp.BLL.DTOs;
using CinemaApp.BLL.Services;
using CinemaApp.BLL.Exceptions;
using CinemaApp.ConsoleUI.Helpers;

namespace CinemaApp.ConsoleUI.Menus
{
    public class TicketMenu
    {
        private readonly SessionService _sessionService;
        private readonly TicketService _ticketService;

        public TicketMenu(SessionService sessionService, TicketService ticketService)
        {
            _sessionService = sessionService;
            _ticketService = ticketService;
        }

        public void Show()
        {
            while (true)
            {
                AnsiConsole.WriteLine();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[bold yellow]----- TICKET OFFICE -----[/]")
                        .HighlightStyle(new Style(Color.Black, Color.Cyan1))
                        .AddChoices(
                            "1. Seat Map",
                            "2. Session Tickets",
                            "3. Sell Ticket",
                            "4. Return Ticket",
                            "0. Back"));

                switch (choice)
                {
                    case "1. Seat Map":
                        ShowSeatMap();
                        break;
                    case "2. Session Tickets":
                        ListSessionTickets();
                        break;
                    case "3. Sell Ticket":
                        SellTicket();
                        break;
                    case "4. Return Ticket":
                        ReturnTicket();
                        break;
                    case "0. Back":
                        return;
                }
            }
        }

        private void ShowSeatMap()
        {
            ConsoleHelper.PrintHeader("SEAT MAP");
            SessionMenu.PrintSessionsTable(_sessionService.GetAll());

            int sessionId = ConsoleHelper.ReadInt("Session Id: ");
            var session = _sessionService.GetById(sessionId);

            if (session == null)
            {
                ConsoleHelper.PrintError($"Session #{sessionId} Not Found.");
                return;
            }

            var tickets = _ticketService.GetBySessionId(sessionId);
            PrintSeatMap(session, tickets);
        }

        private void ListSessionTickets()
        {
            ConsoleHelper.PrintHeader("SESSION TICKETS");
            SessionMenu.PrintSessionsTable(_sessionService.GetAll());

            int sessionId = ConsoleHelper.ReadInt("Session Id: ");

            try
            {
                var tickets = _ticketService.GetBySessionId(sessionId);
                if (tickets.Count == 0)
                {
                    AnsiConsole.MarkupLine("[grey]No tickets sold for this session.[/]");
                    return;
                }

                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .BorderColor(Color.Grey);

                table.AddColumn("[bold]Id[/]");
                table.AddColumn(new TableColumn("[bold]Row[/]").Centered());
                table.AddColumn(new TableColumn("[bold]Seat[/]").Centered());
                table.AddColumn("[bold]Customer[/]");
                table.AddColumn(new TableColumn("[bold]Price[/]").RightAligned());

                foreach (var t in tickets)
                {
                    table.AddRow(
                        $"[grey]#{t.Id}[/]",
                        t.Row.ToString(),
                        t.Seat.ToString(),
                        Markup.Escape(t.CustomerName),
                        $"[green]{t.Price:0.00} AZN[/]");
                }

                AnsiConsole.Write(table);
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void SellTicket()
        {
            ConsoleHelper.PrintHeader("SELL TICKET");
            var sessions = _sessionService.GetAll();

            if (sessions.Count == 0)
            {
                ConsoleHelper.PrintError("No Sessions Available.");
                return;
            }

            SessionMenu.PrintSessionsTable(sessions);

            int sessionId = ConsoleHelper.ReadInt("Session Id: ");
            var session = _sessionService.GetById(sessionId);

            if (session == null)
            {
                ConsoleHelper.PrintError($"Session #{sessionId} Not Found.");
                return;
            }

            var soldTickets = _ticketService.GetBySessionId(sessionId);
            PrintSeatMap(session, soldTickets);

            int row = ConsoleHelper.ReadInt("Row (1-5): ");
            int seat = ConsoleHelper.ReadInt("Seat (1-8): ");
            string customerName = ConsoleHelper.ReadString("Customer Name: ");
            int customerAge = ConsoleHelper.ReadInt("Customer Age: ");

            try
            {
                var ticket = _ticketService.SellTicket(sessionId, row, seat, customerName, customerAge);
                ConsoleHelper.PrintSuccess(
                    $"Ticket sold: #{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm}\n" +
                    $"  Hall {ticket.Hall} | Row {ticket.Row}, Seat {ticket.Seat} | {ticket.Price:0.00} AZN");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void ReturnTicket()
        {
            ConsoleHelper.PrintHeader("RETURN TICKET");
            int ticketId = ConsoleHelper.ReadInt("Ticket Id: ");

            var ticket = _ticketService.GetById(ticketId);
            if (ticket == null)
            {
                ConsoleHelper.PrintError($"Ticket #{ticketId} Not Found.");
                return;
            }

            AnsiConsole.MarkupLine(
                $"[yellow]#{ticket.Id}[/] | {Markup.Escape(ticket.MovieTitle)} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Row {ticket.Row}, Seat {ticket.Seat} | {Markup.Escape(ticket.CustomerName)}");

            if (!AnsiConsole.Confirm("Return this ticket?", defaultValue: false))
            {
                AnsiConsole.MarkupLine("[grey]Operation cancelled.[/]");
                return;
            }

            try
            {
                _ticketService.ReturnTicket(ticketId);
                ConsoleHelper.PrintSuccess($"Ticket Returned. Row {ticket.Row}, Seat {ticket.Seat} is Available Again.");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private static void PrintSeatMap(SessionDto session, List<TicketDto> soldTickets)
        {
            var sb = new StringBuilder();
            sb.AppendLine("          [bold cyan]====== SCREEN ======[/]");
            sb.AppendLine("     [grey]1  2  3  4  5  6  7  8[/]");

            var soldSet = soldTickets.Select(t => (t.Row, t.Seat)).ToHashSet();

            for (int r = 1; r <= 5; r++)
            {
                sb.Append($" [grey]{r}[/]  ");
                for (int s = 1; s <= 8; s++)
                {
                    if (soldSet.Contains((r, s)))
                        sb.Append("[bold red][[X]][/]");
                    else
                        sb.Append("[green][[ ]][/]");
                }
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.Append($"[green][[ ]][/] Free   [bold red][[X]][/] Sold   [bold]Available: {40 - soldTickets.Count}/40[/]");

            var panel = new Panel(sb.ToString())
                .Header($"[bold yellow] {Markup.Escape(session.MovieTitle)} | Hall {session.Hall} | {session.StartTime:dd.MM.yyyy HH:mm} | {session.Price:0.00} AZN | {session.MovieAgeLimit}+ [/]")
                .Border(BoxBorder.Rounded)
                .BorderColor(Color.Grey)
                .Padding(2, 1);

            AnsiConsole.Write(panel);
        }
    }
}