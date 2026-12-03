using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;


namespace AdventOfCode.Solutions.Year2026
{

    class Day03 : ASolution
    {
        private char[][] grid;

        public Day03() : base(03, 2026, "Foggy Forest")
        {
            grid = Input.ToCharGrid();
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

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

