namespace day_2026_12_02.tests;

public class SolverTests
{
    private const string Input = @"obbvb";

    [TestCase("obbvb",  16)]
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void Part1(string input, int distance)
    {
        Assert.That(Solver.Part1(Parser.Parse(input)), Is.EqualTo(distance));
    }
    
    [Test]
    public void Part2()
    {
        Assert.That(Solver.Part2(Parser.Parse(Input)), Is.Null);
    }
}