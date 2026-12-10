namespace ClassWall.Core.Students;

public class Ahmed_dev_x1 : IStudent
{
    public string Name => "Ahmed Khalaf Erfan";

    public string GitHubUsername => "ahmed-dev-x1";

    public string Bio => "BIS Student & .NET Backend Developer passionate about C#, APIs, and problem solving.";

    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
            return "Hello visitor, welcome to my ClassWall page!";

        return $"Hello {visitorName}, welcome to my ClassWall page!";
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
                items.Add("FizzBuzz");
            else if (i % 3 == 0)
                items.Add("Fizz");
            else if (i % 5 == 0)
                items.Add("Buzz");
            else
                items.Add(i.ToString());
        }

        return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;

        int count = 0;
        foreach (char c in text)
        {
            char lower = char.ToLowerInvariant(c);
            if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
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

        var cleanedChars = new List<char>();
        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
            {
                cleanedChars.Add(char.ToLowerInvariant(c));
            }
        }

        string cleanedText = new string(cleanedChars.ToArray());
        string[] words = cleanedText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (counts.ContainsKey(word))
                counts[word]++;
            else
                counts[word] = 1;
        }

        return counts;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        var result = new List<int>();
        if (numbers == null || numbers.Count == 0)
            return result;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                result.Add(n);
            }
        }

        result.Sort();
        return result;
    }
}