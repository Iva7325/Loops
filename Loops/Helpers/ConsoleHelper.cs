namespace Loops.Helpers;

internal static class ConsoleHelper
{
    public static int? ReadInteger(string prompt, int? minimum = null, int? maximum = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (!int.TryParse(input, out int value))
            {
                WriteError("Please enter a valid whole number.");
                continue;
            }

            if (minimum.HasValue && value < minimum.Value)
            {
                WriteError($"Please enter a number of at least {minimum.Value}.");
                continue;
            }

            if (maximum.HasValue && value > maximum.Value)
            {
                WriteError($"Please enter a number no greater than {maximum.Value}.");
                continue;
            }

            return value;
        }
    }

    public static void WriteSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public static void WriteError(string message) => WriteColored(message, ConsoleColor.Red);

    private static void WriteColored(string message, ConsoleColor color)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = previousColor;
        }
    }
}
