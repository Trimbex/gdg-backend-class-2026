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

public class Basmallaelbayoumi : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "basmalla elbayoumi";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "Basmallaelbayoumi";  // your GitHub username, for example "ada-l"
    public string Bio => "BIS student at Port Said University , Exploring C# , .NET backend development.";             // one line about you, at most 140 characters

    public string Greet(string visitorName)
    {
        return $"Hello {visitorName}! Welcome to my Class Wall page.";
    }
    

    public string GradeFor(int score)
    {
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
        if (n <= 0) return "";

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
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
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
        // Hint: remove punctuation, ToLower(), Split(' ', StringSplitOptions.RemoveEmptyEntries), then count in a Dictionary
       var wordCounts = new Dictionary<string, int>();
        string cleaned = "";
        foreach (char c in text.ToLower())
        {
            if (!char.IsPunctuation(c))
                cleaned += c;
        }
        var words = cleaned.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        foreach (var word in words)
        {
            if (wordCounts.ContainsKey(word))
                wordCounts[word]++;
            else
                wordCounts[word] = 1;
        }

        return wordCounts;

    }

    public List<int> EvenSorted(List<int> numbers)
    {
        // Hint: make a new List<int>, foreach number add it if n % 2 == 0, then call .Sort() on your new list
        var result = new List<int>();

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
                result.Add(num);
        }

        result.Sort();
        return result;
    }
    
}

   
  

  
