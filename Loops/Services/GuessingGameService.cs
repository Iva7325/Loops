using Loops.Helpers;

namespace Loops.Services;

internal static class GuessingGameService
{
    private const int Minimum = 1;
    private const int Maximum = 100;

    public static void Run()
    {
        int secretNumber = Random.Shared.Next(Minimum, Maximum + 1);
        int attempts = 0;

        Console.WriteLine($"Guess the number between {Minimum} and {Maximum}.");
        while (true)
        {
            int? guess = ConsoleHelper.ReadInteger("Your guess: ", Minimum, Maximum);
            if (guess is null)
            {
                return;
            }

            attempts++;
            if (guess.Value == secretNumber)
            {
                ConsoleHelper.WriteSuccess($"Correct! You guessed it in {attempts} attempt(s).");
                return;
            }

            ConsoleHelper.WriteError(guess.Value < secretNumber ? "Too low." : "Too high.");
        }
    }
}
