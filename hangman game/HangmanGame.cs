using hangman_game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace hangman_game
{
    public abstract class HangmanGame
    {

        private const int MaxAttempt = 8;
        public int AttemptsLeft { get; private set; }

        public List<char> EnteredLetter { get; private set; }

        public List<char> chars { get; private set; }

        public string SecretWord { get; private set; }
        public string GuessedWord { get; private set; }

        public bool SecretWordIsGuessed { get { return SecretWord == GuessedWord; } }

        

        public HangmanGame(string secretword)
        {
            SecretWord = secretword;
            chars = new List<char>();

            for (int i = 0; i < secretword.Length; i++)
            {
                GuessedWord += "-";
                chars.Add('-');
            }
            AttemptsLeft = MaxAttempt;
            EnteredLetter = new List<char>();
            
        }

        private void UpdateGuessedWord(char letter)
        {
            
            
            
            for (int i = 0; i < SecretWord.Length; i++)
            {
                
                if (SecretWord[i] == letter)
                    chars[i] = letter;
                else
                    continue;

            }

            GuessedWord = string.Empty;

            foreach (char c in chars) {
                GuessedWord += c;
            }
            

        }

        public void PlayGame() 
        {
            for (int i=0; i < MaxAttempt; i++)
            {
                DisplayGuessedWord(GuessedWord);

                char letter = ReadLetter(EnteredLetter);

                UpdateGuessedWord(letter);

                AttemptsLeft--;

                DisplayEnteredLetters(EnteredLetter);

                DisplayAttemptsLeft(AttemptsLeft);

                if (SecretWordIsGuessed)
                {
                    Console.WriteLine("You won!");
                        return;
                }
            }
            Console.WriteLine("you lost!");


        }

        public abstract char ReadLetter(List<char> blacklistLetters);
        public abstract void DisplayGuessedWord(string guessedWord);
        public abstract void DisplayEnteredLetters(List<char> letters);
        public abstract void DisplayAttemptsLeft(int attemptsLeft);

    }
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

            blacklistLetters.Add(letter);

            return letter;
        }

        public override void DisplayGuessedWord(string guessedWord)
        {
            foreach(char letter in guessedWord) 
            {
                Console.Write(letter + " | ");
            }
            Console.WriteLine();
        }

        public override void DisplayEnteredLetters(List<char> letters)
        {
            Console.Write("Entered letters : ");
            foreach (char letter in letters) Console.Write(letter + " ");
            Console.WriteLine();
        }

        public override void DisplayAttemptsLeft(int attemptsLeft)
        {
            Console.WriteLine("Attempts left: " + attemptsLeft);
        }
    }

    
}
