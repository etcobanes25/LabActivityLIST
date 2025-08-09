using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> studentNames = new List<string>();
        List<int> studentScores = new List<int>();

        Console.WriteLine("=== Student Quiz Ranker ===");

        // Input student names and scores
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();
            studentNames.Add(name);

            Console.Write("Enter score: ");
            int score = Convert.ToInt32(Console.ReadLine());
            studentScores.Add(score);
        }

        // Sorting based on score (descending) using simple logic
        for (int i = 0; i < studentScores.Count - 1; i++)
        {
            for (int j = i + 1; j < studentScores.Count; j++)
            {
                if (studentScores[j] > studentScores[i])
                {
                    // Swap scores
                    int tempScore = studentScores[i];
                    studentScores[i] = studentScores[j];
                    studentScores[j] = tempScore;

                    // Swap names (to match scores)
                    string tempName = studentNames[i];
                    studentNames[i] = studentNames[j];
                    studentNames[j] = tempName;
                }
            }
        }

        // Display top 3 performers
        Console.WriteLine("\nTop 3 Performers:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine((i + 1) + ". " + studentNames[i] + " - " + studentScores[i]);
        }
    }
}