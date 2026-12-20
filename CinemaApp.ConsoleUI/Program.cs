using System.Text;
using Spectre.Console;
using CinemaApp.BLL.Enums;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.Menus;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

StorageType storageType = StorageType.File;

var movieService = new MovieService(storageType);
var movieMenu = new MovieMenu(movieService);
var sessionService = new SessionService(storageType);
var sessionMenu = new SessionMenu(sessionService, movieService);
var ticketService = new TicketService(storageType);
var ticketMenu = new TicketMenu(sessionService, ticketService);
var reportService = new ReportService(storageType);
var reportMenu = new ReportMenu(sessionService, reportService);

AnsiConsole.Write(new FigletText("CinemaApp").LeftJustified().Color(Color.Gold1));
AnsiConsole.MarkupLine($"[grey]Storage Mode:[/] [bold cyan]{storageType}[/]\n");

while (true)
{
    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold yellow]=========== MAIN MENU ===========[/]")
            .HighlightStyle(new Style(Color.Black, Color.Gold1))
            .AddChoices(
                "1. Movies",
                "2. Showtimes",
                "3. Ticket Office",
                "4. Reports",
                "0. Exit"));

    switch (choice)
    {
        case "1. Movies":
            movieMenu.Show();
            break;
        case "2. Showtimes":
            sessionMenu.Show();
            break;
        case "3. Ticket Office":
            ticketMenu.Show();
            break;
        case "4. Reports":
            reportMenu.Show();
            break;
        case "0. Exit":
            AnsiConsole.MarkupLine("[grey]Exiting...[/]");
            return;
    }
}