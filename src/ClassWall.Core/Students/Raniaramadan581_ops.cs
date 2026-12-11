namespace ClassWall.Core.Students;
public class Raniaramadan581_ops : IStudent
{
    public string Name => "Rania Ramadan";
    public string GitHubUsername => "raniaramadan581-ops";
    public string Bio => "Backend student at GDG.";

    public string Greet(string visitorName)
    {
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
        var items = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 15 == 0) items.Add("FizzBuzz");
            else if (i % 3 == 0) items.Add("Fizz");
            else if (i % 5 == 0) items.Add("Buzz");
            else items.Add(i.ToString());
        }
        return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
        int count = 0;
        foreach (char c in text.ToLower())
        {
            if ("aeiou".Contains(c)) count++;
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        string clean = "";
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c)) clean += c;
        }

        var result = new Dictionary<string, int>();

        foreach (string word in clean.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (result.ContainsKey(word)) result[word]++;
            else result[word] = 1;
        }
        return result;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        var evens = new List<int>();
        foreach (int n in numbers)
        {
            if (n % 2 == 0) evens.Add(n);
        }
        evens.Sort();
        return evens;
    }
}
