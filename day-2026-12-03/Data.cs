namespace day_2026_12_03;

public enum Cell
{
    Ground,
    Tree
}

public class Grid
{
    private readonly Cell[,] _cells;

    public int Width => _cells.GetLength(0);
    public int Height => _cells.GetLength(1);
    public Cell this[int x, int y] => _cells[x, y];
    
    public Grid(Cell[,] cells)
    {
        _cells = (Cell[,])cells.Clone();
    }
}

public record Data(Grid Grid); 