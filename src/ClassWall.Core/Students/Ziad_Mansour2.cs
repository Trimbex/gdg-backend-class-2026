using System;
using System.Collections.Generic;
using System.Text;

namespace ClassWall.Core.Students;

public class Ziad_Mansour2 : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Ziad Mansour";
    public string GitHubUsername => "Ziad-Mansour2";
    public string Bio => "IT student at Assiut University | C#, .NET backend & competitive programming.";

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello visitor! Welcome to my page.";
        }
        return $"Hello {visitorName}, welcome to my page!";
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
        if (string.IsNullOrEmpty(text)) return 0;

        int count = 0;
        string vowels = "aeiou";
        foreach (char c in text.ToLower())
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
        Dictionary<string, int> counts = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text)) return counts;

        StringBuilder cleaned = new StringBuilder();
        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
            {
                cleaned.Append(char.ToLower(c));
            }
        }

        string[] words = cleaned.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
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
        List<int> evens = new List<int>();
        if (numbers == null) return evens;

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                evens.Add(num);
            }
        }

        evens.Sort();
        return evens;
    }
}