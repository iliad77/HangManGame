using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hangman_game
{
    public class ConsoleHangmanGame : HangmanGame
    {
        public ConsoleHangmanGame(string secretword) : base(secretword)
        {

        }

        public override char ReadLetter(List<char> blacklistLetters)
        {
            char letter;

            do
            {
                Console.WriteLine("Enter a letter");

                ConsoleKeyInfo key = Console.ReadKey();

                letter = key.KeyChar;

                Console.WriteLine();

            }
            while (blacklistLetters.Contains(letter));

            return letter;
        }

        public override void DisplayGuessedWord(string guessedWord)
        {
            foreach (char letter in guessedWord)
            {
                Console.Write(letter + " | ");
            }
            Console.WriteLine();
        }

        public override void DisplayEnteredLetters(List<char> letters)
        {
            Console.Write("Entered letters : ");
            foreach (char letter in letters)
                Console.Write(letter + " ");
            Console.WriteLine();
        }

        public override void DisplayAttemptsLeft(int attemptsLeft)
        {
            Console.WriteLine("Attempts left: " + attemptsLeft);
        }
    }
}
