using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string[] p = Console.ReadLine().Trim()
            .Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int rows = int.Parse(p[0]), cols = int.Parse(p[1]);

        // TODO: memo table, recursive Paths(r, c), print the result as long
    }
}
