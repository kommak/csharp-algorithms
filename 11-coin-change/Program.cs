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
        int target = input.Dequeue();
        int k = input.Dequeue();

        int[] coins = new int[k];
        for (int i = 0; i < k; i++) coins[i] = input.Dequeue();

        const int IMPOSSIBLE = int.MaxValue;
        int[] best = new int[target + 1];

        // TODO: fill best[] bottom-up, then print best[target] or -1
    }
}
