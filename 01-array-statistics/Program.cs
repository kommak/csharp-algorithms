using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        // read n (first line)
        int n = int.Parse(Console.ReadLine().Trim());

        // read the n numbers (second line)
        string[] parts = Console.ReadLine().Trim()
            .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        int[] a = new int[n];
        for (int i = 0; i < n; i++)
            a[i] = int.Parse(parts[i]);

        long sum = 0;                 // long: a sum of ints can overflow int
        int min = a[0], max = a[0];
        for (int i = 0; i < n; i++)
        {
            sum += a[i];
            if (a[i] < min) min = a[i];
            if (a[i] > max) max = a[i];
        }

        double avg = (double)sum / n; // cast before dividing, or this is integer division

        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Min: " + min);
        Console.WriteLine("Max: " + max);
        Console.WriteLine("Average: " +
            avg.ToString("F2", CultureInfo.InvariantCulture));
    }
}
