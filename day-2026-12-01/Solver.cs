namespace day_2026_12_01;

public static class Solver
{
    public static object Part1(Data data)
    {
        var frequencies = new SortedDictionary<int, int>();
        
        foreach (var id in data.IDs)
            frequencies[id] = frequencies.GetValueOrDefault(id) + 1;
        
        return frequencies
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate((a, b) => a * b);
    }

    public static object Part2(Data data)
    {
        return null!;
    }
}