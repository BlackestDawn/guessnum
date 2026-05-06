namespace GuessTheNumber;

class Program
{
    static void Main(string[] args)
    {
        var rand = new Random();
        int target = rand.Next(50);

        while (true)
        {
            int guess = AskForNumber();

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

    public static int AskForNumber()
    {
        while (true) {
            Console.Write("Please guess a number: ");
            string? guess = Console.ReadLine();

            if (int.TryParse(guess, out int value) && value >= 0)
            {
                return value;
            }
            else
            {
                Console.WriteLine("Not a valid number, try again");
            }
        }
    }
}
