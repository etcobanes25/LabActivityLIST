using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        List<int> filtered = new List<int>();

        Console.WriteLine("Enter 10 numbers:");

        for (int i = 0; i < 10; i++)
        {
            int num;
            bool valid = false;

            while (!valid)
            {
                Console.Write("Number {0}: ", i + 1);
                string input = Console.ReadLine();

                if (int.TryParse(input, out num))
                {
                    numbers.Add(num);
                    valid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer.");
                }
            }
        }

        // Filtering numbers > 50
        foreach (int n in numbers)
        {
            if (n > 50)
            {
                filtered.Add(n);
            }
        }

        Console.WriteLine("\nOriginal list ({0} numbers):", numbers.Count);
        foreach (int n in numbers)
        {
            Console.Write(n + " ");
        }

        Console.WriteLine("\n\nFiltered list (>50) ({0} numbers):", filtered.Count);
        foreach (int n in filtered)
        {
            Console.Write(n + " ");
        }
    }
}