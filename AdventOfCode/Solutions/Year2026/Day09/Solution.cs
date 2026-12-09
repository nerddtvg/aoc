using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;
using QuikGraph;
using QuikGraph.Algorithms;


namespace AdventOfCode.Solutions.Year2026
{

    class Day09 : ASolution
    {
        private char[][] grid = [];
        private int w = 0;
        private int h = 0;
        public enum Connection
        {
            LR = '-',
            DU = '|',
            LU = 'J',
            DL = '7',
            RU = 'L',
            DR = 'F',
            Block = '#',
            Damaged = '.'
        }

        // Ordering in alphabetical order matters for later
        public Dictionary<Connection, ulong> Values = new() {
            { Connection.DU, 2},
            { Connection.LR, 3},
            { Connection.DR, 5},
            { Connection.DL, 7},
            { Connection.RU, 11},
            { Connection.LU, 13},

            { Connection.Block, 0},
            { Connection.Damaged, 0}
        };

        // These are from the perspective of the current block
        // When looking left, these will connect
        private Connection[] leftConnected = [Connection.LR, Connection.RU, Connection.DR];

        // When looking right, these will connect
        private Connection[] rightConnected = [Connection.LR, Connection.LU, Connection.DL];

        // When looking up, these will connect
        private Connection[] upConnected = [Connection.DU, Connection.DR, Connection.DL];

        // When looking down, these will connect
        private Connection[] downConnected = [Connection.DU, Connection.RU, Connection.LU];

        private class DfsState
        {
            public Dictionary<Node, Connection> changed = [];
            public Node[] visited = [];
            public required Node node;
        }

        public Day09() : base(09, 2026, "Peaceful Parlor")
        {
            var testInput = @"
                F-7
                |#|
                L-J";

            var testExpected = "50104";

            LoadGrid(testInput);
            var testActual = $"{CalculateGrid()}";

            Debug.Assert(testActual == testExpected, $"Expected: {testExpected}, Actual: {testActual}");

            testInput = @"
                ...#..
                ......
                F...F.
                L..7..
                ......
                ...#..";

            testExpected = "290521";

            LoadGrid(testInput);
            FillGrid();
            testActual = $"{CalculateGrid()}";

            Debug.Assert(testActual == testExpected, $"Expected: {testExpected}, Actual: {testActual}");

            // Part 2 testing
            testExpected = "662985";
            testActual = $"{CalculateGridP2()}";

            Debug.Assert(testActual == testExpected, $"Expected: {testExpected}, Actual: {testActual}");

            testInput = @"
                ..........
                .|.F..|...
                ..|....-..
                ...L.F-..J
                L...#...-.
                .....-...|
                ..7#L..|..
                |.........
                ..||..-.-.
                ..........";

            testExpected = "1853455";

            LoadGrid(testInput);
            FillGrid();
            testActual = $"{CalculateGrid()}";

            Debug.Assert(testActual == testExpected, $"Expected: {testExpected}, Actual: {testActual}");

            // Part 2 testing
            testExpected = "2663193";
            testActual = $"{CalculateGridP2()}";

            Debug.Assert(testActual == testExpected, $"Expected: {testExpected}, Actual: {testActual}");
        }

        private ulong CalculateGrid() => grid.SelectMany((row, y) => row.Select((c, x) => CalculateGridNode(x, y, (Connection)c))).Sum(o => o) ?? 0;
        private ulong CalculateGridNode(int x, int y, Connection c) => (1 + (ulong)y + (1000 * (ulong)x)) * Values[c];

        private void PrintGrid()
        {
            grid.ForEach(row =>
            {
                Console.WriteLine($"{row.JoinAsString()}");
            });
            Console.WriteLine();
        }

        private void LoadGrid(string input)
        {
            grid = input.ToCharGrid();
            h = grid.Length;
            w = grid[0].Length;
        }

