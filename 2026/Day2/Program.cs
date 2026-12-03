// Advent of Code challenge: https://adventofcode.com/2026/day/2

using AoC.Shared.Enumerable;

Console.WriteLine("AoC - Day 2\n\n");

const string waypoints = "roygbv";
const char start = 'r';
var distances = waypoints.SelectMany(wp1 => waypoints
        .Select(wp2 => (pair: (wp1, wp2), dist: GetDistanceBetweenWaypoints(wp1, wp2))).ToArray())
    .ToDictionary(t => t.pair, t => t.dist);

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var program = File.ReadAllText(inputFile).Trim().ToList();
    program.Insert(0, start);

    Console.WriteLine($"Part 1: {RunProgram([.. program])}");
    
    var counts = program.ToCountDictionary();
    var part2 = RunProgram(GetLongestPath([.. counts.Keys]));
    part2 += counts.Values.Select(c => c - 1).Sum() * waypoints.Length;
    
    Console.WriteLine($"Part 2: {part2}\n");
}

return;

static int GetDistanceBetweenWaypoints(char waypoint1, char waypoint2)
{
    if (waypoint1 == waypoint2)
        return waypoints.Length;

    var idx1 = waypoints.IndexOf(waypoint1);
    var idx2 = waypoints.IndexOf(waypoint2);
    
    if (idx1 < idx2)
    {
        return idx2 - idx1;
    }
    
    return waypoints.Length - idx1 + idx2;
}

static char[] GetLongestPath(char[] uniqueWaypoints)
{
    var remaining = uniqueWaypoints.Where(w => w != start).ToList();
    var path = new List<char> { start };

    while (remaining.Count > 0)
    {
        var longest = remaining.OrderByDescending(w => GetDistanceBetweenWaypoints(path.Last(), w)).First();
        path.Add(longest);
        remaining.Remove(longest);
    }

    return [.. path];
}

long RunProgram(char[] program)
{
    var dist = 0;
    for (var i = 0; i < program.Length - 1; i++)
    {
        dist += distances[(program[i], program[i + 1])];
    }

    return dist;
}