using System;

class Program
{
    static void Main()
    {
        // Enter your student name:
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        // Enter your marks:
        Console.Write("Enter mark for Subject 1: ");
        double mark1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter mark for Subject 2: ");
        double mark2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter mark for Subject 3: ");
        double mark3 = Convert.ToDouble(Console.ReadLine());

        // Calculate total and average marks
        double addition = mark1 + mark2 + mark3;
        double average = addition / 3;

        // Check pass or fail
        string result = addition >= 150 ? "PASS" : "FAIL";

        // Display results
        Console.WriteLine("\n===== STUDENT RESULTS =====");
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Total Marks: " + addition);
        Console.WriteLine("Average Marks: " + Math.Round(average, 1));
        Console.WriteLine("Result: " + result);
        Console.WriteLine("Result Issued At: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}