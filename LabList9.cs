using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> originalNames = new List<string>();
        List<string> formattedNames = new List<string>();

        Console.WriteLine("Enter 6 full names:");

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Name {0}: ", i + 1);
            string name = Console.ReadLine().Trim();
            originalNames.Add(name);

            // Split name into words
            string[] words = name.Split(' ');
            string formattedName = "";

            foreach (string word in words)
            {
                if (word.Length > 0)
                {
                    string capitalizedWord = word.Substring(0, 1).ToUpper() + word.Substring(1).ToLower();
                    formattedName += capitalizedWord + " ";
                }
            }

            formattedName = formattedName.Trim(); // Remove last space
            formattedNames.Add(formattedName);
        }

        Console.WriteLine("\nOriginal Names:");
        foreach (string name in originalNames)
        {
            Console.WriteLine(name);
        }

        Console.WriteLine("\nFormatted Names:");
        foreach (string name in formattedNames)
        {
            Console.WriteLine(name);
        }
    }
}