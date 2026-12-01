namespace day_2026_12_01;

public static class Solver
{
    public static object Part1(Data data) => Solve(data, true);
    public static object Part2(Data data) => Solve(data, false);

    private static int Solve(Data data, bool descending)
    {
        var frequencies = data.IDs.CountBy(id => id);
        
        var sorted = descending
            ? frequencies.OrderByDescending(grp => grp.Value)
            : frequencies.OrderBy(grp => grp.Value);

        return sorted
            .Take(3)
            .Select(grp => grp.Key)
            .Aggregate((a, b) => a * b);
    }
}