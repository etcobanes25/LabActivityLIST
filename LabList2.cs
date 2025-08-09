using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<decimal> prices = new List<decimal>();
        decimal input;

        Console.WriteLine("Enter item prices (type -1 to finish):");

        while (true)
        {
            Console.Write("Price: ");
            input = Convert.ToDecimal(Console.ReadLine());

            if (input == -1)
            {
                break;
            }
            else if (input < 0)
            {
                Console.WriteLine("Negative price is not allowed.");
            }
            else
            {
                prices.Add(input);
            }
        }

        if (prices.Count > 0)
        {
            Console.WriteLine("\nSummary:");
            Console.WriteLine("Total items: " + prices.Count);
            Console.WriteLine("Average price: " + prices.Average().ToString("F2"));
            Console.WriteLine("Highest price: " + prices.Max().ToString("F2"));
            Console.WriteLine("Lowest price: " + prices.Min().ToString("F2"));
        }
        else
        {
            Console.WriteLine("No prices were entered.");
        }
    }
}