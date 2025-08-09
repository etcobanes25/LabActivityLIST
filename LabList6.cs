using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<string> cities = new List<string>();

        Console.WriteLine("Enter city names (type 'exit' to finish):");

        while (true)
        {
            Console.Write("City: ");
            string input = Console.ReadLine();

            if (input.ToLower() == "exit")
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                cities.Add(input);
            }
            else
            {
                Console.WriteLine("Please enter a valid city name.");
            }
        }

        List<string> uniqueCities = cities.Distinct().ToList();
        uniqueCities.Sort();

        Console.WriteLine("\nCities in alphabetical order:");
        foreach (string city in uniqueCities)
        {
            Console.WriteLine(city);
        }
    }
}
