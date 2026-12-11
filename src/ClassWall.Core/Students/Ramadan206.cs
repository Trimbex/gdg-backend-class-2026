namespace ClassWall.Core.Students;

public class Ramadan206 : IStudent
{
    //  Profile 
    public string Name => "Ramadan Mostafa";
    public string GitHubUsername => "Ramadan206";
    public string Bio => "3rd-year BIS student at HICMIS, Full-Stack & UI/UX developer, and ECPC coach.";

    // Session 2: strings, if / else
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
            return "Hello visitor, welcome to my page!";

        return $"Hello {visitorName}, welcome to my page!";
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

    //  Session 3: loops, strings, collections 
    public string FizzBuzz(int n)
    {
        List<string> result = new List<string>();

        for (int i = 1; i <= n; i++)
        {
            if (i % 15 == 0)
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
        if (string.IsNullOrEmpty(text))
            return 0;

        int count = 0;
        string vowels = "aeiou";

        foreach (char c in text.ToLower())
        {
            if (vowels.Contains(c))
                count++;
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text))
            return counts;

        List<char> cleanedChars = new List<char>();
        foreach (char c in text.ToLower())
        {
            if (char.IsLetterOrDigit(c))
                cleanedChars.Add(c);
            else if (char.IsWhiteSpace(c))
                cleanedChars.Add(' ');
        }

        string cleanedText = new string(cleanedChars.ToArray());
        string[] words = cleanedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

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
        List<int> evens = new List<int>();

        if (numbers == null)
            return evens;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                evens.Add(number);
        }

        evens.Sort();
        return evens;
    }
}