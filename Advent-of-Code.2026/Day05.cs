using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day05(ITestOutputHelper output)
{
    private const string TestInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    // Single-line puzzle input, kept as one string.
    private static string Input => File.ReadAllText(@"Inputs\Day05.txt").Trim();

    [Fact]
    public void Part1Test()
    {
        Assert.Equal(4268, Part1Solve(TestInput));
    }

    [Fact]
    public void Part1()
    {
        output.WriteLine(Part1Solve(Input).ToString());
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal(0, Part2Solve(TestInput));
    }

    [Fact]
    public void Part2()
    {
        output.WriteLine(Part2Solve(Input).ToString());
    }

    private long Part1Solve(string input)
    {
        var buttons = Regex.Matches(input, @"\[.*?\]")
            .Select(m => new Button(m.Value[1..^1]))
            .ToArray();
        foreach (var button in buttons)
        {
            output.WriteLine(button.ToString());
        }

        var sets = new HashSet<int[]>();
        for (var b = 0; b < buttons.Length; b++)
        {
            sets.Add([b]);
        }
        
        for (int i = 1; i < 3; i++)
        {
            var newSets = new HashSet<int[]>();
            foreach (var s in sets)
            {
                for (var b = 0; b < buttons.Length; b++)
                {
                    var ns = s.ToList();
                    ns.Add(b);
                    newSets.Add(ns.ToArray());
                }
            }
            sets = newSets;
        }

        var results = new HashSet<long>();

        foreach (var buttonSet in sets)
        {
            var result = 0L;
            foreach (var buttonId in buttonSet)
            {
                result = buttons[buttonId].Process(result);
            }

            if (results.Add(result))
            {
                output.WriteLine($"{result}: {string.Join(" ", buttonSet.Select(b => buttons[b].Original))}");
            }
        }
        return results.Sum();
    }

    private static int Part2Solve(string input)
    {
        throw new NotImplementedException();
    }

    enum ButtonType
    {
        NUM, MUL, DIV, REP, OCT, BSP
    }
    class Button
    {
        public int? Number { get; set; }
        public int? Number2 { get; set; }
        public ButtonType Type { get; set; }
        public string Original { get; set; }

        public Button(string value)
        {
            Original = $"[{value}]";
            switch (value)
            {
                case "oct":
                    Type = ButtonType.OCT;
                    return;
                case "bksp":
                    Type = ButtonType.BSP;
                    return;
            }

            if (value.Contains("*"))
            {
                Type = ButtonType.MUL;
                Number = int.Parse(value.Replace("*", ""));
                return;
            }

            if (value.Contains("/"))
            {
                Type = ButtonType.DIV;
                Number = int.Parse(value.Replace("/", ""));
                return;
            }

            if (value.Contains("->"))
            {
                Type = ButtonType.REP;
                var splits = value.Split("->");
                Number = int.Parse(splits[0]);
                Number2 = int.Parse(splits[1]);
                return;
            }
            
            Type = ButtonType.NUM;
            Number = int.Parse(value);
        }

        public long Process(long input)
        {
            switch (Type)
            {
                case ButtonType.NUM:
                    return input * 10 + Number!.Value;
                case ButtonType.MUL:
                    return input * Number!.Value;
                case ButtonType.DIV:
                    return (long)(input / Number!.Value);
                case ButtonType.REP:
                    return long.Parse(input.ToString().Replace(Number.ToString()!, Number2!.ToString()!));
                case ButtonType.OCT:
                    return long.Parse(Convert.ToString(input, 8));
                case ButtonType.BSP:
                    return input / 10;
            }
            return -1;
        }
        
        public override string ToString()
        {
            return Type switch
            {
                ButtonType.OCT => "OCT",
                ButtonType.BSP => "BSP",
                ButtonType.REP => $"REP {Number} -> {Number2}",
                _ => $"{Type} {Number}"
            };
        }
    }
}
