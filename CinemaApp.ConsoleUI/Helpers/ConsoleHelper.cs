using Spectre.Console;
using System.Globalization;

namespace CinemaApp.ConsoleUI.Helpers
{
    public static class ConsoleHelper
    {
        public static void PrintHeader(string title)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[bold yellow]{Markup.Escape(title)}[/]").LeftJustified().RuleStyle("grey"));
        }

        public static void PrintSuccess(string message)
        {
            AnsiConsole.MarkupLine($"[bold green]✓ {Markup.Escape(message)}[/]");
        }

        public static void PrintError(string message)
        {
            AnsiConsole.MarkupLine($"[bold red]✗ Error: {Markup.Escape(message)}[/]");
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                PrintError("Enter a whole number.");
            }
        }

        public static string ReadString(string prompt)
        {
            AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
                string input = Console.ReadLine()?.Trim().Replace(',', '.') ?? string.Empty;

                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
                {
                    return result;
                }

                PrintError("Enter a valid price (e.g. 9.50).");
            }
        }

        public static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                AnsiConsole.Markup($"[cyan]{Markup.Escape(prompt)}[/]");
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }

                PrintError("Invalid date format. Use dd.MM.yyyy HH:mm (e.g. 20.12.2026 18:30).");
            }
        }
    }
}