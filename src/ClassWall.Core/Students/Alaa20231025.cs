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

public class Alaa20231025 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Alaa Fathy";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "Alaa20231025";  // your GitHub username, for example "ada-l"
    public string Bio => "I am a Last year students that love to learn new things that break the boring";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        return "Hello " + visitorName + ", welcome to my page!";
    }

    public string GradeFor(int score)
    {
         if (score < 0 || score > 100)
            return "Invalid";

        if (score >= 90)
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
        string vowels = "aeiouAEIOU";

        foreach (char c in text)
        {
            if (vowels.Contains(c))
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

    foreach (char c in text.ToLower())
    {
        if (char.IsLetterOrDigit(c))
            cleaned += c;
        else
            cleaned += ' ';
    }

    string[] words = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    foreach (string word in words)
    {
        if (counts.ContainsKey(word))
            counts[word]++;
        else
            counts[word] = 1;
    }

    return counts;
}

    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();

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
