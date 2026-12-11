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
using System.Linq;

namespace ClassWall.Core.Students;

public class mohamed10gamal10 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Mohamed gamal mahmoud";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "mohamed10gamal10";  // your GitHub username, for example "ada-l"
    public string Bio => "I am software engineer backend by Java,javascript,C#,python,Golang";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        return $"Hello {visitorName}, welcome to my page!";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
        return score switch
        {
            < 0 or > 100 => "Invalid",
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 50 => "D",
            _ => "F"
        };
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
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        return text.ToLower().Count(c => "aeiou".Contains(c));
    }


public Dictionary<string, int> WordCount(string text)
{
    return text.ToLower()
        .Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
        .SelectMany(word => word.Split(
            new[] { '.', ',', '!', '?', ';', ':', '-', '_', '(', ')', '[', ']', '{', '}', '"', '\'' },
            StringSplitOptions.RemoveEmptyEntries))
        .GroupBy(word => word)
        .ToDictionary(group => group.Key, group => group.Count());
}
    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        List<int> evenNumbers = new List<int>();

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                evenNumbers.Add(number);
        }

        evenNumbers.Sort();
        return evenNumbers;
    }
}
