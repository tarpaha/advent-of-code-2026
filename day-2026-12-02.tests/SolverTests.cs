namespace day_2026_12_02.tests;

public class SolverTests
{
    [TestCase("obbvb",  16)]
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void Part1(string input, int distance)
    {
        Assert.That(Solver.Part1(Parser.Parse(input)), Is.EqualTo(distance));
    }
    
    [TestCase("rybryb",  32)]
    [TestCase("vrvbvg",  33)]
    [TestCase("groovyyoyo",  55)]
    [TestCase("roygbvroygbvroygbv",  103)]
    public void Part2(string input, int distance)
    {
        Assert.That(Solver.Part2(Parser.Parse(input)), Is.EqualTo(distance));
    }
}