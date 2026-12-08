using System.Drawing;
using System.Text;
using Xunit;
using Xunit.Abstractions;

namespace Advent_of_Code._2026;

public class Day06(ITestOutputHelper output)
{
    private static readonly string[] TestInput = ToLines(
        """
        7-8
        6-9,8
        1-4,6
        5-7,6,2
        9-2,4
        3-1
        8-3
        """);
    private static readonly Dictionary<int, (int x, int y)> Part2TestCoords = new()
    {
        { 1, (11, 20) },
        { 2, (10, 22) },
        { 3, (12, 20) }
    };
    private static readonly Dictionary<int, (int x, int y)> Part2Coords = new()
    {
        { 1, (47, 30) },
        { 2, (29, 59) },
        { 3, (56, 35) }
    };

    private static string[] Input => ToLines(File.ReadAllText(@"Inputs\Day06.txt"));

    private static string[] ToLines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    [Fact]
    public void Part1Test()
    {
        Assert.Equal(6, Part1Solve(TestInput));
    }

    [Fact]
    public void Part1()
    {
        Assert.Equal(1249, Part1Solve(Input));
    }

    class Node(int Id)
    {
        public int Id { get; set; } = Id;
        public List<int> Neighbors { get; set; } = new();
    }

    private int Part1Solve(string[] lines)
    {
        var nodes = ParseNodes(lines);

        var removedNodes = new HashSet<int>();
        var nextNodes = nodes.Keys.ToArray();
        while (nextNodes.Length > 1)
        {
            nextNodes = PeelOutsideLayer(nextNodes);
        }
        
        return nextNodes.First();

        int[] PeelOutsideLayer(int[] remainingNodes)
        {
            var corners = remainingNodes
                .Where(n => nodes[n].Neighbors.Count(nn => !removedNodes.Contains(nn)) == 2)
                .ToArray();

            var sides = remainingNodes
                .Where(n => nodes[n].Neighbors.Count(nn => !removedNodes.Contains(nn)) == 3)
                .ToArray();
                
            foreach (var corner in corners)
                removedNodes.Add(corner);
            foreach (var side in sides)
                removedNodes.Add(side);
            
            return remainingNodes
                .Where(n => !removedNodes.Contains(n))
                .ToArray();
        }
    }

    private static Dictionary<int, Node> ParseNodes(string[] lines)
    {
        var nodes = new Dictionary<int, Node>();
        foreach (var line in lines)
        {
            var splits = line.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var nodeId = int.Parse(splits[0]);
            if (!nodes.TryGetValue(nodeId, out var node))
            {
                node = new Node(nodeId);
                nodes.Add(nodeId, node);
            }
            
            var nSplits = splits[1].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            foreach (var nSplit in nSplits)
            {
                var neighborId = int.Parse(nSplit);
                if (!nodes.TryGetValue(neighborId, out var neighbor))
                {
                    neighbor = new Node(neighborId);
                    nodes.Add(neighborId, neighbor);
                }
                node.Neighbors.Add(neighborId);
                neighbor.Neighbors.Add(nodeId);
            }
        }

        return nodes;
    }

    [Fact]
    public void Part2Test()
    {
        Assert.Equal("12,22", Part2Solve(7, Part2TestCoords, TestInput));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal("30,52", Part2Solve(2026, Part2Coords, Input));
    }

