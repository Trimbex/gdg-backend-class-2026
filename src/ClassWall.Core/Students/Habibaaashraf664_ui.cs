
namespace ClassWall.Core.Students;

public class Habibaaashraf664_ui : IStudent
{
    // Profile
    public string Name => "Habiba Radwan";

    public string GitHubUsername => "habibaaashraf664-ui";

    public string Bio => "Computer and Information student interested in Backend Development and C#.";

    // Session 2: Strings and if / else
    public string Greet(string visitorName)
    {
        if (string.IsNullOrEmpty(visitorName))
            return "Hello! Welcome to my profile.";

        return $"Hello {visitorName}! Welcome to my profile.";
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

    // Session 3: Loops, strings and collections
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

    // Count vowels
    public int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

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

    // Count words
    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> words = new Dictionary<string, int>();

        if (string.IsNullOrEmpty(text))
            return words;

        string cleanedText = "";

        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleanedText += c;
            }
        }

        string[] allWords = cleanedText.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in allWords)
        {
            if (words.ContainsKey(word))
                words[word]++;
            else
                words.Add(word, 1);
        }

        return words;
    }

    // Return even numbers in ascending order
    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();

        if (numbers == null)
            return evenNumbers;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                evenNumbers.Add(n);
            }
        }

        evenNumbers.Sort();

        return evenNumbers;
    }
}
