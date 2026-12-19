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
                Console.WriteLine("\n----- TICKET OFFICE -----");
                Console.WriteLine("1. Seat Map        2. Session Tickets");
                Console.WriteLine("3. Sell Ticket   4. Return Ticket   0. Back");

                int choice = ConsoleHelper.ReadInt("Selection: ");

                switch (choice)
                {
                    case 1:
                        ShowSeatMap();
                        break;
                    case 2:
                        ListSessionTickets();
                        break;
                    case 3:
                        SellTicket();
                        break;
                    case 4:
                        ReturnTicket();
                        break;
                    case 0:
                        return;
                    default:
                        ConsoleHelper.PrintError("Invalid Selection.");
                        break;
                }
            }
        }

        private void ShowSeatMap()
        {
            Console.WriteLine("\n----- SEAT MAP -----");
            SessionMenu.PrintSessionsTable(_sessionService.GetAll());

            int sessionId = ConsoleHelper.ReadInt("\nSession Id: ");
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
            Console.WriteLine("\n----- SESSION TICKETS -----");
            SessionMenu.PrintSessionsTable(_sessionService.GetAll());

            int sessionId = ConsoleHelper.ReadInt("\nSession Id: ");

            try
            {
                var tickets = _ticketService.GetBySessionId(sessionId);
                if (tickets.Count == 0)
                {
                    Console.WriteLine("No Tickets Sold For This Session.");
                    return;
                }

                Console.WriteLine($"\n {"Id",-5}{"Row",-5}{"Seat",-6}{"Customer",-20}{"Price"}");
                Console.WriteLine(" " + new string('-', 46));

                foreach (var t in tickets)
                {
                    Console.WriteLine($" {t.Id,-5}{t.Row,-5}{t.Seat,-6}{t.CustomerName,-20}{t.Price:0.00} AZN");
                }
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void SellTicket()
        {
            Console.WriteLine("\n----- SELL TICKET -----");
            var sessions = _sessionService.GetAll();

            if (sessions.Count == 0)
            {
                ConsoleHelper.PrintError("No Sessions Available.");
                return;
            }

            SessionMenu.PrintSessionsTable(sessions);

            int sessionId = ConsoleHelper.ReadInt("\nSession Id: ");
            var session = _sessionService.GetById(sessionId);

            if (session == null)
            {
                ConsoleHelper.PrintError($"Session #{sessionId} Not Found.");
                return;
            }

            var soldTickets = _ticketService.GetBySessionId(sessionId);
            PrintSeatMap(session, soldTickets);

            int row = ConsoleHelper.ReadInt("\nRow (1-5): ");
            int seat = ConsoleHelper.ReadInt("Seat (1-8): ");
            string customerName = ConsoleHelper.ReadString("Customer Name: ");
            int customerAge = ConsoleHelper.ReadInt("Customer Age: ");

            try
            {
                var ticket = _ticketService.SellTicket(sessionId, row, seat, customerName, customerAge);
                ConsoleHelper.PrintSuccess(
                    $"Ticket sold: #{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm}\n" +
                    $"Hall {ticket.Hall} | Row {ticket.Row}, Seat {ticket.Seat} | {ticket.Price:0.00} AZN");
            }
            catch (BusinessException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }

        private void ReturnTicket()
        {
            Console.WriteLine("\n----- RETURN TICKET -----");
            int ticketId = ConsoleHelper.ReadInt("Ticket Id: ");

            var ticket = _ticketService.GetById(ticketId);
            if (ticket == null)
            {
                ConsoleHelper.PrintError($"Ticket #{ticketId} Not Found.");
                return;
            }

            Console.WriteLine($"#{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Row {ticket.Row}, Seat {ticket.Seat} | {ticket.CustomerName}");
            string confirm = ConsoleHelper.ReadString("Return This Ticket? (y/n): ");

            if (!confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Operation Cancelled.");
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
            Console.WriteLine($"\n{session.MovieTitle} | Hall {session.Hall} | {session.StartTime:dd.MM.yyyy HH:mm} | {session.Price:0.00} AZN | {session.MovieAgeLimit}+");
            Console.WriteLine("\n            ====== SCREEN ======");
            Console.WriteLine("       1  2  3  4  5  6  7  8");

            var soldSet = soldTickets.Select(t => (t.Row, t.Seat)).ToHashSet();

            for (int r = 1; r <= 5; r++)
            {
                Console.Write($"  {r}   ");
                for (int s = 1; s <= 8; s++)
                {
                    if (soldSet.Contains((r, s)))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[X]");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write("[ ]");
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine($"  [ ] Free   [X] Sold   Available: {40 - soldTickets.Count}");
        }
    }
}