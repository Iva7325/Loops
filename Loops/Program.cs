using Loops.Helpers;
using Loops.Services;

namespace Loops;

internal static class Program
{
    private static void Main()
    {
        while (true)
        {
            PrintMenu();
            int? choice = ConsoleHelper.ReadInteger("Select a task: ", 0, 3);

            switch (choice)
            {
                case null:
                case 0:
                    return;
                case 1:
                    MultiplicationTableService.Run();
                    break;
                case 2:
                    OddNumbersSumService.Run();
                    break;
                case 3:
                    GuessingGameService.Run();
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Multiplication table");
        Console.WriteLine("2. Sum of odd numbers");
        Console.WriteLine("3. Number guessing game");
        Console.WriteLine("0. Exit");
    }
}
