// Advent of Code challenge: https://adventofcode.com/2018/day/1
Console.WriteLine("AoC - Day 1\n\n");

outer: foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var frequencyChanges = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .Select(l => (op: l[0], val: l[1..]))
        .ToList();

    var part1 = 0;

    foreach (var (op, val) in frequencyChanges)
    {
        part1 += int.Parse(val) * (op == '+' ? 1 : -1);
    }

    Console.WriteLine($"Part 1: {part1}");

    var frequency = 0;
    var known = new HashSet<int>();

    while (true)
    {
        foreach (var (op, val) in frequencyChanges)
        {
            frequency += int.Parse(val) * (op == '+' ? 1 : -1);

            if (!known.Add(frequency))
            {
                Console.WriteLine($"Part 2: {frequency}\n");
                continue outer;
            }
        }
    }
}
