namespace day_2026_12_01.tests;

public class SolverTests
{
    private const string Input = """
                           57
                           57
                           55
                           57
                           76
                           78
                           57
                           45
                           43
                           78
                           43
                           76
                           43
                           78
                           57
                           45
                           57
                           76
                           43
                           43
                           76
                           """;

    [Test]
    public void Part1()
    {
        Assert.That(Solver.Part1(Parser.Parse(Input)), Is.EqualTo(186276));
    }
    
    [Test]
    public void Part2()
    {
        Assert.That(Solver.Part2(Parser.Parse(Input)), Is.EqualTo(193050));
    }
}