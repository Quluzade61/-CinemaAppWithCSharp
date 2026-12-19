using CinemaApp.BLL.Enums;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Menus;
using CinemaApp.ConsoleUI.Helpers;

StorageType storageType = StorageType.InMemory;

var sessionService = new SessionService(storageType);
var movieService = new MovieService(storageType);
var ticketService = new TicketService(storageType);
var sessionMenu = new SessionMenu(sessionService, movieService);
var movieMenu = new MovieMenu(movieService);
var ticketMenu = new TicketMenu(sessionService, ticketService);

while (true)
{
    Console.WriteLine("\n=========== CINEMA TICKET OFFICE ===========\n");
    Console.WriteLine("\n1. Movies");
    Console.WriteLine("\n2. ShowTimes");
    Console.WriteLine("\n3. Ticket Office");
    Console.WriteLine("\n4. Reports");
    Console.WriteLine("\n0. Exit\n");

    int choice = ConsoleHelper.ReadInt("Selection: ");

    switch (choice)
    {
        case 1:
            movieMenu.Show();
            break;
        case 2:
            sessionMenu.Show();
            break;
        case 3:
            ticketMenu.Show();
            break;
        case 4:
            Console.WriteLine("This Section Will Be Added In The Next Steps.");
            break;
        case 0:
            Console.WriteLine("Exiting...");
            return;
        default:
            ConsoleHelper.PrintError("Invalid Selection.");
            break;
    }
}