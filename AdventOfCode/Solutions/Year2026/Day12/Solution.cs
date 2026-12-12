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
        private int up;
        private int left;
        private int right;
        private int down;

        private Dictionary<char, string> recursive = [];
        private Dictionary<char, string> mundane = [];

        private Dictionary<char, UndirectedGraph<int, Edge<int>>> mundaneGraph = [];
        private Dictionary<char, Dictionary<(int enter, int exit), int>> mundaneDistance = [];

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

            var exits = (int[])[up, left, right, down];
            var moves = (int[])[1, -1, wh, -wh];
            var length = wh * wh;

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
            }
        }

        protected override string? SolvePartOne()
        {
            return string.Empty;
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

