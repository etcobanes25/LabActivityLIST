using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> birthYears = new List<string>();
        int currentYear = DateTime.Now.Year;

        Console.WriteLine("Enter 5 birth years:");

        while (birthYears.Count < 5)
        {
            Console.Write($"Birth year #{birthYears.Count + 1}: ");
            string input = Console.ReadLine();

            // Check if numeric
            if (int.TryParse(input, out int year))
            {
                birthYears.Add(input);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a numeric year.");
            }
        }

        Console.WriteLine("\nAge and Classification:");
        foreach (string yearStr in birthYears)
        {
            int year = Convert.ToInt32(yearStr);
            int age = currentYear - year;
            string category;

            if (age < 18)
            {
                category = "Minor";
            }
            else if (age <= 59)
            {
                category = "Adult";
            }
            else
            {
                category = "Senior";
            }

            Console.WriteLine($"Birth Year: {year} | Age: {age} | Category: {category}");
        }
    }
}