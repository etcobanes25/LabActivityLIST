using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> nameList = new List<string>();
        List<float> salaryList = new List<float>();

        Console.Write("Enter number of employees: ");
        int count = Convert.ToInt32(Console.ReadLine());

        // Step 1: Input names and salaries
        for (int i = 0; i < count; i++)
        {
            Console.Write("Enter name of employee {0}: ", i + 1);
            string name = Console.ReadLine();
            nameList.Add(name);

            Console.Write("Enter salary of {0}: ", name);
            float salary = Convert.ToSingle(Console.ReadLine());
            salaryList.Add(salary);
        }

        // Step 2: Apply raise
        for (int i = 0; i < salaryList.Count; i++)
        {
            if (salaryList[i] < 15000)
            {
                salaryList[i] += salaryList[i] * 0.05f; // 5% raise
            }
            else if (salaryList[i] >= 15000 && salaryList[i] <= 30000)
            {
                salaryList[i] += salaryList[i] * 0.03f; // 3% raise
            }
            // No raise if above 30000
        }

        // Step 3: Display all employees with new salaries
        Console.WriteLine("\nAll Employees with Adjusted Salaries:");
        for (int i = 0; i < nameList.Count; i++)
        {
            Console.WriteLine("{0}: {1:F2}", nameList[i], salaryList[i]);
        }

        // Step 4: Display employees earning above 25,000
        Console.WriteLine("\nEmployees earning above 25,000:");
        for (int i = 0; i < nameList.Count; i++)
        {
            if (salaryList[i] > 25000)
            {
                Console.WriteLine("{0}: {1:F2}", nameList[i], salaryList[i]);
            }
        }
    }
}