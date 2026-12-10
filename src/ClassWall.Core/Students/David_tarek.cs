// David Tarek Rizk - GDG Backend Track 2026
namespace ClassWall.Core.Students;

public class David_tarek : IStudent
{
    // ---- Profile ------------------------------------------------------------
    public string Name => "David Tarek Rizk";
    public string GitHubUsername => "david-tarek";
    public string Bio => "Backend development student at GDG on Campus CIC, learning C# and .NET.";

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello, visitor! Welcome to my page.";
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
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        int count = 0;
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

        string cleaned = "";
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleaned += c;
            }
        }

        string[] words = cleaned.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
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
