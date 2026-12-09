namespace day_2026_12_05.tests;

public class SolverTests
{
    private const string Input = @"[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Test]
    public void Part1()
    {
        Assert.That(Solver.Part1(Parser.Parse(Input)), Is.EqualTo(4268));
    }
    
    [Test]
    public void Part2()
    {
        Assert.That(Solver.Part2(Parser.Parse(Input)), Is.EqualTo(35332647));
    }

    [TestCase(0, "[1]", 1)]
    [TestCase(1, "[2]", 12)]
    [TestCase(0, "[3][3]", 33)]
    [TestCase(0, "[*11]", 0)]
    [TestCase(123, "[*11]", 1353)]
    [TestCase(118, "[/7]", 16)]
    [TestCase(118, "[/7][/7]", 2)]
    [TestCase(101, "[1->8]", 808)]
    [TestCase(0, "[0->8]", 8)]
    [TestCase(123, "[oct]", 173)]
    [TestCase(123, "[oct][oct]", 255)]
    [TestCase(26, "[bksp]", 2)]
    [TestCase(26, "[bksp][bksp]", 0)]
    [TestCase(26, "[bksp][bksp][bksp]", 0)]
    [TestCase(0, "[9][oct][bksp]", 1)]
    [TestCase(0, "[9][/2][/2]", 2)]
    [TestCase(0, "[9][/2]", 4)]
    [TestCase(0, "[9][oct][/2]", 5)]
    [TestCase(0, "[9][*9][bksp]", 8)]
    [TestCase(0, "[9]", 9)]
    [TestCase(0, "[9][oct]", 11)]
    [TestCase(0, "[9][oct][oct]", 13)]
    [TestCase(0, "[9][/2][*9]", 36)]
    [TestCase(0, "[9][*9][/2]", 40)]
    [TestCase(0, "[9][9][/2]", 49)]
    [TestCase(0, "[9][*9]", 81)]
    [TestCase(0, "[9][*9][1->9]", 89)]
    [TestCase(0, "[9][9]", 99)]
    [TestCase(0, "[9][oct][9]", 119)]
    [TestCase(0, "[9][*9][oct]", 121)]
    [TestCase(0, "[9][9][oct]", 143)]
    [TestCase(0, "[9][*9][*9]", 729)]
    [TestCase(0, "[9][*9][9]", 819)]
    [TestCase(0, "[9][9][*9]", 891)]
    [TestCase(0, "[9][9][9]", 999)]
    public void Button_Works_Correctly(int screen, string input, int expected)
    {
        screen = Parser.Parse(input).Buttons.Aggregate(screen, (current, button) => button.Press(current));
        Assert.That(screen, Is.EqualTo(expected));
    }
}