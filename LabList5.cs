using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> grades = new List<int>();
        int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

        Console.WriteLine("Enter 7 student grades (0–100):");

        while (grades.Count < 7)
        {
            Console.Write($"Grade {grades.Count + 1}: ");
            string input = Console.ReadLine();
            int grade;

            if (int.TryParse(input, out grade) && grade >= 0 && grade <= 100)
            {
                grades.Add(grade);

                int category = grade / 10; // Pre-categorize
                switch (category)
                {
                    case 10:
                    case 9:
                        countA++;
                        break;
                    case 8:
                        countB++;
                        break;
                    case 7:
                        countC++;
                        break;
                    case 6:
                        countD++;
                        break;
                    default:
                        countF++;
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Enter a number between 0 and 100.");
            }
        }

        Console.WriteLine("\nGrade Summary:");
        Console.WriteLine($"A: {countA}");
        Console.WriteLine($"B: {countB}");
        Console.WriteLine($"C: {countC}");
        Console.WriteLine($"D: {countD}");
        Console.WriteLine($"F: {countF}");
    }
}

