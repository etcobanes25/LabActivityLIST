using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> products = new List<string>();

        Console.WriteLine("Enter 8 product names:");

        while (products.Count < 8)
        {
            Console.Write($"Product {products.Count + 1}: ");
            string product = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(product))
            {
                products.Add(product);
            }
            else
            {
                Console.WriteLine("Please enter a valid product name.");
            }
        }

        Console.Write("\nEnter a keyword to search: ");
        string keyword = Console.ReadLine().ToLower();

        List<string> matched = new List<string>();

        foreach (string product in products)
        {
            if (product.ToLower().Contains(keyword))
            {
                matched.Add(product);
            }
        }

        Console.WriteLine("\nSearch Results:");
        if (matched.Count > 0)
        {
            foreach (string item in matched)
            {
                Console.WriteLine(item);
            }
        }
        else
        {
            Console.WriteLine("No products found.");
        }
    }
}
