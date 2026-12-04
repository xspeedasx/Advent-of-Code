using System.Text;
using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day04(ITestOutputHelper output)
{
    private static readonly string[] TestInput = ToLines(
        """
        rgbrgbrgbr
        ?rv
        o??v???y
        ??bg?v??
        ??b?????
        ???
        """);

    private static readonly string[] TestInput2 = ToLines(
        """
        rro??
        ?g
        ?g???
        ??r?????
        ??g?
        ??
        yy?v?o
        ???v
        b?g??
        ?y??v?or
        ????r?o
        ??
        ?????
        ?r??v?r
        """);

    private static string[] Input => ToLines(File.ReadAllText(@"Inputs\Day04.txt"));

    private static string[] ToLines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    [Fact]
    public void Part1Test()
    {
        Assert.Equal(16, Part1Solve(TestInput));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal(8221, Part1Solve(Input));
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal(16, Part2Solve(TestInput2));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(1837, Part2Solve(Input));
    }

    private int Part1Solve(string[] lines)
    {
        var sum = lines.Select(GetPatternLen).Sum();
        return sum;

        int GetPatternLen(string line)
        {
            for (int patternLen = 1; patternLen <= line.Length; patternLen++)
            {
                var valid = true;
                var pattern = new StringBuilder(new String('?', patternLen));
                for (int posInPattern = 0; posInPattern < patternLen; posInPattern++)
                {
                    char pattChar = pattern[posInPattern];
                    // traverse at posInPattern, every patternLength
                    for (int ci = posInPattern; ci < line.Length; ci += patternLen)
                    {
                        var c = line[ci];
                        if(c == '?')
                            continue;
                        if (pattChar == '?')
                        {
                            pattChar = c;
                            pattern[posInPattern] = c;
                        } 
                        else if (c != pattChar)
                        {
                            valid = false;
                            break;
                        }
                    }
                    
                    if(!valid)
                    {
                        break;
                    }
                }

                if (valid)
                {
                    output.WriteLine($"Line {line}, pattern {pattern}");
                    return patternLen;
                }
            }
            output.WriteLine($"Line {line}, pattern NOT FOUND");
            return 0;
        }
    }

    private int Part2Solve(string[] lines)
    {
        return Part1Solve([String.Join("", lines)]);
    }
}
