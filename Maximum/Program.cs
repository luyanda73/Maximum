using System;

class Program
{
    static void Main()
    {
        int max = int.MinValue; // Start with the smallest possible integer
        Console.WriteLine("Enter 5 numbers to find the maximum:");

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Enter number {i}: ");
            int input = int.Parse(Console.ReadLine());

            if (input > max)
            {
                max = input; // Update max if current input is larger
            }
        }

        Console.WriteLine($"\nThe maximum number is: {max}");
    }
}