    private string Part2Solve(int targetNodeId, Dictionary<int, (int x, int y)> AnchorCoords, string[] lines)
    {
        var nodes = ParseNodes(lines);

        var sideLen = nodes.Values.Count(n => n.Neighbors.Count == 3) / 4 + 2;
        var cellW = nodes.Keys.Max().ToString().Length;

        var corners = nodes.Values.Where(n => n.Neighbors.Count == 2).ToArray();
        var c1 = corners.First();

        var grid = new int[sideLen, sideLen];
        
        // first line
        grid[0, 0] = c1.Id;
        var visited = new HashSet<int>([c1.Id]);
        var current = c1;
        for (int i = 1; i < sideLen; i++)
        {
            var nextId = current.Neighbors.First(n => !visited.Contains(n) && nodes[n].Neighbors.Count < 4);
            grid[i, 0] = nextId;
            visited.Add(nextId);
            current = nodes[nextId];
        }
        
        // next lines
        for(int j = 1; j < sideLen; j++)
        {
            var firstFromPreviousLine = nodes[grid[0, j - 1]];
            var firstInThisLine = nodes[firstFromPreviousLine.Neighbors.First(n => !visited.Contains(n))];

            current = firstInThisLine;
            grid[0, j] = current.Id;
            visited.Add(current.Id);
            for (int i = 1; i < sideLen; i++)
            {
                var nextAnchor = nodes[grid[i, j - 1]];
                var nextId = nextAnchor.Neighbors.Where(n => !visited.Contains(n))
                    .Intersect(current.Neighbors.Where(n => !visited.Contains(n))).FirstOrDefault();
                if (nextId == 0)
                {
                    output.WriteLine($"Can't locate next from {current.Id} at {i},{j}");
                    output.WriteLine($"Neighbors: {string.Join(",",current.Neighbors)}");
                    output.WriteLine($"Anchor neighbors: {string.Join(",", nextAnchor.Neighbors)}");
                    break;
                }
                grid[i, j] = nextId;
                visited.Add(nextId);
                current = nodes[nextId];
            }
        }

        for (int i = 0; i < 4; i++)
        {
            PrintGrid();
            var gridCoords = BuildCoordinatesFromGrid();
            if (CheckGridCorrectness(gridCoords))
            {
                return GetTargetCoords(gridCoords);
            }
            RotateGrid();
        }

        FlipGrid();
        
        for (int i = 0; i < 4; i++)
        {
            PrintGrid();
            var gridCoords = BuildCoordinatesFromGrid();
            if (CheckGridCorrectness(gridCoords))
            {
                return GetTargetCoords(gridCoords);
            }
            RotateGrid();
        }

        return "N/A";

        void RotateGrid()
        {
            var newGrid =  new int[sideLen, sideLen];
            for (int y = 0; y < sideLen; y++)
            {
                for (int x = 0; x < sideLen; x++)
                {
                    newGrid[y, sideLen - x - 1] = grid[x, y];
                }
            }
            grid = newGrid;
        }

        void FlipGrid()
        {
            var newGrid =  new int[sideLen, sideLen];
            for (int y = 0; y < sideLen; y++)
            {
                for (int x = 0; x < sideLen; x++)
                {
                    newGrid[y, x] = grid[x, y];
                }
            }
            grid = newGrid;
        }

        string GetTargetCoords(Dictionary<int, (int x, int y)> gridCoords)
        {
            var a1 = AnchorCoords.First();
            var a1CoordsInOurGrid = gridCoords[a1.Key];
            var gridDelta = (a1.Value.x - a1CoordsInOurGrid.x, a1.Value.y - a1CoordsInOurGrid.y);
            
            var targetNode = gridCoords[targetNodeId];
            return $"{targetNode.x + gridDelta.Item1},{targetNode.y + gridDelta.Item2}";
        }

        bool CheckGridCorrectness(Dictionary<int, (int x, int y)> gridCoords)
        {
            var a1 = AnchorCoords.First();
            var a1CoordInOurGrid = gridCoords[a1.Key];
            
            foreach (var anchor in AnchorCoords.Skip(1))
            {
                var anchorCoordInOurGrid = gridCoords[anchor.Key];
                var ourDelta = (anchorCoordInOurGrid.x - a1CoordInOurGrid.x,
                    anchorCoordInOurGrid.y - a1CoordInOurGrid.y);
                var targetDelta = (anchor.Value.x - a1.Value.x, anchor.Value.y - a1.Value.y);

                if (ourDelta.Item1 != targetDelta.Item1 || ourDelta.Item2 != targetDelta.Item2)
                {
                    output.WriteLine($"Between Anchor {a1.Key} at {a1CoordInOurGrid.x},{a1CoordInOurGrid.y}");
                    output.WriteLine($"and {anchor.Key} at {anchorCoordInOurGrid.x},{anchorCoordInOurGrid.y}");
                    output.WriteLine($"Delta is {ourDelta}");
                    output.WriteLine($"Target delta is {targetDelta}");
                    return false;
                }
            }
            return true;
        }

        Dictionary<int, (int x, int y)> BuildCoordinatesFromGrid()
        {
            var coordinates = new Dictionary<int, (int x, int y)>();
            for (int y = 0; y < sideLen; y++)
            {
                for (int x = 0; x < sideLen; x++)
                {
                    coordinates[grid[x, y]] = (x, y);
                }
            }
            return coordinates;
        }

        void PrintGrid()
        {
            for (int j = 0; j < sideLen; j++)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < sideLen; i++)
                {
                    sb.Append(grid[i, j].ToString().PadLeft(cellW));
                    sb.Append(" ");
                }
                output.WriteLine(sb.ToString());
            }
        }
    }
}
