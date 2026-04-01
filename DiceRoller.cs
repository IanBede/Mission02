using System;

namespace DiceSimulator
{
    public class DiceRoller
    {
        // Method that simulates the rolls and returns an array of results
        public int[] SimulateRolls(int numRolls)
        {
            // Array size 13 to easily map sums 2-12 to indices 2-12
            int[] rollTotals = new int[13]; 
            Random rand = new Random();

            for (int i = 0; i < numRolls; i++)
            {
                int die1 = rand.Next(1, 7); // Roll first 6-sided die
                int die2 = rand.Next(1, 7); // Roll second 6-sided die
                int sum = die1 + die2;

                rollTotals[sum]++; // Increment the count for that sum [cite: 2, 3]
            }

            return rollTotals;
        }
    }
}