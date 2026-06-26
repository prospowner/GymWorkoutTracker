using System;
using System.Collections.Generic;

namespace DailyGrind
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creating a list that would store the exercises
            List<string> Exercises = new List<string> { "Push-ups", "Sit-ups", "Lunges", "Pull-ups" };
            int completedCount = 0;

            Console.WriteLine("--- Exercise Tracker ---");
            Console.WriteLine("Type an exercise you completed:");

            // Its a loop that will run until all exercises are finished
            while (completedCount < Exercises.Count)
            {
                string input = Console.ReadLine();

                // checking if the input is in the list of exercises
                if (Exercises.Contains(input))
                {
                    completedCount++;
                    Console.WriteLine($"You've completed {completedCount} out of {Exercises.Count} exercises.");
                }
                else
                {
                    Console.WriteLine("Exercise not found.");
                }
            }

            Console.WriteLine("Day Complete: 100% Locked In!");
        }
    }
}