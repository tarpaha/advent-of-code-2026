namespace day_2026_12_05;

public static class Parser
{
    public static Data Parse(string input)
    {
        var elements = input.Split(['[', ']', ' '], StringSplitOptions.RemoveEmptyEntries);
        var buttons = new IButton[elements.Length];
        
        for (var i = 0; i < elements.Length; i++)
        {
            var element = elements[i];
            buttons[i] = element[0] switch
            {
                >= '0' and <= '9' => element.Length switch
                {
                    1 => new Digit(element[0] - '0'),
                    4 => new Replace(element[0] - '0', element[3] - '0'),
                    _ => throw new ArgumentOutOfRangeException()
                },
                '*' => new Multiply(int.Parse(element[1..])),
                '/' => new Divide(int.Parse(element[1..])),
                'o' => new Oct(),
                'b' => new Backspace(),
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        
        return new Data(buttons);
    }
}