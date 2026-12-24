namespace NumberGuesser.Tests;

public class GameTests
{
    private class Fixed(int number) : Random
    {
        public override int Next(int min, int max) => number;
    }

    private static string Play(Random random, params string[] lines)
    {
        var output = new StringWriter();
        new Game(new StringReader(string.Join("\n", lines)), output, random).Run();
        return output.ToString();
    }

    [Fact]
    public void Gives_hints_and_counts_tries()
    {
        string text = Play(new Fixed(7), "Duy", "3", "9", "7", "n");
        Assert.Contains("Hello Duy", text);
        Assert.Contains("Too low", text);
        Assert.Contains("Too high", text);
        Assert.Contains("CORRECT! It took you 3 tries", text);
    }

    [Fact]
    public void Bad_input_does_not_count_as_a_try()
    {
        string text = Play(new Fixed(7), "Duy", "abc", "", "0", "11", "99999999999", "7", "n");
        Assert.Contains("whole number", text);
        Assert.Contains("Between 1 and 10", text);
        Assert.Contains("It took you 1 try.", text);
    }

    [Fact]
    public void Every_number_from_1_to_10_can_come_up()
    {
        var random = new Random(1);
        var seen = new HashSet<int>();
        for (int i = 0; i < 500; i++)
        {
            // Guess upwards from 1, so the number of tries is the answer.
            string text = Play(random, ["Duy", .. Enumerable.Range(1, 10).Select(n => n.ToString())]);
            seen.Add(int.Parse(text.Split("It took you ")[1].Split(' ')[0]));
        }
        Assert.Equal(Enumerable.Range(1, 10), seen.Order());
    }

    [Fact]
    public void Asks_again_until_the_answer_is_y_or_n()
    {
        string text = Play(new Fixed(5), "Duy", "5", "maybe", "y", "5", "N", "5");
        Assert.Equal(3, text.Split("Play again?").Length - 1);
        Assert.Equal(2, text.Split("CORRECT").Length - 1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Duy")]
    [InlineData("Duy\n3")]
    public void Stops_when_input_ends(string lines) => Play(new Fixed(5), lines);
}
