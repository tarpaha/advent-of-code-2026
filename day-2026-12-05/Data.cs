namespace day_2026_12_05;

public interface IButton
{
    int Press(int screenValue);
}

public record Digit(int Number) : IButton
{
    public int Press(int screenValue)
    {
        return screenValue * 10 + Number;
    }
}

public record Multiply(int Number) : IButton
{
    public int Press(int screenValue)
    {
        return screenValue * Number;
    }
}

public record Divide(int Number) : IButton
{
    public int Press(int screenValue)
    {
        return screenValue / Number;
    }
}

public record Replace(int From, int To) : IButton
{
    public int Press(int screenValue)
    {
        var result = 0;
        var multiplier = 1;

        do
        {
            var digit = screenValue % 10;

            result += (digit == From ? To : digit) * multiplier;

            screenValue /= 10;
            multiplier *= 10;
        } while (screenValue > 0);
        
        return result;
    }
}

public record Oct : IButton
{
    public int Press(int screenValue)
    {
        var result = 0;
        var multiplier = 1;

        while (screenValue > 0)
        {
            result += (screenValue % 8) * multiplier;
            screenValue /= 8;
            multiplier *= 10;
        }

        return result;
    }
}

public record Backspace : IButton
{
    public int Press(int screenValue)
    {
        return screenValue / 10;
    }
}

public record Data(IButton[] Buttons);