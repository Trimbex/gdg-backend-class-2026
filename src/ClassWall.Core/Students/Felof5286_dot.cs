namespace ClassWall.Core.Students;

public class Felof5286_dot : IStudent
{
    public string Name => "Felobater Essam";
    public string GitHubUsername => "felof5286-dot";
    public string Bio => "Backend student at GDG, learning C# and building small projects.";

    public string Greet(string visitorName)
    {
        return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100)
            return "Invalid";
        else if (score >= 90)
            return "A";
        else if (score >= 80)
            return "B";
        else if (score >= 70)
            return "C";
        else if (score >= 50)
            return "D";
        else
            return "F";
    }

    public string FizzBuzz(int n)
    {
        List<string> result = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
                result.Add("FizzBuzz");
            else if (i % 3 == 0)
                result.Add("Fizz");
            else if (i % 5 == 0)
                result.Add("Buzz");
            else
                result.Add(i.ToString());
        }
        return string.Join(", ", result);
    }

    public int CountVowels(string text)
    {
        int count = 0;
        foreach (char c in text.ToLower())
        {
            if ("aeiou".Contains(c))
                count++;
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        string clean = "";
        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
                clean += c;
        }
        string[] words = clean.ToLower().Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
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
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                result.Add(number);
        }
        result.Sort();
        return result;
    }
}
