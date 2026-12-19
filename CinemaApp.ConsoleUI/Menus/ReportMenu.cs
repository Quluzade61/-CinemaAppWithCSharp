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
                Console.WriteLine("\n----- REPORTS -----");
                Console.WriteLine("1. Revenue By Movie   2. Today's Sessions");
                Console.WriteLine("3. Session Occupancy   0. Back");

                int choice = ConsoleHelper.ReadInt("Selection: ");

                switch (choice)
                {
                    case 1:
                        ShowRevenueByMovie();
                        break;
                    case 2:
                        Console.WriteLine("\n----- TODAY'S SESSIONS -----");
                        SessionMenu.PrintSessionsTable(_sessionService.GetTodaySessions());
                        break;
                    case 3:
                        ShowSessionOccupancy();
                        break;
                    case 0:
                        return;
                    default:
                        ConsoleHelper.PrintError("Invalid Selection.");
                        break;
                }
            }
        }

        private void ShowRevenueByMovie()
        {
            Console.WriteLine("\n----- REVENUE BY MOVIE -----");
            var report = _reportService.GetRevenueByMovie();

            if (report.Count == 0)
            {
                Console.WriteLine("No Movies Found.");
                return;
            }

            Console.WriteLine($"\n {"Movie",-22}{"Tickets",8}{"Revenue",14}");
            Console.WriteLine(" " + new string('-', 44));

            foreach (var item in report)
            {
                Console.WriteLine($" {item.MovieTitle,-22}{item.TicketCount,8}{item.TotalRevenue,10:0.00} AZN");
            }

            Console.WriteLine(" " + new string('-', 44));

            int totalTickets = report.Sum(r => r.TicketCount);
            decimal totalRevenue = report.Sum(r => r.TotalRevenue);
            Console.WriteLine($" {"TOTAL",-22}{totalTickets,8}{totalRevenue,10:0.00} AZN");
        }

        private void ShowSessionOccupancy()
        {
            Console.WriteLine("\n----- SESSION OCCUPANCY -----");
            var report = _reportService.GetSessionOccupancy();

            if (report.Count == 0)
            {
                Console.WriteLine("No Sessions Found.");
                return;
            }

            Console.WriteLine($"\n {"Movie",-22}{"Date & Time",-18}{"Hall",-6}{"Seats",-8}{"Fill"}");
            Console.WriteLine(" " + new string('-', 60));

            foreach (var item in report)
            {
                string timeText = $"{item.StartTime:dd.MM HH:mm}";
                string seatsText = $"{item.SoldCount}/{item.TotalSeats}";

                Console.Write($" {item.MovieTitle,-22}{timeText,-18}{item.Hall,-6}{seatsText,-8}");

                if (item.OccupancyPercent >= 50)
                    Console.ForegroundColor = ConsoleColor.Green;
                else if (item.OccupancyPercent > 0)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine($"{item.OccupancyPercent:0}%");
                Console.ResetColor();
            }
        }
    }
}