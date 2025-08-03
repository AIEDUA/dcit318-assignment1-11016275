using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Ticket Price Calculator ===");

        // Ask the user for their age
        Console.Write("Enter your age: ");
        string input = Console.ReadLine();
        int age;

        // Try to convert the input to an integer
        if (int.TryParse(input, out age))
        {
            // Check age range for discounted price
            if (age <= 12 || age >= 65)
            {
                Console.WriteLine("Your ticket price is: GHC 7");
            }
            else
            {
                Console.WriteLine("Your ticket price is: GHC 10");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
