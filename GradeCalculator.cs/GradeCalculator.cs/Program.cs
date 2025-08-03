using System;

class GradeCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Grade Calculator ===");

        // Ask user to enter a numerical grade
        Console.Write("Enter your numerical grade (0 - 100): ");
        string input = Console.ReadLine();
        int grade;

        // Validate input
        if (int.TryParse(input, out grade))
        {
            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Grade must be between 0 and 100.");
            }
            else
            {
                // Determine letter grade
                if (grade >= 90)
                    Console.WriteLine("Your grade is: A");
                else if (grade >= 80)
                    Console.WriteLine("Your grade is: B");
                else if (grade >= 70)
                    Console.WriteLine("Your grade is: C");
                else if (grade >= 60)
                    Console.WriteLine("Your grade is: D");
                else
                    Console.WriteLine("Your grade is: F");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }

        // Optional: Pause before closing
        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
