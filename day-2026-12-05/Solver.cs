namespace day_2026_12_05;

public static class Solver
{
    public static object Part1(Data data)
    {
        return SolveWithPressCount(data.Buttons, 3);
    }

    public static object Part2(Data data)
    {
        return SolveWithMaxNumberLimit(data.Buttons, 9999);
    }
    
    private static int SolveWithPressCount(IButton[] buttons, int pressCount)
    {
        var checkedNumbers = new HashSet<int>();

        var numbersToCheck = new List<int>();
        numbersToCheck.Add(0);

        for (var i = 0; i < pressCount; i++)
        {
            var newNumberToCheck = new List<int>();
            foreach (var numberToCheck in numbersToCheck)
            {
                checkedNumbers.Add(numberToCheck);
                foreach (var button in buttons)
                {
                    var newNumber = button.Press(numberToCheck);
                    if (!checkedNumbers.Contains(newNumber))
                        newNumberToCheck.Add(newNumber);
                }
            }
            numbersToCheck = newNumberToCheck;
        }

        foreach (var number in numbersToCheck)
            checkedNumbers.Add(number);
        
        return checkedNumbers.Sum();
    }

    private static int SolveWithMaxNumberLimit(IButton[] buttons, int maxNumber)
    {
        var checkedNumbers = new HashSet<int>();

        var numbersToCheck = new List<int>();
        numbersToCheck.Add(0);

        while (numbersToCheck.Count > 0)
        {
            var newNumberToCheck = new List<int>();
            foreach (var numberToCheck in numbersToCheck)
            {
                checkedNumbers.Add(numberToCheck);
                foreach (var button in buttons)
                {
                    var newNumber = button.Press(numberToCheck);
                    if(newNumber > maxNumber)
                        continue;
                    if (!checkedNumbers.Contains(newNumber))
                        newNumberToCheck.Add(newNumber);
                }
            }
            numbersToCheck = newNumberToCheck;
        }
        
        return checkedNumbers.Sum();
    }
}