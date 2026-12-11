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

public class SeifTdec : IStudent
{
    // ---- Profile (lab) ------------------------------------------------------
    public string Name => "Seif Eldeen";            // your display name, for example "Ada Lovelace"
    public string GitHubUsername => "SeifTdec";  // your GitHub username, for example "ada-l"
    public string Bio => "CS Student and such";             // one line about you, at most 140 characters

    // ---- Session 2: strings, if / else --------------------------------------
    public string Greet(string visitorName) {
        if (string.IsNullOrWhiteSpace(visitorName)) {
            return "Hello visitor, welcome to my Class Wall page!";
        }return $"Hello {visitorName.Trim()}, welcome to my Class Wall page!";
    }

    public string GradeFor(int score){
        if (score < 0 || score > 100) return "Invalid";
        else if (score >= 90) return "A";
        else if (score >= 80) return "B";
        else if (score >= 70) return "C";
        else if (score >= 50) return "D";
        return "F";
    }

    public string FizzBuzz(int n) {
        if (n < 1)
            return string.Empty;
        var res = new List<string>(n);
        for (int i = 1; i <= n; i++) {
            if (i % 15 == 0) res.Add("FizzBuzz");
            else if (i % 3 == 0) res.Add("Fizz");
            else if (i % 5 == 0) res.Add("Buzz");
            else res.Add(i.ToString());
        }

        return string.Join(", ", res);
    }

    public int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text)){
            return 0;
        }
        int count = 0;
        foreach (char c in text){
            char lower = char.ToLowerInvariant(c);
            if (lower == 'a' || lower == 'u'||lower == 'e' || lower == 'i' || lower == 'o'){
                count++;
            }
        }
        return count;
    }

    public Dictionary<string, int> WordCount(string text){
        Dictionary<string, int> counts = new Dictionary<string, int>();
        if (string.IsNullOrWhiteSpace(text)){
            return counts;
        }
        System.Text.StringBuilder Cl = new System.Text.StringBuilder(text.Length);

        foreach (char c in text){
            if (!char.IsPunctuation(c))
            {
                Cl.Append(char.ToLowerInvariant(c));
            }
        }
        string[] words = Cl.ToString().Split((char[])null!, StringSplitOptions.RemoveEmptyEntries);
        foreach (string w in words){
            if (counts.TryGetValue(w, out int current)) counts[w] = current + 1;
            else counts[w] = 1;
        }
        return counts;
    }
    public List<int> EvenSorted(List<int> numbers){
        List<int> Ev = new List<int>();
        if (numbers == null || numbers.Count == 0){
            return Ev;
        }
        foreach (int number in numbers){
            if (number % 2 == 0){
                Ev.Add(number);
            }
        }
        Ev.Sort();
        return Ev;
    }
}