        private void FillGrid()
        {
            // Loop through the grid to determine if there are connecting directions we can deduce
            var added = false;

            do
            {
                added = false;

                grid.ForEach((row, y) =>
                {
                    row.ForEach((c, x) =>
                    {
                        if (c != '.') return;

                        var canLeft = true;
                        var canRight = true;
                        var canUp = true;
                        var canDown = true;

                        var forceLeft = false;
                        var forceRight = false;
                        var forceUp = false;
                        var forceDown = false;

                        // Check where we can't connect
                        // Searching negatively will cover corners automatically
                        // We can't move in that direction if (a) edge, (b) blocked, or (c) a connection is not established in our direction
                        // Also track the connections that exist to force those first
                        if (x == 0 || grid[y][x - 1] == (char)Connection.Block || (grid[y][x - 1] != (char)Connection.Damaged && !leftConnected.Contains((Connection)grid[y][x - 1])))
                            canLeft = false;
                        if (x > 0 && leftConnected.Contains((Connection)grid[y][x - 1]))
                            forceLeft = true;

                        if (y == 0 || grid[y - 1][x] == (char)Connection.Block || (grid[y - 1][x] != (char)Connection.Damaged && !upConnected.Contains((Connection)grid[y - 1][x])))
                            canUp = false;
                        if (y > 0 && upConnected.Contains((Connection)grid[y - 1][x]))
                            forceUp = true;

                        if (x == w - 1 || grid[y][x + 1] == (char)Connection.Block || (grid[y][x + 1] != (char)Connection.Damaged && !rightConnected.Contains((Connection)grid[y][x + 1])))
                            canRight = false;
                        if (x < w - 1 && rightConnected.Contains((Connection)grid[y][x + 1]))
                            forceRight = true;

                        if (y == h - 1 || grid[y + 1][x] == (char)Connection.Block || (grid[y + 1][x] != (char)Connection.Damaged && !downConnected.Contains((Connection)grid[y + 1][x])))
                            canDown = false;
                        if (y < h - 1 && downConnected.Contains((Connection)grid[y + 1][x]))
                            forceDown = true;

                        // If we have identified connections that go into this square already, it must be taken first
                        if (((bool[])[forceLeft, forceUp, forceRight, forceDown]).Count(o => o) == 2)
                        {
                            if (forceUp)
                            {
                                if (forceLeft)
                                    grid[y][x] = (char)Connection.LU;
                                else if (forceRight)
                                    grid[y][x] = (char)Connection.RU;
                                else if (forceDown)
                                    grid[y][x] = (char)Connection.DU;
                            }
                            else if (forceDown)
                            {
                                if (forceLeft)
                                    grid[y][x] = (char)Connection.DL;
                                else if (forceRight)
                                    grid[y][x] = (char)Connection.DR;
                            }
                            else
                            {
                                grid[y][x] = (char)Connection.LR;
                            }

                            added = true;

                            return;
                        }

                        // If there are only two that are true, we have a connection
                        if (((bool[])[canLeft, canUp, canRight, canDown]).Count(o => o) == 2)
                        {
                            if (canUp)
                            {
                                if (canLeft)
                                    grid[y][x] = (char)Connection.LU;
                                else if (canRight)
                                    grid[y][x] = (char)Connection.RU;
                                else if (canDown)
                                    grid[y][x] = (char)Connection.DU;
                            }
                            else if (canDown)
                            {
                                if (canLeft)
                                    grid[y][x] = (char)Connection.DL;
                                else if (canRight)
                                    grid[y][x] = (char)Connection.DR;
                            }
                            else
                            {
                                grid[y][x] = (char)Connection.LR;
                            }

                            added = true;
                        }
                    });
                });

            } while (added);
        }

        private class Node((int x, int y) pos, Connection connection)
        {
            public (int x, int y) pos = pos;
            public Connection connection = connection;

            public override string ToString()
            {
                return $"({pos.x}, {pos.y})";
            }
        }

