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

public class Salma_Mostafa_ss : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Salma Mustafa Elsaid";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "Salma-Mostafa-ss";  // your GitHub username, for example "ada-l"
    public string Bio => "CS student interested in embedded systems, robotics, and IOT";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        return $"Hello, {visitorName}";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100) return "Invalid";
        else if (score >= 90 && score <= 100)  return "A"; 
        else if (score >= 80 && score <= 89)  return "B";
        else if (score >= 70 && score <= 79)  return "C"; 
        else if (score >= 50 && score <= 69)  return "D";
        else return "F";
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        List<string> result = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                result.Add("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                result.Add("Fizz");
            }
            else if (i % 5 == 0)
            {
                result.Add("Buzz");
            }
            else
            {
                result.Add(i.ToString());
            }
        }
        return string.Join(", ", result);
    }

    public int CountVowels(string text)
    {
        // Hint: foreach (char c in text.ToLower()) and check whether "aeiou" contains c
        int count = 0;
        string lowerText = text.ToLower();
        foreach (char c in lowerText)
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
        Dictionary<string, int> wordCount = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text))
        {
            return wordCount;
        }
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))
            {
                sb.Append(c);
            }
        }
        char[] separators = new char[] { ' ', '\t', '\r', '\n' };
        string[] words = sb.ToString().Split(separators, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();
            if (wordCount.ContainsKey(lowerWord))
            {
                wordCount[lowerWord]++;
            }
            else
            {
                wordCount[lowerWord] = 1;
            }
        }
        return wordCount;
    }
    

    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();
        if (numbers == null || numbers.Count == 0)
        {
            return evenNumbers;
        }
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
