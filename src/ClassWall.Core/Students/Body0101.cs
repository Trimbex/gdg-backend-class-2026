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
using System;
using System.Collections.Generic;
using System.Linq;
namespace ClassWall.Core.Students;
public class Body0101 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Abdelrahman Saber Dawood"; // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "body0101";  // your GitHub username, for example "ada-l"
    public string Bio => "Learning C# and building things on ClassWall!";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello there, welcome to my page!";
        }

        return $"Hello {visitorName.Trim()}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
        if (score < 0 || score > 100) return "Invalid";
        if (score >= 90) return "A";
        if (score >= 80) return "B";
        if (score >= 70) return "C";
        if (score >= 50) return "D";
        return "F";
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        if (n <= 0)
        {
            return string.Empty;
        }

        var items = new List<string>(n);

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
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        int count = 0;
        foreach (char c in text)
        {
            char lower = char.ToLowerInvariant(c);
            if (lower is 'a' or 'e' or 'i' or 'o' or 'u')
            {
                count++;
            }
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
        var counts = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text))
        {
            return counts;
        }

        string cleaned = new string(text.Where(c => !char.IsPunctuation(c)).ToArray());

        string[] words = cleaned.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        foreach (string rawWord in words)
        {
            string word = rawWord.ToLowerInvariant();
            if (word.Length == 0)
            {
                continue;
            }

            if (counts.TryGetValue(word, out int current))
            {
                counts[word] = current + 1;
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
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        if (numbers == null || numbers.Count == 0)
        {
            return new List<int>();
        }

        return numbers
            .Where(n => n % 2 == 0)
            .OrderBy(n => n)
            .ToList();
    }
}