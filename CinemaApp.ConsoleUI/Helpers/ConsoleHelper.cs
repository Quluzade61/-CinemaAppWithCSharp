using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CinemaApp.ConsoleUI.Helpers
{
    public static class ConsoleHelper
    {
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                PrintError("Enter a whole number.");
            }
        }

        public static string ReadString(string prompt)
        {
            Console.Write(prompt);

            return Console.ReadLine().Trim() ?? string.Empty;
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ResetColor();
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}