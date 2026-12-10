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
            FillGrid(2);
            testActual = $"{CalculateGrid()}";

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
            FillGrid(2);
            testActual = $"{CalculateGrid()}";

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

        private void FillGrid(int part = 1)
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

                        var connections = GetPossibleValues(grid, x, y);

                        // Part 2, follow the path and see if we can end up back where we started
                        // If so, the path is invalid when there is more than one possible connection
                        // We should only have one adjacency. If there is no adjacency, then we do not do this
                        if (part == 2 && connections.Count == 2)
                            connections.ToArray().ForEach(possible =>
                            {
                                // Not something we can check
                                if (possible.from.x == 0 && possible.from.y == 0) return;

                                if (TracePath(grid, possible.from, possible.to, (x, y)))
                                    // Bad path
                                    connections.Remove(possible);
                            });

                        if (connections.Count == 1)
                        {
                            grid[y][x] = (char)connections[0].c;
                            added = true;
                        }
                    });
                });

            } while (added);
        }

        private bool TracePath(char[][] grid, (int x, int y) start, (int x, int y) end, (int x, int y) skip)
        {
            var pos = start;
            var lastNode = skip;

            // Should only be two possibilities
            var possibleMoves = GetPossibleMoves(grid, pos).Where(p => p != lastNode).ToArray();

            do
            {
                foreach (var possibleMove in possibleMoves)
                {
                    if (possibleMove == lastNode) continue;

                    if (possibleMove == end) return true;

                    // If the possible move is a wildcard, not a loop (yet)
                    if (grid[possibleMove.y][possibleMove.x] == '.') return false;

                    lastNode = pos;
                    pos = possibleMove;
                    possibleMoves = GetPossibleMoves(grid, pos).Where(p => p != lastNode).ToArray();

                    break;
                }
            } while (possibleMoves.Length > 0);
            
            return false;
        }

        private List<(int x, int y)> GetPossibleMoves(char[][] grid, (int x, int y) pos)
        {
            var c = (Connection) grid[pos.y][pos.x];
            if (c == Connection.Damaged || c == Connection.Block) return [];

            var possible = new List<(int x, int y)>();
            var (x, y) = pos;

            if (c == Connection.LR || c == Connection.DL || c == Connection.LU)
                possible.Add((x - 1, y));

            if (c == Connection.LR || c == Connection.DR || c == Connection.RU)
                possible.Add((x + 1, y));

            if (c == Connection.DU || c == Connection.DL || c == Connection.DR)
                possible.Add((x, y + 1));

            if (c == Connection.DU || c == Connection.LU || c == Connection.RU)
                possible.Add((x, y - 1));

            return possible;
        }

        private List<((int x, int y) from, (int x, int y) to, Connection c)> GetPossibleValues(char[][] grid, int x, int y)
        {
            var canLeft = true;
            var canRight = true;
            var canUp = true;
            var canDown = true;

            var forceLeft = false;
            var forceRight = false;
            var forceUp = false;
            var forceDown = false;

            var possibleConnections = new List<((int x, int y) from, (int x, int y) to, Connection c)>();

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
                        possibleConnections.Add(((0, 0), (0, 0), Connection.LU));
                    else if (forceRight)
                        possibleConnections.Add(((0, 0), (0, 0), Connection.RU));
                    else if (forceDown)
                        possibleConnections.Add(((0, 0), (0, 0), Connection.DU));
                }
                else if (forceDown)
                {
                    if (forceLeft)
                        possibleConnections.Add(((0, 0), (0, 0), Connection.DL));
                    else if (forceRight)
                        possibleConnections.Add(((0, 0), (0, 0), Connection.DR));
                }
                else
                {
                    possibleConnections.Add(((0, 0), (0, 0), Connection.LR));
                }

                return possibleConnections;
            }

            if (forceUp)
            {
                if (canLeft)
                    possibleConnections.Add(((x, y - 1), (x - 1, y), Connection.LU));

                if (canRight)
                    possibleConnections.Add(((x, y - 1), (x + 1, y), Connection.RU));

                if (canDown)
                    possibleConnections.Add(((x, y - 1), (x, y + 1), Connection.DU));

                return possibleConnections;
            }

            if (forceDown)
            {
                if (canLeft)
                    possibleConnections.Add(((x, y + 1), (x - 1, y), Connection.DL));

                if (canRight)
                    possibleConnections.Add(((x, y + 1), (x + 1, y), Connection.DR));

                if (canUp)
                    possibleConnections.Add(((x, y + 1), (x, y - 1), Connection.DU));

                return possibleConnections;
            }

            if (forceLeft)
            {
                if (canDown)
                    possibleConnections.Add(((x - 1, y), (x, y + 1), Connection.DL));

                if (canRight)
                    possibleConnections.Add(((x - 1, y), (x + 1, y), Connection.LR));

                if (canUp)
                    possibleConnections.Add(((x - 1, y), (x, y - 1), Connection.LU));

                return possibleConnections;
            }

            if (forceRight)
            {
                if (canDown)
                    possibleConnections.Add(((x + 1, y), (x, y + 1), Connection.DR));

                if (canLeft)
                    possibleConnections.Add(((x + 1, y), (x - 1, y), Connection.LR));

                if (canUp)
                    possibleConnections.Add(((x + 1, y), (x, y - 1), Connection.RU));

                return possibleConnections;
            }

            if (canUp)
            {
                if (canLeft)
                    possibleConnections.Add(((0, 0), (0, 0), Connection.LU));

                if (canRight)
                    possibleConnections.Add(((0, 0), (0, 0), Connection.RU));

                if (canDown)
                    possibleConnections.Add(((0, 0), (0, 0), Connection.DU));
            }

            if (canDown)
            {
                if (canLeft)
                    possibleConnections.Add(((0, 0), (0, 0), Connection.DL));
                if (canRight)
                    possibleConnections.Add(((0, 0), (0, 0), Connection.DR));
            }

            if (canLeft && canRight)
                possibleConnections.Add(((0, 0), (0, 0), Connection.LR));

            return possibleConnections;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0875975
            LoadGrid(Input);
            FillGrid();
            return $"{CalculateGrid()}";
        }

        protected override string? SolvePartTwo()
        {
            FillGrid(2);

            if (grid.Any(row => row.Any(c => c == '.'))) return "0";

            // Time: 00:00:00.2249463
            return $"{CalculateGrid()}";
        }
    }
}

