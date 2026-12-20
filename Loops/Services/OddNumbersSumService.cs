using Loops.Helpers;

namespace Loops.Services;

internal static class OddNumbersSumService
{
    public static void Run()
    {
        int? limit = ConsoleHelper.ReadInteger("Enter a non-negative upper limit: ", minimum: 0);
        if (limit is null)
        {
            return;
        }

        long oddSum = 0;
        for (long odd = 1; odd <= limit.Value; odd += 2)
        {
            oddSum += odd;
        }

        long evenSum = 0;
        for (long even = 0; even <= limit.Value; even += 2)
        {
            evenSum += even;
        }

        ConsoleHelper.WriteSuccess($"Sum of odd numbers up to {limit.Value} = {oddSum}");
        ConsoleHelper.WriteSuccess($"Sum of even numbers up to {limit.Value} = {evenSum}");
    }
}
