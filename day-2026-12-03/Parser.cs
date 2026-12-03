namespace day_2026_12_03;

public static class Parser
{
    public static Data Parse(string input)
    {
        var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        var cells = new Cell[lines[0].Length, lines.Length];
        for (var y = 0; y < cells.GetLength(1); y++)
        {
            var line = lines[y];
            for (var x = 0; x < cells.GetLength(0); x++)
            {
                cells[x, y] = line[x] switch
                {
                    '.' => Cell.Ground,
                    '#' => Cell.Tree,
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
        }
        return new Data(new Grid(cells));
    }
}