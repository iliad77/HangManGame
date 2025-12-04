namespace hangman_game
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            Program program = new Program();

            program.Start();
        }

        public void Start()
        {
            Console.Write("Enter a secret word for the game: ");
            string secretWord = Console.ReadLine();

            ConsoleHangmanGame newGame = new ConsoleHangmanGame(secretWord);

            Console.WriteLine($"secret word: {newGame.SecretWord}\nguessed word: {newGame.GuessedWord}");

            newGame.PlayGame();
        }
        
    }
}
