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
             """)
    ];

    private static readonly (int Expected, string Map)[] Part2Cases =
    [
        (1, """
            #...#
            .....
            .....
            .....
            #...#
            """),
        (1, """
            .#...
            ....#
            .....
            #....
            ...#.
            """),
        (1, """
            ..#..
            .....
            #...#
            .....
            ..#..
            """),
        (1, """
            ....#..
            .......
            #......
            .......
            ......#
            .......
            ..#....
            """),
        (6, """
            #..#..#
            .......
            .......
            #..#..#
            .......
            .......
            #..#..#
            """),
        (6, """
            ..#....
            ....#..
            .#....#
            ...#...
            #....#.
            ..#....
            ....#..
            """),
        (5, """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """),
        (196, """
              #######
              #######
              #######
              #######
              #######
              #######
              #######
              """)
    ];

    private static string Input => File.ReadAllText(@"Inputs\Day03.txt").Trim();

    [Fact]
    public void Part1Test()
    {
        foreach (var (expected, map) in Part1Cases) Assert.Equal(expected, Part1Solve(map));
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
        Assert.Equal(1021, Part2Solve(Input));
    }

    private static int Part1Solve(string input)
    {
        var map = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var validPairLines = map.Select(GetValidPairs).ToArray();
        var scount = 0;
        for (var i = 0; i < validPairLines.Length - 1; i++)
        {
            var line = validPairLines[i];
            foreach (var t in line)
            {
                var d = t.Item2 - t.Item1;
                if (i + d >= validPairLines.Length)
                    continue;
                var nLine = validPairLines[i + d];
                if (nLine.Contains(t)) scount++;
            }
        }

        return scount;

        HashSet<Tuple<int, int>> GetValidPairs(string line)
        {
            var pairs = new HashSet<Tuple<int, int>>();
            for (var i = 0; i < line.Length - 1; i++)
            for (var j = i + 1; j < line.Length; j++)
                if (line[i] == '#' && line[i] == line[j])
                    pairs.Add(new Tuple<int, int>(i, j));

            return pairs;
        }
    }

    private static int Part2Solve(string input)
    {
        var map = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var vertices = new HashSet<(int x, int y)>();
        for (int y = 0; y < map.Length; y++)
        {
            var line = map[y];
            for (int x = 0; x < map[y].Length; x++)
            {
                if (line[x] == '#')
                {
                    vertices.Add((x, y));
                }
            }
        }
        
        var scount = 0;

        foreach (var c1 in vertices)
        {
            var c2candidates = vertices.Where(v => v.x > c1.x && v.y >= c1.y);
            foreach (var c2 in c2candidates)
            {
                var dx = c2.x - c1.x;
                var dy = c2.y - c1.y;

                var c3 = (c2.x - dy, c2.y + dx);
                if(!vertices.Contains(c3))
                    continue;
                var c4 = (c1.x - dy, c1.y + dx);
                if (!vertices.Contains(c4))
                    continue;
                scount++;
            }
        }

        return scount;
    }
}