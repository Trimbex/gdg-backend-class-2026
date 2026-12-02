namespace ClassWall.Core.Students;

public class AnAccount01 : IStudent
{
    public string Name => "Fork Tester";
    public string GitHubUsername => "AnAccount01";
    public string Bio => "Test PR from a fork.";

    public string Greet(string visitorName)
    {
        throw new NotImplementedException();
    }

    public string GradeFor(int score)
    {
        throw new NotImplementedException();
    }

    public string FizzBuzz(int n)
    {
        throw new NotImplementedException();
    }

    public int CountVowels(string text)
    {
        throw new NotImplementedException();
    }

    public Dictionary<string, int> WordCount(string text)
    {
        throw new NotImplementedException();
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        throw new NotImplementedException();
    }
}
