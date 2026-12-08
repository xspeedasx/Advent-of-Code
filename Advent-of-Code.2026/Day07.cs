using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day07(ITestOutputHelper output)
{
    private static readonly string[] TestInput = ToLines(
        """
        A is at 10606,13707
        B is +17,-161 from A
        C is -91,+60 from D
        E is at 10379,13888
        G is +0,-0 from H
        SHOVEL is between F and C
        F is at 9960,13817
        D is between E and B
        """);

    private static string[] Input => ToLines(File.ReadAllText(@"Inputs\Day07.txt"));

    private static string[] ToLines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    [Fact]
    public void Part1Test()
    {
        Assert.Equal("10185,13797", Part1Solve(TestInput));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal("19350,11895", Part1Solve(Input));
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal("", Part2Solve(TestInput));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal("", Part2Solve(Input));
    }

    enum NodeType { POINT, DELTA, MIDPOINT }
    class Node
    {
        public string Name { get; set; }
        public NodeType Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public string? A { get; set; }
        public string? B { get; set; }

        public Node(string name, NodeType type)
        {
            Name = name;
            Type = type;
        }

        public Node(string line)
        {
            var splits = line.Split("is", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Name = splits[0];
            Type = NodeType.POINT;
            if (splits[1].StartsWith("at"))
            {
                var coords = splits[1][3..].Split(',');
                X = int.Parse(coords[0].Replace("+",""));
                Y = int.Parse(coords[1].Replace("+",""));
            } 
            else if (splits[1].StartsWith("between"))
            {
                Type = NodeType.MIDPOINT;
                var nodes = splits[1][8..].Split("and", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                A = nodes[0];
                B = nodes[1];
            }
            else
            {
                Type = NodeType.DELTA;
                var bsplits = splits[1].Split("from", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                A = bsplits[1];
                var coords = bsplits[0].Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                X = int.Parse(coords[0].Replace("+",""));
                Y = int.Parse(coords[1].Replace("+",""));
            }
        }
    }

    private string Part1Solve(string[] lines)
    {
        var nodeList = lines.Select(l => new Node(l));
        var nodeGroups = nodeList.GroupBy(n => n.Name);
        var nodes = nodeGroups.Where(g => g.Count() == 1).ToDictionary(g => g.Key, g => g.First());
        
        var shovel = nodes["SHOVEL"];
        
        shovel = Resolve(shovel);


        return $"{shovel.X},{shovel.Y}";

        Node Resolve(Node node)
        {
            switch (node.Type)
            {
                case NodeType.POINT:
                    return node;
                case NodeType.DELTA:
                {
                    var from = Resolve(nodes[node.A!]);
                    var result = new Node(node.Name, NodeType.POINT)
                    {
                        X = from.X + node.X,
                        Y = from.Y + node.Y
                    };
                    nodes[result.Name] = result;
                    return result;
                }
                case NodeType.MIDPOINT:
                {
                    var a = Resolve(nodes[node.A!]);
                    var b = Resolve(nodes[node.B!]);
                
                    var result = new Node(node.Name, NodeType.POINT)
                    {
                        X = (a.X + b.X) / 2,
                        Y = (a.Y + b.Y) / 2
                    };
                    nodes[result.Name] = result;
                    return result;
                }
            }
            throw new Exception("Unknown node type");
        }
    }

    private string Part2Solve(string[] lines)
    {
        return "N/A";
    }
}