        private ulong CalculateGridP2()
        {
            // The idea is to turn the exiting grid into a graph
            // Each known node with known connection(s) is included
            // Each unknown (damanaged) node is linked to all possible nodes
            // Then we do a DFS or similar search to find the right path
            // that hits every node
            var graph = new UndirectedGraph<Node, Edge<Node>>();
            var nodes = new Dictionary<(int x, int y), Node>();

            grid.ForEach((row, y) =>
            {
                row.ForEach((c, x) =>
                {
                    if (c == (char)Connection.Block) return;

                    var connection = (Connection)c;
                    var node = new Node((x, y), connection);

                    graph.AddVertex(node);
                    nodes.Add(node.pos, node);

                    // Moving left-right and top-down means it is safe to look up backwards

                    if (nodes.TryGetValue((x, y - 1), out var UpNode))
                    {
                        // Can or should connect up
                        if (connection == Connection.LU || connection == Connection.RU || connection == Connection.DU)
                            graph.AddEdge(new(node, UpNode));

                        if (connection == Connection.Damaged && (UpNode.connection == Connection.Damaged || upConnected.Contains(UpNode.connection)))
                            graph.AddEdge(new(node, UpNode));
                    }

                    if (nodes.TryGetValue((x - 1, y), out var LeftNode))
                    {
                        // Can or should connect left
                        if (connection == Connection.LU || connection == Connection.LR || connection == Connection.DL)
                            graph.AddEdge(new(node, LeftNode));

                        if (connection == Connection.Damaged && (LeftNode.connection == Connection.Damaged || leftConnected.Contains(LeftNode.connection)))
                            graph.AddEdge(new(node, LeftNode));
                    }
                });
            });

            // We now have a grid with all possible connections
            // We need to find the longest path
            // Starting with the "first" node
            var start = nodes.First(nKvp => graph.AdjacentVertices(nKvp.Value).Count() == 2).Value;

            // Remove one connection to give us a direction and known endpoint
            var endEdge = graph.AdjacentEdges(start).First();
            var end = endEdge.Source == start ? endEdge.Target : endEdge.Source;
            graph.RemoveEdge(endEdge);

            var stack = new Stack<DfsState>();
            var state = new DfsState() { node = start, visited = [], changed = [] };
            stack.Push(state);

            // Save the final grid
            var changedNodes = new Dictionary<Node, Connection>();

            do
            {
                // Get the latest state
                // Attempt to look at all connected nodes
                // If this is the end node, and visited count == node count, break out
                // 1. If we have gone to that node, skip it
                // 2. Put in the stack for the next round:
                //    - Make a new state that updates the direction for this node
                //    - Update visited

                state = stack.Pop();
                state.visited = [.. state.visited, state.node];

                if (state.node == end)
                {
                    // Hit the end but not the right count
                    if (state.visited.Length != nodes.Count)
                        continue;

                    // Found the answer
                    break;
                }

                // Next nodes:
                graph
                    .AdjacentVertices(state.node)
                    .Where(nextNode => !state.visited.Contains(nextNode))
                    .ForEach(nextNode =>
                    {
                        // Simple clone
                        var thisChanged = state.changed.ToDictionary();

                        stack.Push(new()
                        {
                            node = nextNode,
                            changed = thisChanged,
                            visited = [.. state.visited]
                        });
                    });
            } while (stack.Count > 0);

            // No answer found
            if (state.visited.Length != nodes.Count)
                return 0;
            
            // Update the grid
            for(int i = 1; i<state.visited.Length; i++)
            {
                var node = state.visited[i];
                if (node.connection != Connection.Damaged) continue;

                var prevNode = state.visited[i - 1];
                var nextNode = state.visited[(i + 1) % state.visited.Length];

                grid[node.pos.y][node.pos.x] = (char)Enum.Parse<Connection>((
                        (char[])[
                            (prevNode.pos.x < node.pos.x ? 'L' : (prevNode.pos.x > node.pos.x ? 'R' : (prevNode.pos.y < node.pos.y ? 'U' : 'D'))),
                            (nextNode.pos.x < node.pos.x ? 'L' : (nextNode.pos.x > node.pos.x ? 'R' : (nextNode.pos.y < node.pos.y ? 'U' : 'D')))
                        ]
                    ).OrderBy(c => c).JoinAsString()
                );
            }

            return CalculateGrid();
        }

        protected override string? SolvePartOne()
        {
            // Timee: 00:00:00.0875975
            LoadGrid(Input);
            FillGrid();
            return $"{CalculateGrid()}";
        }

        protected override string? SolvePartTwo()
        {
            return $"{CalculateGridP2()}";
        }
    }
}

