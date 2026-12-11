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

public class Belal_Kogek : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Belal Ahmed Saad";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "Belal-Kogek";  // your GitHub username, for example "ada-l"
    public string Bio => "Computer Science student interested in backend development, clean architecture, and problem solving";             // one line about you, at most 140 characters

  // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
            return "Hello visitor, welcome to my Class Wall page!";

        return $"Hello {visitorName.Trim()}, welcome to my Class Wall page!";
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
        if (n <= 0)
            return "";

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
        if (string.IsNullOrEmpty(text))
            return 0;

        int count = 0;
        foreach (char c in text.ToLowerInvariant())
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                count++;
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        var result = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text))
            return result;

        var chars = new List<char>(text.Length);
        foreach (char c in text.ToLowerInvariant())
        {
            if (!char.IsPunctuation(c))
                chars.Add(c);
        }

        string cleaned = new string(chars.ToArray());
        string[] words = cleaned.Split((char[])null!, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (result.TryGetValue(word, out int existing))
                result[word] = existing + 1;
            else
                result[word] = 1;
        }

        return result;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        var evens = new List<int>();
        if (numbers == null || numbers.Count == 0)
            return evens;

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
                evens.Add(num);
        }

        evens.Sort();
        return evens;
    }
    }
