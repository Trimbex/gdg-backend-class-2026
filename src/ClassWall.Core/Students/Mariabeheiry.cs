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

public class Mariabeheiry : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Maria Alaa Beheiry";
    public string GitHubUsername => "mariabeheiry";
    public string Bio => "Backend development student interested in building practical software and learning from open source.";

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello, stranger! Welcome to my page.";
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

        return "F";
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
        foreach (char character in text)
        {
            if ("aeiou".Contains(char.ToLowerInvariant(character)))
            {
                count++;
            }
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        var counts = new Dictionary<string, int>();
        string cleaned = "";
        foreach (char character in text.ToLowerInvariant())
        {
            if (!char.IsPunctuation(character))
            {
                cleaned += character;
            }
        }

        string[] words = cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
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
        var evenNumbers = new List<int>();
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                evenNumbers.Add(number);
            }
        }

        evenNumbers.Sort();
        return evenNumbers;
    }
}
