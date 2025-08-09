using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> uniqueWords = new List<string>();

        Console.WriteLine("Enter 5 different sentences:");

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Sentence {i}: ");
            string sentence = Console.ReadLine().ToLower();

            string[] words = sentence.Split(' ');

            foreach (string word in words)
            {
                if (!uniqueWords.Contains(word) && word != "")
                {
                    uniqueWords.Add(word);
                }
            }
        }

        uniqueWords.Sort();

        Console.WriteLine($"\nTotal Unique Words: {uniqueWords.Count}");
        Console.WriteLine("List of Unique Words:");
        foreach (string word in uniqueWords)
        {
            Console.WriteLine(word);
        }
    }
}