using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day10 : ASolution
    {

        private char[][][] grids = [];

        private List<(int x, int y)>[] robotsByGrid = [];

        private List<(int x, int y)>[] safetyByGrid = [];

        public Day10() : base(10, 2026, "Icy Expanse")
        {
            var testInput = @"
                ###################
                #@#...#@....#@....#
                #.#.#.#.###.#.#####
                #...#.#.#.#.#.#...#
                #.#####.#.#.#.#.#.#
                #....S#...#S#...#S#
                ###################

                #########################
                #@..#.#@....#@..#.#@....#
                #.###.#.#####.#.#.#####.#
                #.....#.#...#.#.#.#.#...#
                #####.#.#.###.###.#.#.###
                #....S#....S#....S#....S#
                #########################

                #########################
                #@..#...#@....#.#@......#
                #.#.#.#.#.#####.#.#.#####
                #.#...#.#.#.....#.#.....#
                #.#######.#.###.#.#####.#
                #...#...#.#...#.#.#...#.#
                #.#.#.###.###.#.#.###.#.#
                #.#....S#.....#S#...#..S#
                #########################";

            LoadGrids(testInput);

            var testActual = MinimumRobotMovesToSafetyPerGrid(0);
            var testExpected = 28;

            Debug.Assert(testActual == testExpected, $"[1-0] Expected: {testExpected}, Actual: {testActual}");

            testActual = MinimumRobotMovesToSafetyPerGrid(1);
            testExpected = 36;

            Debug.Assert(testActual == testExpected, $"[1-1] Expected: {testExpected}, Actual: {testActual}");

            testActual = MinimumRobotMovesToSafetyPerGrid(2);
            testExpected = 48;

            Debug.Assert(testActual == testExpected, $"[1-2] Expected: {testExpected}, Actual: {testActual}");

            var testActualTotal = SolvePartOneLambda();
            var testExpectedTotal = 48384;

            Debug.Assert(testActualTotal == testExpectedTotal, $"[1-Full] Expected: {testExpectedTotal}, Actual: {testActualTotal}");

            // Part 2

            testActual = MinimumRobotMovesToSafetyPerGridP2(0);
            testExpected = 21;

            Debug.Assert(testActual == testExpected, $"[2-0] Expected: {testExpected}, Actual: {testActual}");

            testActual = MinimumRobotMovesToSafetyPerGridP2(1);
            testExpected = 16;

            Debug.Assert(testActual == testExpected, $"[2-1] Expected: {testExpected}, Actual: {testActual}");

            testActual = MinimumRobotMovesToSafetyPerGridP2(2);
            testExpected = 34;

            Debug.Assert(testActual == testExpected, $"[2-2] Expected: {testExpected}, Actual: {testActual}");
        }

        private void LoadGrids(string input)
        {
            grids = [.. input.SplitByBlankLine(shouldTrim: true).Select(grid => grid.Select(row => row.ToCharArray()).ToArray())];

            robotsByGrid = [.. grids.Select(grid =>
                grid.SelectMany((row, y) => row.Select((c, x) => (c, x, y))).Where(itm => itm.c == '@').Select(itm => (itm.x, itm.y)).ToList()
            )];

            safetyByGrid = [.. grids.Select(grid =>
                grid.SelectMany((row, y) => row.Select((c, x) => (c, x, y))).Where(itm => itm.c == 'S').Select(itm => (itm.x, itm.y)).ToList()
            )];
        }

        private long SolvePartOneLambda() => grids.Select((grid, gridIdx) => (long)MinimumRobotMovesToSafetyPerGrid(gridIdx)).Aggregate((a, b) => a * b);

        private int MinimumRobotMovesToSafetyPerGrid(int gridIndex)
        {
            return robotsByGrid[gridIndex].Select((pos, rIdx) => MinimumRobotMovesToSafety(gridIndex, rIdx)).Sum();
        }

        private int MinimumRobotMovesToSafety(int gridIndex, int robotIndex)
        {
            var pq = new PriorityQueue<((int x, int y) pos, (int x, int y) lastMove), int>();

            pq.Enqueue((robotsByGrid[gridIndex][robotIndex], (0, 0)), 0);

            while(pq.TryDequeue(out var element, out var distance))
            {
                var (pos, lastMove) = element;

                foreach(var (dx, dy) in GetRobotMoves(grids[gridIndex], pos.x, pos.y))
                {
                    (int x, int y) newPos = (pos.x + dx, pos.y + dy);

                    // Backtracking
                    if ((lastMove.x + dx, lastMove.y + dy) == (0, 0)) continue;

                    // Finished
                    if (grids[gridIndex][newPos.y][newPos.x] == 'S')
                        return distance + 1;

                    // Add to the queue
                    pq.Enqueue((newPos, (dx, dy)), distance + 1);
                }
            }

            return 0;
        }

        private int MinimumRobotMovesToSafetyPerGridP2(int gridIndex)
        {
            var pq = new PriorityQueue<((int x, int y)[] robots, (int x, int y) lastMove), int>();

            pq.Enqueue((robotsByGrid[gridIndex].ToArray(), (0, 0)), 0);

            while (pq.TryDequeue(out var element, out var distance))
            {
                var (robots, lastMove) = element;

                foreach (var (dx, dy) in GetCommonRobotMoves(grids[gridIndex], robots))
                {
                    // Backtracking
                    if ((lastMove.x + dx, lastMove.y + dy) == (0, 0)) continue;

                    // Update each robot
                    var newRobots = robots.Select(robot =>
                    {
                        (int x, int y) newPos = (robot.x + dx, robot.y + dy);

                        if (grids[gridIndex][newPos.y][newPos.x] == '#')
                            return robot;

                        return newPos;
                    }).ToArray();

                    // Finished
                    if (newRobots.All(robot => grids[gridIndex][robot.y][robot.x] == 'S'))
                        return distance + 1;

                    // Add to the queue
                    pq.Enqueue((newRobots, (dx, dy)), distance + 1);
                }
            }

            return 0;
        }

        private static IEnumerable<(int dx, int dy)> GetCommonRobotMoves(char[][] grid, (int x, int y)[] robots)
        {
            // Robots are currently at x, y
            // Find all possible moves that are permitted
            foreach (var move in ((int dx, int dy)[])[(0, -1), (1, 0), (0, 1), (-1, 0)])
            {
                foreach (var robotPos in robots)
                {
                    var newC = grid[robotPos.y + move.dy][robotPos.x + move.dx];
                    if (newC == '.' || newC == 'S')
                    {
                        yield return move;
                        continue;
                    }
                }
            }
        }

        private static IEnumerable<(int dx, int dy)> GetRobotMoves(char[][] grid, int x, int y)
        {
            // Robot is currently at x, y
            // Find all possible moves
            foreach (var move in ((int dx, int dy)[])[(0, -1), (1, 0), (0, 1), (-1, 0)])
            {
                var newC = grid[y + move.dy][x + move.dx];
                if (newC == '.' || newC == 'S')
                    yield return move;
            }
        }

        protected override string? SolvePartOne()
        {
            LoadGrids(Input);

            // Time: 00:00:00.0073411
            return $"{SolvePartOneLambda()}";
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

