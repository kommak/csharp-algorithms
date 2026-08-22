using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine().Trim());
        var students = new List<Student>();

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Trim()
                .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            // TODO: students.Add(new Student(parts[0], int.Parse(parts[1])));
        }

        // TODO: sort, print each student, then print the average
    }
}

// TODO: implement this class
class Student : IComparable<Student>
{
    // private readonly fields, constructor, properties

    public int CompareTo(Student other)
    {
        // grade descending, then name ascending
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        throw new NotImplementedException();
    }
}
