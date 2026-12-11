using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;
using System.Threading;


namespace AdventOfCode.Solutions.Year2026
{

    class Day10 : ASolution
    {

        private string[] grids = [];
        private int[] gridWidths = [];

        private int[][] robotsByGrid = [];

        private int[][] safetyByGrid = [];

        /// <summary>
        /// Each grid is a different size so we track these differently
        /// </summary>
        private int[][] gridMoves = [];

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

            long testActual = MinimumRobotMovesToSafetyPerGrid(0);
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

            testActual = SolvePartTwoLambda();
            testExpected = 11424;

            Debug.Assert(testActual == testExpected, $"[2-Full] Expected: {testExpected}, Actual: {testActual}");
        }

        private void LoadGrids(string input)
        {
            var widths = new List<int>();

            grids = [.. input.SplitByBlankLine(shouldTrim: true).Select((grid, idx) => { if (widths.Count == idx) { widths.Add(grid[0].Length); } return grid.JoinAsString(); })];
            gridWidths = [.. widths];

            // Moves go in order: Right, Down, Left, Up [order matters]
            gridMoves = [.. gridWidths.Select(w => (int[])[1, w, -1, -w])];

            robotsByGrid = [.. grids.Select((grid, gridIdx) =>
                grid.Select((c, i) => (c, i))
                .Where(itm => itm.c == '@')
                .Select(itm => itm.i)
                .OrderBy(i => i)
                .ToArray()
            )];

            safetyByGrid = [.. grids.Select((grid, gridIdx) =>
                grid.Select((c, i) => (c, i))
                .Where(itm => itm.c == 'S')
                .Select(itm => itm.i)
                .OrderBy(i => i)
                .ToArray()
            )];
        }

        private long SolvePartOneLambda() => grids.Select((grid, gridIdx) => (long)MinimumRobotMovesToSafetyPerGrid(gridIdx)).Aggregate((a, b) => a * b);

        private long SolvePartTwoLambda() => grids.Select((grid, gridIdx) => (long)MinimumRobotMovesToSafetyPerGridP2(gridIdx)).Aggregate((a, b) => a * b);

        private int MinimumRobotMovesToSafetyPerGrid(int gridIndex)
        {
            return robotsByGrid[gridIndex].Select((pos, rIdx) => MinimumRobotMovesToSafety(gridIndex, rIdx)).Sum();
        }

        private int MinimumRobotMovesToSafety(int gridIndex, int robotIndex)
        {
            var pq = new PriorityQueue<(int pos, int lastMove), int>();

            pq.Enqueue((robotsByGrid[gridIndex][robotIndex], 0), 0);

            while (pq.TryDequeue(out var element, out var distance))
            {
                var (pos, lastMove) = element;

                foreach (var move in gridMoves[gridIndex])
                {
                    int newPos = pos + move;

                    // Out of bounds or invalid move
                    if (newPos < 0 || newPos >= grids[gridIndex].Length || grids[gridIndex][newPos] == '#') continue;

                    // Backtracking
                    if (lastMove + move == 0) continue;

                    // Finished
                    if (grids[gridIndex][newPos] == 'S')
                        return distance + 1;

                    // Add to the queue
                    pq.Enqueue((newPos, move), distance + 1);
                }
            }

            return 0;
        }

        private string GetRobotKeyValue(int pos, int rIdx) => $"{pos}-";

        private string GetRobotKey(IEnumerable<int> robots) => robots.Select((pos, rIdx) => GetRobotKeyValue(pos, rIdx)).JoinAsString();

        private static int ManhattanDistance(int a, int b, int w) => Math.Abs((a % w) - (b % w)) + Math.Abs((a / w) - (b / w));

        private int MinimumRobotMovesToSafetyPerGridP2(int gridIndex)
        {
            var pq = new PriorityQueue<(int[] robots, int lastMove, int distance), int>();

            pq.Enqueue((robotsByGrid[gridIndex], 0, 0), 0);

            var state = new Dictionary<string, int>() { { robotsByGrid[gridIndex].Select(GetRobotKeyValue).JoinAsString(), 0 } };

            var found = int.MaxValue;

            // Referencing easier
            var grid = grids[gridIndex];
            var safety = safetyByGrid[gridIndex];
            var width = gridWidths[gridIndex];

            while (pq.TryDequeue(out var element, out var priority))
            {
                var (robots, lastMove, distance) = element;

                // Found a solution earlier
                // We run until we're out of possibilities to catch solutions with a higher priority but shorter distance
                if (found <= distance || state.TryGetValue(GetRobotKey(robots), out var seenDistance) && seenDistance < distance)
                    continue;

                // We have to increment no matter what
                distance++;

                foreach (var move in gridMoves[gridIndex])
                {
                    // Update each robot
                    var robotKey = string.Empty;
                    var allSafe = true;
                    var anyMoved = false;
                    var maxDistance = 0;

                    var newRobots = (int[])robots.Clone();

                    for(int rIdx = 0; rIdx< newRobots.Length; rIdx++)
                    {
                        int newPos = newRobots[rIdx] + move;

                        // Out of bounds or invalid move
                        if (grid[newPos] != '#')
                        {
                            newRobots[rIdx] = newPos;
                            anyMoved = true;
                        } else
                        {
                            newPos = newRobots[rIdx];
                        }

                        // Moving the calculations here means iterating once
                        robotKey += GetRobotKeyValue(newPos, rIdx);
                        allSafe &= grid[newPos] == 'S';
                        maxDistance = Math.Max(maxDistance, ManhattanDistance(safety[rIdx], newPos, width));
                    }

                    if (!anyMoved) continue;

                    // Found one
                    if (allSafe)
                    {
                        found = Math.Min(distance, found);

                        // Break out because even if we find another answer on this loop, it's the same length
                        Console.WriteLine($"Found: {found}");
                        break;
                    }

                    var newPriority = distance + maxDistance;
                    if (found <= newPriority)
                    {
                        // newPriority is the minimum distance possible to the solution because the furthest away
                        // robot is the lowest possible limit
                        continue;
                    }

                    // If we have seen this new state before with the same or shorter distance, skip
                    if (state.TryGetValue(robotKey, out seenDistance) && seenDistance <= distance)
                        continue;
                    state[robotKey] = distance;

                    // Add to the queue
                    // Shortest distance for priority is current distance + Max distance for any robot to a safety zone
                    pq.Enqueue((newRobots, move, distance), newPriority);
                }
            }

            return found;
        }

        protected override string? SolvePartOne()
        {
            LoadGrids(Input);

            // Time: 00:00:00.0073411
            return $"{SolvePartOneLambda()}";
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:58.3195961
            // Time with code optimization: 00:00:47.5081844
            return $"{SolvePartTwoLambda()}";
        }
    }
}

