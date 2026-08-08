// Gives access to basic C#/.NET classes such as Console, String, DateTime, Exception, etc.
using System;
// Gives access to collection types such as List<T>, Dictionary<TKey, TValue>, and Queue<T>.
using System.Collections.Generic;
// Gives access to LINQ methods such as Where(), Select(), OrderBy(), FirstOrDefault(), etc.
using System.Linq;
using PersonalDashboardConsoleApp;


internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=============================================");
        Console.WriteLine("              Personal Dashboard");
        Console.WriteLine("=============================================");


        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Budget");
            Console.WriteLine("2. Meals");
            Console.WriteLine("3. Journal");
            Console.WriteLine("4. Projects");
            Console.WriteLine("5. Goals");
            Console.WriteLine("6. Exit");

            Console.Write("\nEnter Here: ");

            if (!int.TryParse(Console.ReadLine(), out int input))
            {
                Console.WriteLine("Please enter a number from 1-6.");
                continue;
            }

            switch (input)
            {
                case 1:
                    Budget.DisplayBudgetMenu();
                    Console.WriteLine("Call Budget class");
                    break;

                case 2:
                    Meals.DisplayMealsMenu();
                    Console.WriteLine("Call Meals class");
                    break;

                case 3:
                    Journal.DisplayJournalMenu();
                    Console.WriteLine("Call Journal class");
                    break;

                case 4:
                    Projects.DisplayProjectsMenu();
                    Console.WriteLine("Call Projects class");
                    break;

                case 5:
                    Goals.DisplayGoalsMenu();
                    Console.WriteLine("Call Goals class");
                    break;

                case 6:
                    Console.WriteLine("Closing Personal Dashboard...");
                    return;

                default:
                    Console.WriteLine("Invalid input. Please enter 1-6.");
                    break;
            }
        }
    }
}