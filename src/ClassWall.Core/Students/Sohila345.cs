// ============================================================================
//  YOUR FILE. Copy this file, do not edit the template itself.
//
//  1. Copy it to  Students/<YourGitHubUsername>.cs   (capital first letter, hyphen -> underscore)
//       example: username "ada-l"  ->  Students/Ada_l.cs   (digit first? put a U in front: U9lives.cs)
//  2. Change the class name below from  _Template  to the same name as your file (without .cs).
//       SKIP THIS AND THE BUILD FAILS ("already contains a definition for '_Template'").
//  3. Fill in Name, GitHubUsername and Bio (that is the first part of the lab).
//  4. At home: replace every "throw new NotImplementedException();" with real code.
//
//  Already imported for you: System, System.Collections.Generic.
//  Not allowed: files, network, Console, threads, "while (true)" (CI will reject your PR).
//  Classes whose name starts with "_" are ignored by the wall and by the tests: that is why
//  this template does not appear on the wall.
// ============================================================================

namespace ClassWall.Core.Students;

public class Sohila345 : IStudent
{
    // Profile
    public string Name => "Sohila Hatem";
    public string GitHubUsername => "sohila345";
    public string Bio => "Backend developer interested in .NET and web development.";

    // Function 1: Greet
    public string Greet(string visitorName)
    {
        return $"Hello {visitorName}, welcome to my page!";
    }

    // Function 2: GradeFor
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

    // Function 3: FizzBuzz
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

    // Function 4: CountVowels
    public int CountVowels(string text)
    {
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

    // Function 5: WordCount
    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> words = new Dictionary<string, int>();

        string cleanText = "";

        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleanText += c;
            }
        }

        string[] parts = cleanText.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in parts)
        {
            if (words.ContainsKey(word))
            {
                words[word]++;
            }
            else
            {
                words.Add(word, 1);
            }
        }

        return words;
    }

    // Function 6: EvenSorted
    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> result = new List<int>();

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                result.Add(number);
            }
        }

        result.Sort();

        return result;
    }
}

