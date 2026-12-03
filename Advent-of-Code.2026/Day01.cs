using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day01(ITestOutputHelper output)
{
    private const string TestInput =
        """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    private static string[] Input => File.ReadAllLines(@"Inputs\Day01.txt");

    private static string[] Lines(string s) =>
        s.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void Part1Test()
    {
        Assert.Equal(186276, Part1Solve(Lines(TestInput)));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal(294403265, Part1Solve(Input));
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal(193050, Part2Solve(Lines(TestInput)));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(27766011, Part2Solve(Input));
    }

    private static int Part1Solve(string[] input)
    {
        var counts = new Dictionary<int, int>();

        foreach (var line in input)
        {
            var num = int.Parse(line);
            if (!counts.ContainsKey(num))
            {
                counts[num] = 0;
            }
            counts[num]++;
        }
        
        return counts
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
    }

    private static int Part2Solve(string[] input) 
    {
        var counts = new Dictionary<int, int>();

        foreach (var line in input)
        {
            var num = int.Parse(line);
            if (!counts.ContainsKey(num))
            {
                counts[num] = 0;
            }
            counts[num]++;
        }
        
        return counts
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
    }
}
