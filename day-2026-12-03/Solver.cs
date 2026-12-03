namespace day_2026_12_03;

public static class Solver
{
    public static object Part1(Data data)
    {
        var grid = data.Grid;
        var count = 0;
        
        for (var y = 0; y < grid.Height - 1; y++)
        {
            for (var x = 0; x < grid.Width - 1; x++)
            {
                count += SquaresCount(grid, x, y);
            }
        }
        
        return count;
    }

    public static object Part2(Data data)
    {
        return null!;
    }
    
    private static int SquaresCount(Grid grid, int x, int y)
    {
        if (grid[x, y] != Cell.Tree)
            return 0;
        
        var count = 0;
        
        for (var inc = 1; inc < grid.Width - x && inc < grid.Height - y ; inc++)
        {
            if (grid[x + inc, y] == Cell.Tree && grid[x, y + inc] == Cell.Tree && grid[x + inc, y + inc] == Cell.Tree)
            {
                count += 1;
            }
        }
        
        return count;
    }
}