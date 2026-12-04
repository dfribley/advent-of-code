// Advent of Code challenge: https://adventofcode.com/2026/day/4

Console.WriteLine("AoC - Day 4\n\n");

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

    var part1 = barcodes.Select(GetMinInstructions).Sum();
    Console.WriteLine($"Part 1: {part1}");
    
    // lol brute force will not work
    
    // var longBarCode = string.Join("", barcodes);
    // var part2 = GetMinInstructions(longBarCode);
    // Console.WriteLine($"Part 2: {part2}\n");
}

return;

static int GetMinInstructions(string barcode)
{
    var options = "roygbv";
    var queue = new Queue<string>();

    if (barcode[0] != '?')
    {
        queue.Enqueue(barcode[0].ToString());
    }
    else
    {
        foreach (var option in options)
        {
            queue.Enqueue(option.ToString());
        }
    }
    
    while (queue.Count > 0)
    {
        var current = queue.Dequeue();

        if (IsValidPattern(barcode, current))
        {
            return current.Length;
        }

        if (current.Length > barcode.Length)
        {
            continue;
        }
        
        if (barcode[current.Length] != '?')
        {
            queue.Enqueue(current + barcode[current.Length]);
            continue;
        }
        
        foreach (var option in options)
        {
            queue.Enqueue(current + option);
        }
    }

    throw new Exception("No solution found");
}

static bool IsValidPattern(string barcode, string pattern)
{
    var bi = 0;
    var pi = 0;

    while (bi < barcode.Length)
    {
        if (barcode[bi] != '?' && barcode[bi] != pattern[pi])
        {
            return false;
        }

        bi++;
        pi = pi == pattern.Length - 1 ? 0 : pi + 1;
    }

    return true;
}
