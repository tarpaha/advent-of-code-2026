namespace day_2026_12_04;

public static class Parser
{
    public static Data Parse(string input)
    {
        return new Data(input.Split(Environment.NewLine,  StringSplitOptions.RemoveEmptyEntries));
    }
}