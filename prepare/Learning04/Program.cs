using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assignemnt = new Assignment("Vance Wayne", "Codeing");
        Console.WriteLine(assignemnt.GetSummary());

        MathAssignment math = new MathAssignment("Vance Wayne", "Calculus", "4.7", "2-24");
        Console.WriteLine(math.GetSummary());
        Console.WriteLine(math.GetHomeworkList());

        WritingAssignment writing = new WritingAssignment("Vance Wayne", "Writing 301", "In The Lab With Agazis");
        Console.WriteLine(writing.GetSummary());
        Console.WriteLine(writing.GetWritingInformation());
    }
}