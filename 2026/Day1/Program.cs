// Advent of Code challenge: https://adventofcode.com/2026/day/1

using AoC.Shared.Enumerable;
using AoC.Shared.Strings;

Console.WriteLine("AoC - Day 1\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var containerIdCounts = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .Select(l => l.ToInt32())
        .ToCountDictionary()
        .OrderBy(kvp => kvp.Value)
        .ToList();

    var part1 = containerIdCounts
        .TakeLast(3)
        .Select(kvp => kvp.Key)
        .Product();
    
    Console.WriteLine($"Part 1: {part1}");
    
    var part2 = containerIdCounts
        .Take(3)
        .Select(kvp => kvp.Key)
        .Product();

    Console.WriteLine($"Part 2: {part2}\n");
}
