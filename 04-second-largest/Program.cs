using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine().Trim());
        string[] parts = Console.ReadLine().Trim()
            .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = int.Parse(parts[i]);

        int? largest = null, second = null;

        // TODO: single pass, tracking largest and second largest distinct values

        // Console.WriteLine(second == null ? "NONE" : second.ToString());
    }
}
