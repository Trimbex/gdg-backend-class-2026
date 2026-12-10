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

public class Amr10w : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Amr Wahidi";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "amr10w";  // your GitHub username, for example "ada-l"
    public string Bio => "Hello World";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        // Hint: return a friendly sentence that uses visitorName, for example with $"Hello {visitorName}!"
        return $"Hello {visitorName}!";
    }

    public string GradeFor(int score)
    {
        // Hint: if / else if from the top: below 0 or above 100 is "Invalid", 90 and up is "A", ... (see IStudent.cs)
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
        else
        {
            return "F";
        }
        
    }

    // ---- Session 3: loops, strings, collections -----------------------------
    public string FizzBuzz(int n)
    {
        // Hint: loop from 1 to n, add each item to a List<string>, then string.Join(", ", list)
        List<string> items = new List<string>();
        for(int i=1 ;i<=n;i++)
        {
            if(i%3==0 && i%5==0) items.Add("FizzBuzz");
            else if(i%3==0) items.Add("Fizz");
            else if(i%5==0) items.Add("Buzz");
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
        List<char> vowels = new List<char>(){'a','e','i','o','u'};
        int count=0;
        foreach(char c in text.ToLower())
        {
            if(vowels.Contains(c))
                count++;
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        if (text == null)
        {
            return counts;
        }

        List<char> cleanedCharacters = new List<char>();
        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
            {
                cleanedCharacters.Add(c);
            }
        }

        string cleanedText = new string(cleanedCharacters.ToArray()).ToLowerInvariant();
        string[] words = cleanedText.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (word.Length == 0)
            {
                continue;
            }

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
        List<int> evenNumbers = new List<int>();

        if (numbers == null)
        {
            return evenNumbers;
        }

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
