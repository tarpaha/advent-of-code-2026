namespace day_2026_12_03;

public static class Solver
{
    public static object Part1(Data data) => CalculateSquaresCount(data.Grid, SquaresCount);
    public static object Part2(Data data) => CalculateSquaresCount(data.Grid, RotatedSquaresCount);

    private static int CalculateSquaresCount(Grid grid, Func<Grid, int, int, int> calculatorFunc)
    {
        var count = 0;
        
        for (var y = 0; y < grid.Height - 1; y++)
        {
            for (var x = 0; x < grid.Width - 1; x++)
            {
                count += calculatorFunc(grid, x, y);
            }
        }
        
        return count;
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
    
    private static int RotatedSquaresCount(Grid grid, int x, int y)
    {
        if (grid[x, y] != Cell.Tree)
            return 0;
        
        var count = 0;

        for (var incY = 0; incY < grid.Height - y; incY++)
        {
            for (var incX = 1; incX < grid.Width - x; incX++)
            {
                var p1X = x + incX;
                var p1Y = y + incY;
                if (!IsTree(grid, p1X, p1Y))
                    continue;
                
                var p2X = p1X - incY;
                var p2Y = p1Y + incX;
                if (!IsTree(grid, p2X, p2Y))
                    continue;
                
                var p3X = p2X - incX;
                var p3Y = p2Y - incY;
                if (!IsTree(grid, p3X, p3Y))
                    continue;
                
                count += 1;
            }
        }
        
        return count;
    }

    private static bool IsTree(Grid grid, int x, int y)
    {
        if (x < 0 || x >= grid.Width)
            return false;
        if (y < 0 || y >= grid.Height)
            return false;
        return grid[x, y] == Cell.Tree;
    }

}