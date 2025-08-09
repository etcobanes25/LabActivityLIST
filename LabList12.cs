using System;
using System.Collections.Generic;

namespace Act12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> productNames = new List<string>();
            List<int> stockCounts = new List<int>();

            // Input product names and stocks
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter product name #{0}: ", i + 1);
                productNames.Add(Console.ReadLine());

                Console.Write("Enter stock count for {0}: ", productNames[i]);
                int stock = int.Parse(Console.ReadLine());
                stockCounts.Add(stock);
            }

            Console.WriteLine("\nUpdated Stock Levels:");
            for (int i = 0; i < productNames.Count; i++)
            {
                if (stockCounts[i] < 10)
                {
                    stockCounts[i] += 20;
                    Console.WriteLine("{0} - {1} (Restocked)", productNames[i], stockCounts[i]);
                }
                else
                {
                    Console.WriteLine("{0} - {1}", productNames[i], stockCounts[i]);
                }
            }
        }
    }
}