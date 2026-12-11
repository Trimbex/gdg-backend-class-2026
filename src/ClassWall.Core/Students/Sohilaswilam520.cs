namespace ClassWall.Core.Students;

public class Sohilaswilam520 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Sohila Ahmed";
    public string GitHubUsername => "sohilaswilam520";
    public string Bio => "Backend developer in training, learning C# and Git.";

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
            return "Hello, friend!";

        return $"Hello, {visitorName}!";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100)
            return "Invalid";
        if (score >= 90)
            return "A";
        if (score >= 80)
            return "B";
        if (score >= 70)
            return "C";
        if (score >= 50)
            return "D";

        return "F";
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        var list = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 15 == 0)
                list.Add("FizzBuzz");
            else if (i % 3 == 0)
                list.Add("Fizz");
            else if (i % 5 == 0)
                list.Add("Buzz");
            else
                list.Add(i.ToString());
        }
        return string.Join(", ", list);
    }

    public int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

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
        var counts = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text))
            return counts;

        var cleanedChars = new List<char>();
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
                cleanedChars.Add(c);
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
        if (numbers == null)
            return result;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                result.Add(n);
        }
        result.Sort();
        return result;
    }
}