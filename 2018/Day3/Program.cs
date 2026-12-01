// Advent of Code challenge: https://adventofcode.com/2018/day/3

using System.Text.RegularExpressions;
using AoC.Shared.Strings;

Console.WriteLine("AoC - Day 3\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var claims = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .Select(c =>
        {
            var regEx = new Regex(@"#(\d+) @ (\d+),(\d+): (\d+)x(\d+)");
            var match = regEx.Match(c);

            var id = match.Groups[1].Value.ToInt32();
            var left = match.Groups[2].Value.ToInt32();
            var top = match.Groups[3].Value.ToInt32();
            var width = match.Groups[4].Value.ToInt32();
            var height = match.Groups[5].Value.ToInt32();
            
            var points = new List<(int, int)>();
            
            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < height; j++)
                {
                    points.Add((left + i, top + j));
                }
            }

            return (id, points);
        })
        .ToList();
    
    var known = new Dictionary<(int, int), int>();
    
    foreach (var point in claims.SelectMany(claim => claim.points))
    {
        known.TryGetValue(point, out var count);
        known[point] = ++count;
    }

    Console.WriteLine($"Part 1: {known.Count(x => x.Value > 1)}");

    var part2 = claims.FirstOrDefault(c => c.points.All(p => known[p] == 1));
    Console.WriteLine($"Part 2: {part2.id}\n");
}
