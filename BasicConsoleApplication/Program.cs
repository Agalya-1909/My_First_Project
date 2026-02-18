using System;

namespace BasicConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Basic C# Console Application ===");

            // Prompt user for their name
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            // Validate name input
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty. Please restart the program.");
                return;
            }

            // Prompt user for their age
            Console.Write("Enter your age: ");
            string ageInput = Console.ReadLine();
            int age;

            // Validate age input
            if (!int.TryParse(ageInput, out age) || age <= 0)
            {
                Console.WriteLine("Invalid age. Please enter a positive number.");
                return;
            }

            // Display a greeting message
            Console.WriteLine($"\nHello, {name}! You are {age} years old.");

            // Example of a simple calculation
            int yearsTo100 = 100 - age;
            if (yearsTo100 > 0)
            {
                Console.WriteLine($"You will turn 100 in {yearsTo100} years.");
            }
            else
            {
                Console.WriteLine("You are already 100 or older!");
            }

            // Wait for user before closing
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}