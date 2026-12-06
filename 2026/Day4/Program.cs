// Advent of Code challenge: https://adventofcode.com/2026/day/4

Console.WriteLine("AoC - Day 4\n\n");

const char wildcard = '?';

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var barcodes = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .ToList();

    var part1 = barcodes.Select(FindFewestNumberOfInstructions).Sum();
    Console.WriteLine($"Part 1: {part1}");
    
    var part2 = FindFewestNumberOfInstructions(string.Join("", barcodes));
    Console.WriteLine($"Part 2: {part2}\n");
}

return;

static int FindFewestNumberOfInstructions(string barcode)
{
    for (var i = 1; i < barcode.Length; i++)
    {
        if (IsValidPatternLength(barcode, i))
        {
            return i;
        }
    }

    return barcode.Length;
}

static bool IsValidPatternLength(string barcode, int patternLength)
{
    for (var i = 0; i < patternLength; i++)
    {
        var color = wildcard;
        
        for (var j = i; j < barcode.Length; j += patternLength)
        {
            if (color == barcode[j] || barcode[j] == wildcard)
            {
                continue;
            }

            if (color != wildcard)
            {
                return false;
            }
            
            color = barcode[j];
        }
    }

    return true;
}
