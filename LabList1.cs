using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter student name (type 'done' to finish):");
        List<string> names = new List<string>();

        while (true)
        {
            Console.Write("Student name: ");
            string input = Console.ReadLine();

            if (input.ToLower() == "done")
            {
                break;
            }

            names.Add(input);
        }

        Console.WriteLine("\nStudents present:");
        foreach (string name in names)
        {
            Console.WriteLine(name.ToUpper());
        }

        int countA = 0;
        foreach (string name in names)
        {
            if (name.ToUpper().StartsWith("A"))
            {
                countA++;
            }
        }

        Console.WriteLine("\nNumber of names that start with 'A': " + countA);
    }
}