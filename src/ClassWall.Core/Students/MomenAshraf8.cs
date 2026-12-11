using System.Text;

namespace ClassWall.Core.Students;

public class MomenAshraf8 : IStudent
{
    public string Name => "Momen Ashraf";

    public string GitHubUsername => "MomenAshraf8";

    public string Bio => "Computer Engineering student & aspiring .NET Backend Developer.";

    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello visitor! Welcome to my page.";
        }
        return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100) return "Invalid";
        if (score >= 90) return "A";
        if (score >= 80) return "B";
        if (score >= 70) return "C";
        if (score >= 50) return "D";
        return "F";
    }

    public string FizzBuzz(int n)
    {
        if (n <= 0) return "";

        var items = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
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
        if (string.IsNullOrEmpty(text)) return 0;

        int count = 0;
        foreach (char c in text.ToLower())
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
            {
                count++;
            }
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        var counts = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text)) return counts;

        string[] rawWords = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        foreach (string raw in rawWords)
        {
            var sb = new StringBuilder();
            foreach (char c in raw)
            {
                if (!char.IsPunctuation(c))
                {
                    sb.Append(char.ToLower(c));
                }
            }

            string cleanWord = sb.ToString();
            if (cleanWord.Length > 0)
            {
                if (counts.ContainsKey(cleanWord))
                {
                    counts[cleanWord]++;
                }
                else
                {
                    counts[cleanWord] = 1;
                }
            }
        }
        return counts;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        var evens = new List<int>();
        if (numbers == null) return evens;

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                evens.Add(num);
            }
        }
        evens.Sort();
        return evens;
    }
}