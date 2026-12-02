namespace day_2026_12_02.tests;

public class ParserTests
{
    [Test]
    public void Parser_Works_Correctly()
    {
        const string input = "obbvbroygbvroygbvr";
        Assert.That(
            string.Concat(Parser.Parse(input).Colors.Select(c => c.ToChar())),
            Is.EqualTo(input));
    }
}