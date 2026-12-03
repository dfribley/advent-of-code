// Advent of Code challenge: https://adventofcode.com/2026/day/3

using System.Drawing;
using AoC.Shared.Grid;
using AoC.Shared.Points;

Console.WriteLine("AoC - Day 3\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var grid = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .ToGrid();

    var squareCount = 0;
    var allTrees = grid.Where(c => c == '#').ToArray();
    
    foreach (var tree in allTrees)
    {
        // Walk the row
        for (var x = tree.X + 1; x <= grid.MaxX; x++)
        {
            var next = tree with { X = x };
            
            if (grid[next] != '#')
                continue;

            if (IsSquare(tree, next))
            {
                squareCount++;
            }
        }
    }

    Console.WriteLine($"Part 1: {squareCount}");
    
    squareCount = 0;
    
    foreach (var tree in allTrees)
    {
        foreach (var next in allTrees)
        {
            if (next.Y < tree.Y || next.X <= tree.X)
                continue;
            
            if (IsSquare(tree, next))
            {
                squareCount++;
            }
        }
    }
    
    Console.WriteLine($"Part 2: {squareCount}\n");
    
    continue;

    bool IsSquare(Point bl, Point br)
    {
        var remainingSides = 3;
        var first = bl;
        var second = br;

        while (remainingSides-- > 0)
        {
            var delta = second.Subtract(first);
            first = second;
            second = second.Add(delta.RotateLeft(90));

            if (!grid.IsValid(second) || grid[second] != '#')
            {
                return false;
            }
        }

        return true;
    }
}
