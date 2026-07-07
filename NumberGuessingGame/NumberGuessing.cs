using System;
using System.Collections.Generic;
using System.Text;

namespace NumberGuessingGame
{
    internal class NumberGuessing
    {
        private int numberToGuess = 0;
        private int minimum = 0;
        private int maximum = 0;

        public NumberGuessing(int minimum, int maximum)
        {
            GenerateRandomNumber(minimum,maximum);
        }

        public void GenerateRandomNumber(int minimum, int maximum)
        public void GenerateRandomNumber(int minimum, int maximum)
        {
            Random rand = new Random();
            numberToGuess = rand.Next(minimum, maximum);

            this.maximum = maximum;
            this.minimum = minimum;
        
        }

        public GuessResult MakeGuess(int guess)
        {
            if (guess > maximum)
            {
                return GuessResult.OutOfLimits;
            }

            else if (guess < minimum)
            {
                return GuessResult.OutOfLimits;
            }

            if (guess == numberToGuess)
            {
                GuessResult result = GuessResult.Correct;
                return result;
            }
            else if (guess < numberToGuess)
                {
                return GuessResult.TooLow;
                }
            else
            {
                return GuessResult.TooHigh;
            }
        }
    }
}
