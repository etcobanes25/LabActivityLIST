using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> usernames = new List<string>();

        Console.WriteLine("Enter 5 usernames:");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Username {i + 1}: ");
            string input = Console.ReadLine();
            usernames.Add(input);
        }

        Console.Write("\nEnter a character to search for: ");
        string searchChar = Console.ReadLine().ToLower();

        Console.WriteLine("\nUsernames containing the character:");
        foreach (string name in usernames)
        {
            if (name.ToLower().Contains(searchChar))
            {
                Console.WriteLine(name);
            }
        }
    }
}