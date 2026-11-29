#!/bin/bash

source ~/aoc_envars

event=$1
day_num=$2

day=Day$day_num
day_dir=$event/$day
csproj=$day_dir/$day.csproj

# Create a new project for the day and add the Shared project as a reference
dotnet new console -n $day -o $day_dir
dotnet reference add Shared/Shared.csproj --project $csproj

# Replace the default file with a AOC template
cat > $day_dir/Program.cs << EOF
// Advent of Code challenge: https://adventofcode.com/$event/day/$day_num
Console.WriteLine("AoC - Day $day_num\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var input = File.ReadAllLines(inputFile)
        .Where(line => !string.IsNullOrEmpty(line))
        .ToList();

    Console.WriteLine($"Part 1:");
    Console.WriteLine($"Part 2:\n");
}
EOF

# Add input files to the new project
curl -H "Cookie: session=$AOC__SESSION__TOKEN" "https://adventofcode.com/$event/day/$day_num/input" -o $day_dir/input.txt
touch $day_dir/sample.txt
python3 update_csproj.py $csproj

# Add the new project to the event's solution
sln_file="$event/AoC.$event.sln"

if [[ ! -f "$sln_file" ]]; then
    sln_file="$event/AoC.$event.slnx"
    
    if [[ ! -f "$sln_file" ]]; then
        dotnet new sln -n "AoC.$event" -o "$event" --format slnx
    fi
fi

dotnet sln $sln_file add $csproj
