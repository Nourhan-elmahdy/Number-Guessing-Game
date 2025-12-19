namespace Number_Guessing_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int correct = random.Next(1, 11);

            Console.WriteLine(correct);

            bool flag = false;
            while (!flag)
            {
                Console.WriteLine("Enter your Guess: ");
                int.TryParse(Console.ReadLine(), out int guess);

                if (check(guess, correct, flag))
                    break;
            }
            
        }

        #region Methods
            
        static bool check(int guess, int correct, bool flag )
        {
            if (guess > correct)
            {
                Console.WriteLine("your guess is too high!");
                return false;
            }
                
            else if (guess < correct)
            {
                Console.WriteLine("your guess is too low");
                return false;
            }
                
            else
            {
                Console.WriteLine("Congratulations! you got the correct guess!!");
                return true;
                flag = true;
            }
               
        }

        #endregion
    }
}
