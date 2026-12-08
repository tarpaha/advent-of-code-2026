namespace day_2026_12_04.tests;

public class SolverTests
{
    private const string Input = @"";

    [TestCase("rgbrgbrgbr", 3)]
    [TestCase("?rv", 2)]
    [TestCase("o??v???y", 5)]
    [TestCase("??bg?v??", 4)]
    [TestCase("??b?????", 1)]
    [TestCase("???", 1)]
    public void Part1(string input, int expected)
    {
        Assert.That(Solver.Part1(Parser.Parse(input)), Is.EqualTo(expected));
    }
    
    [Test]
    public void Part2()
    {
        Assert.That(Solver.Part2(Parser.Parse(Input)), Is.Null);
    }
}