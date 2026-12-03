using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day03(ITestOutputHelper output)
{
    private static readonly (int Expected, string Map)[] Part1Cases =
    [
        (1, """
            #...#
            .....
            .....
            .....
            #...#
            """),
        (1, """
            .#..#
            .....
            .....
            .#..#
            """),
        (1, """
            .....
            .....
            .....
            .##..
            .##..
            .....
            """),
        (1, """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """),
        (2, """
            #..#
            .##.
            .##.
            #..#
            """),
        (2, """
            #...#
            .....
            ..#.#
            .....
            #.#.#
            """),
        (2, """
            #...#..
            .......
            ..#...#
            .......
            #...#..
            .......
            ..#...#
            """),
        (2, """
            .##..
            .##.#
            .....
            #.##.
            ..##.
            """),
        (5, """
            #.#.#
            .....
            #.#.#
            .....
            #.#.#
            """),
        (30, """
            #####
            #####
            #####
            #####
            #####
            """),
    ];

    private static string Input => File.ReadAllText(@"Inputs\Day03.txt").Trim();

    [Fact]
    public void Part1Test()
    {
        foreach (var (expected, map) in Part1Cases)
        {
            Assert.Equal(expected, Part1Solve(map));
        }
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal(292, Part1Solve(Input));
    }

    [Fact]
    public void Part2Test()
    {
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(0, Part2Solve(Input));
    }

    private static int Part1Solve(string input)
    {
        var map = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var validPairLines = map.Select(GetValidPairs).ToArray();
        var scount = 0;
        for (int i = 0; i < validPairLines.Length - 1; i++)
        {
            var line = validPairLines[i];
            foreach (var t in line)
            {
                var d = t.Item2 - t.Item1;
                if (i + d >= validPairLines.Length)
                    continue;
                var nLine = validPairLines[i + d];
                if (nLine.Contains(t))
                {
                    scount++;
                }
            }
        }
        return scount;

        HashSet<Tuple<int, int>> GetValidPairs(string line)
        {
            var pairs = new HashSet<Tuple<int, int>>();
            for (int i = 0; i < line.Length - 1; i++)
            {
                for (int j = i + 1; j < line.Length; j++)
                {
                    if (line[i] == '#' && line[i] == line[j])
                    {
                        pairs.Add(new Tuple<int, int>(i, j));
                    }
                }
            }
            return pairs;
        }
    }

    private static int Part2Solve(string input)
    {
        var map = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return 0;
    }
}
