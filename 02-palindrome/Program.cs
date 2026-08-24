using System;
using System.Linq;

class Program
{
    public static bool IsPalindrome(String text)
    {
  
       string cleanText = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToLower();
       string reversed = new string(cleanText.Reverse().ToArray());

       return cleanText == reversed;
    }

    static void Main()
    {
        string line;
        
        while ((line = Console.ReadLine()) != null)
        {
            if (line.Length == 0) continue;
            Console.WriteLine(IsPalindrome(line) ? "YES" : "NO");
        }
    }
}
