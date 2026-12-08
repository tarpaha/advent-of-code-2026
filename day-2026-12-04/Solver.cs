namespace day_2026_12_04;

public static class Solver
{
    public static object Part1(Data data)
    {
        var count = 0;
        foreach (var barcode in data.Barcodes)
        {
            count += GetInstructionsCount(barcode);
        }
        return count;
    }

    public static object Part2(Data data)
    {
        return null!;
    }

    private static int GetInstructionsCount(string barcode)
    {
        var instructionsCount = 1;
        
        for (; instructionsCount <= barcode.Length; instructionsCount++)
        {
            var instructions = Enumerable.Repeat('?', instructionsCount).ToArray();

            var barcodePosition = 0;
            var instructionPosition = 0;
            
            while (barcodePosition < barcode.Length)
            {
                if (instructions[instructionPosition] == '?')
                {
                    instructions[instructionPosition] = barcode[barcodePosition];
                }

                if (barcode[barcodePosition] != '?' && barcode[barcodePosition] != instructions[instructionPosition])
                    break;

                barcodePosition += 1;
                instructionPosition = (instructionPosition + 1) % instructions.Length;
            }

            if (barcodePosition == barcode.Length)
                break;
        }
        
        return instructionsCount;
    }
}