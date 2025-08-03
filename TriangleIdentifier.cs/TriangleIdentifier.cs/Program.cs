using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Triangle Type Identifier ===");

        // Prompt user for the three sides
        Console.Write("Enter side 1: ");
        string input1 = Console.ReadLine();
        Console.Write("Enter side 2: ");
        string input2 = Console.ReadLine();
        Console.Write("Enter side 3: ");
        string input3 = Console.ReadLine();

        double side1, side2, side3;

        // Check if all inputs are valid numbers
        if (double.TryParse(input1, out side1) &&
            double.TryParse(input2, out side2) &&
            double.TryParse(input3, out side3))
        {
            // Optional: Check if the sides can form a triangle
            if (side1 + side2 > side3 &&
                side1 + side3 > side2 &&
                side2 + side3 > side1)
            {
                // Determine triangle type
                if (side1 == side2 && side2 == side3)
                    Console.WriteLine("This is an Equilateral Triangle.");
                else if (side1 == side2 || side2 == side3 || side1 == side3)
                    Console.WriteLine("This is an Isosceles Triangle.");
                else
                    Console.WriteLine("This is a Scalene Triangle.");
            }
            else
            {
                Console.WriteLine("The given sides do not form a valid triangle.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter numeric values.");
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
