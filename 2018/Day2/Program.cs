// Advent of Code challenge: https://adventofcode.com/2018/day/2

using System.Text;
using AoC.Shared.Enumerable;

Console.WriteLine("AoC - Day 2\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var boxes = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .Select(b => (id: b, counts: b.ToCountDictionary()))
        .ToList();

    var part1 = boxes.Count(b => b.counts.ContainsValue(2)) * boxes.Count(b => b.counts.ContainsValue(3));
    Console.WriteLine($"Part 1: {part1}");
    
    var sortedIds = boxes.Select(b => b.id).OrderBy(id => id, StringComparer.Ordinal).ToList();
    var part2 = string.Empty;
    
    for (var i = 0; i < sortedIds.Count; i++)
    {
        var id1 = sortedIds[i];
        var id2 = sortedIds[i + 1];
        
        var sb = new StringBuilder();
        
        for (var j = 0; j < id1.Length; j++)
        {
            if (id1[j] == id2[j])
            {
                sb.Append(id1[j]);
            }
        }
        
        if (sb.Length == id1.Length - 1)
        {
            part2 = sb.ToString();
            break;
        }
    }
    
    Console.WriteLine($"Part 2: {part2}\n");
}
