// Advent of Code challenge: https://adventofcode.com/2026/day/5

using System.Text.RegularExpressions;
using AoC.Shared.Strings;

Console.WriteLine("AoC - Day 5\n\n");

foreach (var inputFile in new[] { "sample.txt", "input.txt" })
{
    if (!File.Exists(inputFile))
    {
        continue;
    }

    Console.WriteLine($"[{inputFile}]\n");

    var buttons = File
        .ReadAllLines(inputFile)
        .SelectMany(l =>
        {
            var regex = new Regex(@"\[([^\]]+)\]");
            var buttons = new List<Button>();
            
            foreach (Match match in regex.Matches(l))
            {
                var value = match.Groups[1].Value;

                switch (value)
                {
                    case "bksp":
                        buttons.Add(new BackspaceButton());
                        break;
                    case "oct":
                        buttons.Add(new OctalButton());
                        break;
                    default:
                    {
                        if (value.Contains("->"))
                        {
                            buttons.Add(new ReplaceButton(
                                value[..value.IndexOf('-')], 
                                value[(value.IndexOf('>') + 1)..])
                            );
                        }
                        else if (value.StartsWith('*'))
                        {
                            buttons.Add(new MultiplyButton(value[1..].ToInt32()));
                        }
                        else if (value.StartsWith('/'))
                        {
                            buttons.Add(new DivideButton(value[1..].ToInt32()));
                        }
                        else
                        {
                            buttons.Add(new NumberButton(value.ToInt32()));
                        }

                        break;
                    }
                }
            }

            return buttons;
        })
        .ToArray();
    
    var uniqueValues = new HashSet<int>();
    var known1 = new HashSet<(string, Button, int)>();

    foreach (var button in buttons)
    {
        PressButtonsPart1("0", button);
    }

    Console.WriteLine($"Part 1: {uniqueValues.Sum()}");
    
    uniqueValues.Clear();
    var known2 = new HashSet<(string, Button)>();
    
    foreach (var button in buttons)
    {
        PressButtonsPart2("0", button);
    }
    
    Console.WriteLine($"Part 2: {uniqueValues.Sum()}\n");
    continue;

    void PressButtonsPart1(string currentValue, Button btn, int pressCount = 0)
    {
        var stateKey = (currentValue, btn, pressCount);
        if (!known1.Add(stateKey))
        {
            return;
        }
        
        uniqueValues.Add(currentValue.ToInt32());

        if (pressCount == 3)
        {
            return;
        }
        
        currentValue = btn.Press(currentValue);

        foreach (var button in buttons)
        {
            PressButtonsPart1(currentValue, button, pressCount + 1);
        }
    }

    void PressButtonsPart2(string currentValue, Button btn)
    {
        var stateKey = (currentValue, btn);
        if (!known2.Add(stateKey))
        {
            return;
        }

        uniqueValues.Add(currentValue.ToInt32());
        currentValue = btn.Press(currentValue);

        if (currentValue.Length > 4)
        {
            return;
        }
        
        foreach (var button in buttons)
        {
            PressButtonsPart2(currentValue, button);
        }
    }
}

internal abstract class Button
{
    public abstract string Press(string currentValue);
}

internal class NumberButton(int number) : Button
{
    public override string Press(string currentValue)
    {
        if (currentValue == "0")
        {
            return number.ToString();
        }

        return currentValue + number;
    }
}

internal class MultiplyButton(int number) : Button
{
    public override string Press(string currentValue)
    {
        return (currentValue.ToInt32() * number).ToString();
    }
}

internal class DivideButton(int number) : Button
{
    public override string Press(string currentValue)
    {
        return (currentValue.ToInt32() / number).ToString();
    }
}

internal class ReplaceButton(string find, string replace) : Button
{
    public override string Press(string currentValue)
    {
        return currentValue.Replace(find, replace);
    }
}

internal class OctalButton : Button
{
    public override string Press(string currentValue)
    {
        return Convert.ToString(currentValue.ToInt32(), 8);
    }
}

internal class BackspaceButton: Button
{
    public override string Press(string currentValue)
    {
        return currentValue.Length > 1 ? currentValue[..^1] : "0";
    }
}