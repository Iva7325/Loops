using Loops.Helpers;

namespace Loops.Services;

internal static class MultiplicationTableService
{
    public static void Run()
    {
        int? number = ConsoleHelper.ReadInteger("Enter a number: ");
        if (number is null)
        {
            return;
        }

        for (int multiplier = 1; multiplier <= 10; multiplier++)
        {
            long product = (long)number.Value * multiplier;
            ConsoleHelper.WriteSuccess($"{number.Value} * {multiplier} = {product}");
        }
    }
}
