namespace GuessTheNumber.Helpers;

public static class InputHelpers
{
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
