namespace day_2026_12_02;

public static class Solver
{
    public static object Part1(Data data)
    {
        var distance = 0;
        var current = Color.Red;
        foreach (var color in data.Colors)
        {
            distance += Distance(current, color);
            current = color;
        }
        return distance;
    }

    public static object Part2(Data data)
    {
        var colorsCounts = data.Colors.CountBy(color => color).ToDictionary();

        var distance = 0;
        var current = Color.Red;
        
        while(colorsCounts.Count > 0)
        {
            var longestDistanceColor = colorsCounts.Keys.MaxBy(color => Distance(current, color));
            var longestDistanceColorCount = colorsCounts[longestDistanceColor];
            
            distance += Distance(current, longestDistanceColor);
            if(longestDistanceColorCount > 1)
                distance += 6 * (longestDistanceColorCount - 1);
            
            colorsCounts.Remove(longestDistanceColor);
            current = longestDistanceColor;
        }
        
        return distance;
    }

    private static int Distance(Color c1, Color c2)
    {
        var d = c2 - c1;
        return d > 0 ? d : 6 + d;
    }
}