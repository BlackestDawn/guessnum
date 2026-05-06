using GuessTheNumber.Helpers;

namespace GuessTheNumber.Gamelogic;

public static class GameRun
{
    public static void Run() {
        var rand = new Random();
        int target = rand.Next(50);

        while (true)
        {
            int guess = InputHelpers.AskForNumber();

            if (guess == target)
            {
                Console.WriteLine("Congratulations, you guessed it");
                return;
            }
            else if (guess < target)
            {
                Console.WriteLine("You guessed lower");
            }
            else
            {
                Console.WriteLine("You guessed higher");
            }
        }
    }
}
