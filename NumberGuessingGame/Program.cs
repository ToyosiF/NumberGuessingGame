namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)

        {
            int maximum = 0;

            Console.WriteLine("What Difficulty would you like? (E), (M), (H)");
            string difficulty = Console.ReadLine();

            if (difficulty == "E")
            {
                maximum = 10;
            }
            else if (difficulty == "M")
            {
                maximum = 50;
            }
            else
            {
                maximum = 1000;
            }
            Console.WriteLine("Please enter your guess:");
            NumberGuessing numberGuessing = new NumberGuessing(1, maximum);
            string guess = Console.ReadLine();
            numberGuessing.MakeGuess(int.Parse(guess));
        }
    }
}
