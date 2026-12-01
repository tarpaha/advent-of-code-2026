namespace day_2026_12_01.tests;

public class ParserTests
{
    [Test]
    public void Parser_Works_Correctly()
    {
        Assert.That(Parser.Parse(@"
76
78
57").IDs, Is.EquivalentTo( [76, 78, 57]));
    }
}