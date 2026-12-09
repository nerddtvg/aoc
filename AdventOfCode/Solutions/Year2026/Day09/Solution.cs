using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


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
            UD = '|',
            UL = 'J',
            DL = '7',
            UR = 'L',
            DR = 'F',
            Block = '#',
            Damaged = '.'
        }

        public Dictionary<Connection, ulong> Values = new() {
            { Connection.UD, 2},
            { Connection.LR, 3},
            { Connection.DR, 5},
            { Connection.DL, 7},
            { Connection.UR, 11},
            { Connection.UL, 13},

{ Connection.Block, 0},
{ Connection.Damaged, 0}
        };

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
        }

        private ulong CalculateGrid() => grid.SelectMany((row, y) => row.Select((c, x) => (1 + (ulong)y + (1000 * (ulong)x)) * Values[(Connection)c])).Sum(o => o) ?? 0;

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

            // These are from the perspective of the current block
            // When looking left, these will connect
            Connection[] leftConnected = [Connection.LR, Connection.UR, Connection.DR];

            // When looking right, these will connect
            Connection[] rightConnected = [Connection.LR, Connection.UL, Connection.DL];

            // When looking up, these will connect
            Connection[] upConnected = [Connection.UD, Connection.DR, Connection.DL];

            // When looking down, these will connect
            Connection[] downConnected = [Connection.UD, Connection.UR, Connection.UL];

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
                                    grid[y][x] = (char)Connection.UL;
                                else if (forceRight)
                                    grid[y][x] = (char)Connection.UR;
                                else if (forceDown)
                                    grid[y][x] = (char)Connection.UD;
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
                                    grid[y][x] = (char)Connection.UL;
                                else if (canRight)
                                    grid[y][x] = (char)Connection.UR;
                                else if (canDown)
                                    grid[y][x] = (char)Connection.UD;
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

        protected override string? SolvePartOne()
        {
            // Timee: 00:00:00.0875975
            LoadGrid(Input);
            FillGrid();
            return $"{CalculateGrid()}";
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

