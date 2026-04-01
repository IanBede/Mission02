using System;

namespace DiceSimulator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Welcome message
            Console.WriteLine("Welcome to the dice throwing simulator!");
            
            // Ask for user input
            Console.Write("How many dice rolls would you like to simulate? ");
            
            if (int.TryParse(Console.ReadLine(), out int numRolls))
            {
                // Pass the number to the second class
                DiceRoller dr = new DiceRoller();
                int[] results = dr.SimulateRolls(numRolls);

                Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
                Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
                Console.WriteLine($"Total number of rolls = {numRolls}.\n");

                // Print the histogram
                for (int i = 2; i <= 12; i++)
                {
                    // Calculate percentage
                    double percentage = ((double)results[i] / numRolls) * 100;
                    int numAsterisks = (int)Math.Round(percentage);

                    string stars = new string('*', numAsterisks);
                    Console.WriteLine($"{i}: {stars}");
                }

                Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
            }
        }
    }
}