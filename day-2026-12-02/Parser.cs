namespace day_2026_12_02;

public static class Parser
{
    public static Data Parse(string input)
    {
        return new Data([.. input.Select(c => c.ToColor())]);
    }
    
    private const string ColorChars = "roygbv";

    private static Color ToColor(this char ch)
    {
        var index = ColorChars.IndexOf(ch);
        return index >= 0
            ? (Color)index
            : throw new ArgumentOutOfRangeException(nameof(ch), ch, null);
    }

    public static char ToChar(this Color color) => ColorChars[(int)color];
}