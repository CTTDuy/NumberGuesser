namespace NumberGuesser;

/// <summary>The game. Input, output and randomness come from outside so tests can play it.</summary>
public class Game(TextReader input, TextWriter output, Random random)
{
    public const int Lowest = 1;
    public const int Highest = 10;

    public void Run()
    {
        Print(ConsoleColor.Green, "Number Guesser 2.0 by Cao Tran Tuan Duy");
        output.WriteLine("What is your name?");
        string? name = input.ReadLine();
        if (name is null) return;
        output.WriteLine($"Hello {(name.Trim() == "" ? "there" : name.Trim())}, let's play a game...");

        while (PlayRound() && AskToPlayAgain()) { }
    }

    /// <summary>One number to guess. Returns false when the input has ended.</summary>
    private bool PlayRound()
    {
        // The upper bound of Next is not included, so add one or the highest number never comes up.
        int answer = random.Next(Lowest, Highest + 1);
        int tries = 0;
        output.WriteLine($"Guess a number between {Lowest} and {Highest}");

        while (true)
        {
            string? line = input.ReadLine();
            if (line is null) return false;

            if (!int.TryParse(line, out int guess))
            {
                Print(ConsoleColor.Red, "Please enter a whole number");
                continue;
            }
            if (guess < Lowest || guess > Highest)
            {
                Print(ConsoleColor.Red, $"Between {Lowest} and {Highest}, please");
                continue;
            }

            tries++;
            if (guess == answer)
            {
                Print(ConsoleColor.Yellow, $"You are CORRECT! It took you {tries} {(tries == 1 ? "try" : "tries")}.");
                return true;
            }
            Print(ConsoleColor.Red, guess < answer ? "Too low, try again" : "Too high, try again");
        }
    }

    private bool AskToPlayAgain()
    {
        while (true)
        {
            output.WriteLine("Play again? [Y or N]");
            switch (input.ReadLine()?.Trim().ToUpperInvariant())
            {
                case "Y": return true;
                case "N" or null: return false;
            }
        }
    }

    private void Print(ConsoleColor color, string message)
    {
        Console.ForegroundColor = color;
        output.WriteLine(message);
        Console.ResetColor();
    }
}
