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
using System.Diagnostics.Metrics;
using System.Linq;

namespace ClassWall.Core.Students;

public class Aya_alrefaey : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Aya Al-Azab Al-Refaey";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "aya-alrefaey";  // your GitHub username, for example "ada-l"
    public string Bio => "CS student and .NET backend engineer";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            visitorName = "there";
        }
        return $"Hey {visitorName}! Welcome to my page.";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
        if (score <= 100 && score >= 90)
            return "A";
        else if (score < 90 && score >= 80)
            return "B";
        else if (score < 80 && score >= 70)
            return "C";
        else if (score < 70 && score >= 50)
            return "D";
        else if (score < 50 && score >= 0)
            return "F";
        else
            return "Invalid";
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        if (n <= 0)
            return "";
        var all = new List<string>();
        for(int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
                all.Add("FizzBuzz");
            else if (i % 3 == 0)
                all.Add("Fizz");
            else if (i % 5 == 0)
                all.Add("Buzz");
            else
                all.Add(i.ToString());
        }
        return string.Join(", ", all);

    }

    public int CountVowels(string text)
    {
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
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
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
        var count = new Dictionary<string, int>();
        string noPunc = "";
        foreach (char c in text.ToLower()){
            if (!char.IsPunctuation(c)){
                noPunc+= c;
            }
        }
        string[] words = noPunc.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string word in words)
        {
            if (count.ContainsKey(word)){
                count[word]++;
            }
            else {
                count[word] = 1;
            }
        }
        return count;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        var evens = new List<int>();
        foreach (int n in numbers) {
            if (n % 2 == 0){
                evens.Add(n);
            }
        }
        evens.Sort();
        return evens;
    }
}
