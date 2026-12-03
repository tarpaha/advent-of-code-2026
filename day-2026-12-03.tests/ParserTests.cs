using System.Text;

namespace day_2026_12_03.tests;

public class ParserTests
{
    [TestCase("""
              #...#
              ..#..
              """)]
    [Test]
    public void Parser_Works_Correctly(string input)
    {
        var grid = Parser.Parse(input).Grid;
        
        var reconstructed = new StringBuilder();
        for (var y = 0; y < grid.Height; y++)
        {
            var line = new StringBuilder();
            for (var x = 0; x < grid.Width; x++)
            {
                line.Append(grid[x, y] switch
                {
                    Cell.Ground => ".",
                    Cell.Tree   => "#",
                    _ => throw new ArgumentOutOfRangeException()
                });
            }
            reconstructed.Append(line);
            reconstructed.AppendLine();
        }
        Assert.That(reconstructed.ToString().ReplaceLineEndings(""), Is.EqualTo(input.ReplaceLineEndings("")));
    }
}