using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day02(ITestOutputHelper output)
{
    private List<string> _testInput = [
        "obbvb",
        "roygbv",
        "vbgyor",
        "vvvvvv"
    ];
    private List<string> _testInput2 = [
        "rybryb",
        "vrvbvg",
        "groovyyoyo",
        "roygbvroygbvroygbv"
    ];

    private static string Input => File.ReadAllText(@"Inputs\Day02.txt").Trim();

    [Fact]
    public void Part1Test()
    {
        Assert.Equal(16, Part1Solve(_testInput[0]));
        Assert.Equal(11, Part1Solve(_testInput[1]));
        Assert.Equal(30, Part1Solve(_testInput[2]));
        Assert.Equal(35, Part1Solve(_testInput[3]));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal(3492, Part1Solve(Input));
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal(32, Part2Solve(_testInput2[0]));
        Assert.Equal(33, Part2Solve(_testInput2[1]));
        Assert.Equal(55, Part2Solve(_testInput2[2]));
        Assert.Equal(103, Part2Solve(_testInput2[3]));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(5749, Part2Solve(Input));
    }

    private static int Part1Solve(string input)
    {
        var indexes = new Dictionary<char, int>()
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 }
        };
        
        var dist = 0;
        char current = 'r';
        foreach (var c in input)
        {
            var d = indexes[c] - indexes[current];
            if (d <= 0) d += 6;
            current = c;
            dist += d;
        }

        return dist;
    }

    private static int Part2Solve(string input) 
    {
        var dist = 0;
        char current = 'r';

        var programCounts = input
            .GroupBy(c => c)
            .Select(g => new { g.Key, g.ToArray().Length })
            .ToArray();

        // foreach (var programCount in programCounts)
        // {
        //     Console.WriteLine($"Key: {programCount.Key}, L: {programCount.Length}");
        // }
        while (programCounts.Length > 0)
        {
            var furthest = programCounts.MaxBy(pc => CalcDist(pc.Key, current));
            if (furthest == null) 
                break;
            var d = CalcDist(furthest.Key, current);
            dist += d;
            dist += (furthest.Length - 1) * 6;
            current = furthest.Key;
            programCounts = programCounts.Where(pc => pc.Key != current).ToArray();
        }

        return dist;
    }

    private static int CalcDist(char a, char b)
    {
        var indexes = new Dictionary<char, int>()
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 }
        };
        
        var d = indexes[a] - indexes[b];
        if (d <= 0) d += 6;
        return d;
    }
}