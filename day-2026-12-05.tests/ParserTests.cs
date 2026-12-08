namespace day_2026_12_05.tests;

public class ParserTests
{
    [Test]
    public void Parser_Works_Correctly()
    {
        Assert.That(
            Parser.Parse("[9] [*9] [/2] [1->9] [oct] [bksp]").Buttons,
            Is.EquivalentTo(new IButton[] { new Digit(9), new Multiply(9), new Divide(2), new Replace(1, 9), new Oct(), new Backspace() }));
    }
}