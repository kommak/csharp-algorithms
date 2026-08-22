using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    // Reads every whitespace-separated integer in the input into a queue.
    // Use this when the numbers are spread across lines unpredictably.
    static Queue<int> ReadAllInts()
    {
        var q = new Queue<int>();
        string line;
        while ((line = Console.ReadLine()) != null)
            foreach (var s in line.Split(new char[] { ' ', '\t' },
                                         StringSplitOptions.RemoveEmptyEntries))
                q.Enqueue(int.Parse(s));
        return q;
    }

    static void Main()
    {
        var input = ReadAllInts();

        int n = input.Dequeue();
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = input.Dequeue();

        int q = input.Dequeue();
        for (int i = 0; i < q; i++)
        {
            int target = input.Dequeue();
            // TODO: Console.WriteLine(BinarySearch(a, target));
        }
    }
}
