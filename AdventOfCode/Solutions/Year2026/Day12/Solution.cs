using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using QuikGraph;
using QuikGraph.Algorithms;


namespace AdventOfCode.Solutions.Year2026
{

    class Day12 : ASolution
    {
        private int wh = 19;
        private int length = 19 * 19;
        private int up;
        private int left;
        private int right;
        private int down;

        private Dictionary<char, string> recursive = [];
        private Dictionary<char, string> mundane = [];

        private Dictionary<char, UndirectedGraph<int, Edge<int>>> mundaneGraph = [];
        private Dictionary<char, Dictionary<(int enter, int exit), int>> mundaneDistance = [];
        private HashSet<char> invalid = [];
        private int[] moves = [];
        private int[] exits = [];
        private Dictionary<string, long> state = [];

        public Day12() : base(12, 2026, "Unfathomable Workshop")
        {
            var testInput = """
                Room "T":

                92tt9
                2929t
                TTt2T
                ttt29
                99t9t

                ##.##
                ##..#
                ..#..
                #...#
                ##.##


                Room "t":

                t9tt9
                9t2tt
                t9t9t
                tt22t
                9tt29

                ##.##
                ##..#
                ..#..
                #..##
                ##.##


                Room "9":

                92229
                ttt9t
                t2ttt
                t9t29
                9tt9t

                ##.##
                ###.#
                ..#..
                #.###
                ##.##


                Room "2":

                92299
                222t2
                222t2
                9t222
                29229

                ##.##
                #..##
                ..#..
                ##..#
                ##.##
                """;

            LoadGrids(testInput, 5);
        }

        private void LoadGrids(string input, int wh = 19)
        {
            this.wh = wh;

            // Save entry and exit points
            up = wh / 2;
            left = wh * (wh / 2);
            right = wh * (wh / 2 + 1) - 1;
            down = (wh * wh) - (wh / 2);

            exits = (int[])[up, left, right, down];
            moves = (int[])[-wh, -1, 1, wh];
            length = wh * wh;

            invalid = [];
            state = [];

            var split = input.SplitByBlankLine(shouldTrim: true);

            for (int i = 0; i < split.Length - 1; i += 3)
            {
                var room = split[i][0].Split('"')[1][0];
                recursive[room] = split[i + 1].JoinAsString();
                mundane[room] = split[i + 2].JoinAsString();

                mundaneGraph[room] = new();

                // For easier lookups later
                mundaneDistance[room] = new(){
                    { (up, down), 0 },
                    { (up, left), 0 },
                    { (up, right), 0 },

                    { (down, up), 0 },
                    { (left, up), 0 },
                    { (right, up), 0 },

                    { (left, right), 0 },
                    { (left, down), 0 },

                    { (right, left), 0 },
                    { (down, left), 0 },

                    { (down, right), 0 },
                    { (right, down), 0 },
                };

                mundane[room].ForEach((c, idx) =>
                {
                    if (c != '.') return;

                    mundaneGraph[room].AddVertex(idx);

                    foreach (var move in moves)
                    {
                        var newIdx = idx + move;

                        if (newIdx >= 0 && newIdx < length && mundane[room][newIdx] == '.')
                            mundaneGraph[room].AddVerticesAndEdge(new Edge<int>(idx, newIdx));
                    }
                });

                // For each combination, find the distances between entrances and exits
                exits.GetAllCombos()
                    .ForEach(combo =>
                    {
                        var shortest = mundaneGraph[room].ShortestPathsDijkstra(e => 1, combo[0]);
                        if (shortest(combo[1], out var path))
                        {
                            var l = path.Count();
                            mundaneDistance[room][(combo[0], combo[1])] = l;
                            mundaneDistance[room][(combo[1], combo[0])] = l;
                        }
                    });

                // We may have a room that doesn't connect anywhere
                if (mundaneDistance[room].All(kvp => kvp.Value == 0))
                {
                    mundaneDistance.Remove(room);
                    mundaneGraph.Remove(room);
                    mundane.Remove(room);
                    recursive.Remove(room);
                    invalid.Add(room);
                }
            }

            // Replace invalids
            recursive.ToArray().ForEach(kvp =>
            {
                invalid.ForEach(i => recursive[kvp.Key] = recursive[kvp.Key].Replace(i, '_'));
            });
        }

        private long CalculateDistance(char room, int depth, int start, int end)
        {
            if (depth == 0)
            {
                // Return the mundane version of this
                return mundaneDistance[room].TryGetValue((start, end), out var distance) ? distance : 0;
            }

            // Special cases with the input
            // We happen to know we _have to_ enter on the left side, in the middle
            // and exit on the right side, in the middle

            var queue = new PriorityQueue<(char room, int depth, int start, int end), long>();
            queue.Enqueue((room, depth, start, end), 0);

            static string GetStateKey((char room, int depth, int start, int end) a) => $"({a.room}, {a.depth}, {a.start}, {a.end})";
            int MoveToDoor(int move) => exits[moves.IndexOf(move)];

            state.Add(GetStateKey(queue.UnorderedItems.First().Element), 0);

            while (queue.TryDequeue(out var element, out var distance))
            {
                (room, depth, start, end) = element;

                // Travel the recursive room tile by tile
                // When we hit another room, queue the next one
                foreach(var move in moves)
                {
                    // Take boxes:
                    // 92tt9
                    // 2929t
                    // TTt2T
                    // ttt29
                    // 99t9t
                    // Going from left => T => T
                    // Is start == left, end == right
                    // But down one level
                    // And if the distance is zero, there was no path
                    var nextDoor = MoveToDoor(move);
                    var nextDistance = CalculateDistance(recursive[room][start], depth - 1, start, nextDoor);

                    if (nextDistance == 0) continue;

                    var totalDistance = distance + nextDistance;

                    if (nextDoor == end)
                    {
                        return totalDistance;
                    }

                    var key = GetStateKey(element with { end = MoveToDoor(move) });

                    if (state.TryGetValue(key, out var seenDistance) && seenDistance <= totalDistance)
                        continue;

                    state[key] = totalDistance;
                }
            }

            return 0;
        }

        protected override string? SolvePartOne()
        {
            return CalculateDistance('T', 1, left, right).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

