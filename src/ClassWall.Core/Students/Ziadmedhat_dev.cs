// ============================================================================
//  Ziad Medhat - class wall page (Assignment 5, session 5).
//  One file, plain C# only: no files, no network, no Console, no threads.
// ============================================================================
namespace ClassWall.Core.Students;

public class Ziadmedhat_dev : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Ziad Medhat";
    public string GitHubUsername => "ziadmedhat-dev";
    public string Bio => "Computer science student in Egypt, learning C# and the .NET backend one session at a time.";

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello! Thanks for stopping by my page.";
        }

        return $"Hello {visitorName}! Welcome to my page.";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100)
        {
            return "Invalid";
        }
        else if (score >= 90)
        {
            return "A";
        }
        else if (score >= 80)
        {
            return "B";
        }
        else if (score >= 70)
        {
            return "C";
        }
        else if (score >= 50)
        {
            return "D";
        }
        else
        {
            return "F";
        }
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        var items = new List<string>();

        for (int i = 1; i <= n; i++)
        {
            if (i % 15 == 0)
            {
                items.Add("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                items.Add("Fizz");
            }
            else if (i % 5 == 0)
            {
                items.Add("Buzz");
            }
            else
            {
                items.Add(i.ToString());
            }
        }

        return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
        int count = 0;

        if (string.IsNullOrEmpty(text))
        {
            return count;
        }

        foreach (char c in text.ToLower())
        {
            if ("aeiou".Contains(c))
            {
                count++;
            }
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        var counts = new Dictionary<string, int>();

        if (string.IsNullOrEmpty(text))
        {
            return counts;
        }

        var cleaned = new System.Text.StringBuilder();
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleaned.Append(c);
            }
        }

        string[] words = cleaned.ToString().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (counts.ContainsKey(word))
            {
                counts[word]++;
            }
            else
            {
                counts[word] = 1;
            }
        }

        return counts;
    }

    // ---- Session 4: lists ---------------------------------------------------
    public List<int> EvenSorted(List<int> numbers)
    {
        var evens = new List<int>();

        if (numbers == null)
        {
            return evens;
        }

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                evens.Add(number);
            }
        }

        evens.Sort();
        return evens;
    }
}
