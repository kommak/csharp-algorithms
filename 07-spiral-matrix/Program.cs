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
        int n = input.Dequeue(), m = input.Dequeue();

        int[,] g = new int[n, m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                g[i, j] = input.Dequeue();

        // TODO: walk the four boundaries inwards, appending to a StringBuilder
    }
}
