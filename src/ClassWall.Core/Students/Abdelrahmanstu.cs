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

public class Abdelrahmanstu : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Abdelrahman Khaled Gaber";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "abdelrahmanstu";  // your GitHub username, for example "ada-l"
    public string Bio => "Computer Science and Engineering student at BHI 47, passionate about backend development and software engineering.";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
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

    // ---- Session 3: loops, strings, collections -----------------------------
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
            {
                count++;
            }
        }

        return count;
    }
    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> words = new Dictionary<string, int>();

        string cleanedText = "";

        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
            {
                cleanedText += c;
            }
        }

        string[] parts = cleanedText.Split(
            (char[])null,
            StringSplitOptions.RemoveEmptyEntries
        );

        foreach (string word in parts)
        {
            if (words.ContainsKey(word))
                words[word]++;
            else
                words[word] = 1;
        }

        return words;
    }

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
