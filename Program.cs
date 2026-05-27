
namespace Program
{
    class Program
    {
        const string WelcomeMessage = "Welcome to the Number Guessing Game!\n" +
            "I'm thinking of a number between 1 and 100." +
            "\nYou'll have a certain number chances to guess the correct number.\n";

        const string DifficultyMessage = "Please select the difficulty level:\n" +
            "1. Easy (10 chances)\n" +
            "2. Medium (5 chances)\n" +
            "3. Hard (3 chances)\n";

        enum DifficultyLevel
        {
            Easy,
            Medium,
            Hard
        }

        static DifficultyLevel currentDifficulty;
        static int currentNumber = 0;
        static int currentChances = 0;
        static int currentAttemps = 0;
        const int MINIMUM_VALUE = 1;
        const int MAXIMUM_VALUE = 100;

        static void Main(string[] args)
        {
            Console.WriteLine(WelcomeMessage);
            Console.WriteLine(DifficultyMessage);

            SetLevel();
            GenerateNumber();
            GuessLoop();
        }

        static void SetLevel()
        {
            Console.WriteLine("Enter your choice: ");
            int input = Convert.ToInt32(Console.ReadLine());

            switch (input)
            {
                case 1:
                    currentDifficulty = DifficultyLevel.Easy;
                    currentChances = 10;
                    break;
                case 2:
                    currentDifficulty = DifficultyLevel.Medium;
                    currentChances = 5;
                    break;
                case 3:
                    currentDifficulty = DifficultyLevel.Hard;
                    currentChances = 3;
                    break;
                default:
                    Console.WriteLine("\nIncorrent level. Try again.\n");
                    SetLevel();
                    break;
            }

            Console.WriteLine((string.Format("Great! You have selected the {0} difficulty level.\n", currentDifficulty)));
            Console.WriteLine("Let's start the game!\n\n");
        }

        static void GenerateNumber()
        {
            Random rnd = new Random();
            currentNumber = rnd.Next(MINIMUM_VALUE, MAXIMUM_VALUE + 1);
        }

        static void GuessLoop()
        {
            bool guessCorrect = false;

            for (int i = 0; i < currentChances; i++)
            {
                guessCorrect = Guess();

                if (guessCorrect)
                {
                    break;
                }
                else
                {
                    currentAttemps++;
                }
            }
        }

        static bool Guess()
        {
            Console.WriteLine("Enter your guess: ");
            int input = Convert.ToInt32(Console.ReadLine());

            if (input >= MINIMUM_VALUE && input <= MAXIMUM_VALUE)
            {
                if (input == currentNumber)
                {
                    Console.WriteLine(string.Format("Congratulations! You guessed the correct number in {0} attempts.", currentAttemps));
                    return true;
                }
                else if (input < currentNumber)
                {
                    Console.WriteLine(string.Format("Incorrect! The number is greater than {0}.", input));

                    return false;
                }
                else
                {
                    Console.WriteLine(string.Format("Incorrect! The number is less than {0}.", input));
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Guess Outside of Bounds. Try Again \n");
                Guess();
                return false;
            }
        }
    }
}
