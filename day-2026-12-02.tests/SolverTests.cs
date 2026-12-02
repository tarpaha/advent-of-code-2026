namespace day_2026_12_02.tests;

public class SolverTests
{
    private const string Input = @"";

    [Test]
    public void Part1()
    {
        Assert.That(Solver.Part1(Parser.Parse(Input)), Is.Null);
    }
    
    [Test]
    public void Part2()
    {
        Assert.That(Solver.Part2(Parser.Parse(Input)), Is.Null);
    }
}