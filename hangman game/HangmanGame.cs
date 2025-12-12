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
                //else
                //    continue;

            }

            GuessedWord = string.Empty;

            foreach (char c in chars)
            {
                GuessedWord += c;
            }


        }

        public void PlayGame()
        {
            for (int i = 0; i < MaxAttempt; i++)
            {
                DisplayGuessedWord(GuessedWord);

                char letter = ReadLetter(EnteredLetter);
                EnteredLetter.Add(letter);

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

}
