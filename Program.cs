using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalNumbersGame
{
    internal class Program
    {
        public static void Main(string[] args)

        {
           
            // Välkomnar användaren och ber hen gissa vilket nummber datorn tänker på
            Console.WriteLine("Välkommen! Jag tänker på ett nummer mellan 1 och 20. Kan du gissa vilket?");

            // Skapa en maskin som ska ta fram ett slumpmässigt tal
            int secretNumber = new Random().Next(1, 21);

            // Allow user to enter a number. Remember to 'convert' the string to an integer.
            // Give the users input a name i.e. userGuess
            // Do a while loop using TryParse to catch whether users input is text or a number, so the system doesn't crash.

            int userGuess;

            /* Creating a for-loop which monitors and makes sure the user has used their 5 attempts. 
             * Likewise monitoring whether or not the user's guess is lower or higher than the computer-
             * generated secret number.
             */
            for (int attempts = 0; attempts < 5; attempts++)
            {
                while (!int.TryParse(Console.ReadLine(), out userGuess))
                {
                    Console.WriteLine("Du måste ange ett heltal.");

                }
                if (secretNumber == userGuess)
                {
                    Console.WriteLine("Du gizzadö Rätt. Graddiz!");
                    attempts = 5;

                }
                else if (userGuess < secretNumber && attempts < 4)
                {
                    Console.WriteLine("Du gizzadö för logt, förzök igön:");
                }
                else if (attempts < 4)
                {
                    Console.WriteLine("Du gizzadö för ögt, förzök igön:");
                }


                if (userGuess != secretNumber && attempts == 4)
                {
                    Console.WriteLine("Tyvärr, dy kundö intö gizza rätt med dina föm liv...");
                }
            }
        }







        //int attempts = 5;


        //if (attempts = 0; )

        //for (attempts = 0; attempts <= 5)




        //while (int.TryParse(Console.ReadLine(), out userGuess))
        //{
        //    Console.WriteLine("");
        //}


        //while (attempts <= 5)
        //{
        //    continue;
        //        Console.WriteLine("Försök igen"));
        //}


























        //int userNumber1 = GetNumberFromUser();
        //int userNumber2 = GetNumberFromUser();

        //int sum = userNumber1 + userNumber2;

        //public static int GetNumberFromUser()
        //{
        //    Console.WriteLine("Välj ett tal:");
        //    int userNumber = int.Parse(Console.ReadLine());
        //    while (!int.TryParse(Console.ReadLine(), out userNumber)) ;
        //    {
        //        Console.WriteLine("Du måste skriva ett heltal.");

        //    }
        //    return userNumber;

    }
}
