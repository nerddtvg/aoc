using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day03 : ASolution
    {
        private char[][] grid;

        public Day03() : base(03, 2026, "Foggy Forest")
        {
            grid = Input.ToCharGrid();

            (string input, int count)[] assertions = [
                // ("#...#\n.....\n.....\n.....\n#...#\n", 1),
                // (".#...\n....#\n.....\n#....\n...#.\n", 1),
                // ("..#..\n.....\n#...#\n.....\n..#..\n", 1),
                // ("....#..\n.......\n#......\n.......\n......#\n.......\n..#....\n", 1),
                ("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#\n", 6),
                ("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..\n", 6),
                ("#.###\n.##.#\n##.##\n.#.#.\n.##.#\n", 5),
                ("#######\n#######\n#######\n#######\n#######\n#######\n#######\n", 196)
            ];

            foreach((var input, var expected) in assertions)
            {
                var result = CountPart2(input.ToCharGrid());
                Debug.Assert(result == expected, $"Expected: {expected}, Actual: {result}\n{input}");
            }
        }

        protected override string? SolvePartOne()
        {
            int count = 0;
            int w = grid[0].Length;
            int h = grid.Length;

            // Count the squares, left to right, top to bottom
            for (int y = 0; y < h - 1; y++)
            {
                for (int x = 0; x < w - 1; x++)
                {
                    // Check the four corners of (x, y), (x + delta, y), (x, y + delta), and (x + delta, y + delta)
                    if (grid[y][x] == '#')
                    {
                        for (int delta = Math.Min(h - y, w - x) - 1; delta > 0; delta--)
                        {
                            if (
                                grid[y][x + delta] == '#'
                                &&
                                grid[y + delta][x] == '#'
                                &&
                                grid[y + delta][x + delta] == '#'
                            )
                                count++;
                        }
                    }
                }
            }

            // Time: 00:00:00.0007695
            return count.ToString();
        }

        private static int CountPart2(char[][] grid)
        {
            int count = 0;
            int w = grid[0].Length;
            int h = grid.Length;

            // Count the squares, left to right, top to bottom
            for (int y = 0; y < h - 1; y++)
            {
                for (int x = 0; x < w - 1; x++)
                {
                    // Rotating means the same x and y deltas apply to all four corners
                    if (grid[y][x] == '#')
                    {
                        for (int dy = 0; dy < h - y; dy++)
                        {
                            // Must always look forward, if we start at dx=0 we will double count backwards
                            for (int dx = 1; dx < w - x; dx++)
                            {
                                int pos1x = x + dx;
                                int pos1y = y + dy;

                                int pos2x = x + dx - dy;
                                int pos2y = y + dy + dx;

                                int pos3x = x - dy;
                                int pos3y = y + dx;

                                // Check bounds plus values
                                if (
                                    pos1x < w && pos1y < h
                                    &&
                                    pos2x < w && pos2y < h
                                    &&
                                    pos3x < w && pos3y < h
                                    &&
                                    0 <= pos2x && 0 <= pos2y
                                    &&
                                    0 <= pos3x && 0 <= pos3y
                                    &&
                                    grid[pos1y][pos1x] == '#'
                                    &&
                                    grid[pos2y][pos2x] == '#'
                                    &&
                                    grid[pos3y][pos3x] == '#'
                                )
                                    count++;
                            }
                        }
                    }
                }
            }

            return count;
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0480697
            return CountPart2(grid).ToString();
        }
    }
}

