using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> originalList = new List<int>();
        List<int> evenList = new List<int>();
        List<int> oddList = new List<int>();

        Console.WriteLine("Enter 12 numbers:");

        for (int i = 0; i < 12; i++)
        {
            Console.Write("Number {0}: ", i + 1);
            int num = Convert.ToInt32(Console.ReadLine());

            // Add to original list
            originalList.Add(num);

            // Check if even or odd
            if (num % 2 == 0)
            {
                evenList.Add(num);
            }
            else
            {
                oddList.Add(num);
            }
        }

        Console.WriteLine("\nOriginal Numbers:");
        Console.WriteLine(string.Join(", ", originalList));

        Console.WriteLine("\nEven Numbers:");
        Console.WriteLine(string.Join(", ", evenList));

        Console.WriteLine("\nOdd Numbers:");
        Console.WriteLine(string.Join(", ", oddList));
    }
}