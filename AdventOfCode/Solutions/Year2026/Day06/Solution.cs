using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;

using QuikGraph;
using QuikGraph.Algorithms;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day06 : ASolution
    {
        private BidirectionalGraph<int, Edge<int>> graph = new();
        private int[] corners = [];
        private int cornerA = int.MaxValue;
        private int cornerB = int.MaxValue;
        private int cornerToCorner = int.MaxValue;
        private int midpoint = int.MaxValue;

        public Day06() : base(06, 2026, "Obscured Airfield")
        {
            var testInput = @"
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3";

            LoadGraph(testInput);
            FindCorners();

            Debug.Assert(midpoint == 6, $"Midpoint Expected: 6, Actual: {midpoint}");
        }

        private void LoadGraph(string input)
        {
            graph = new();

            input.SplitByNewline(shouldTrim: true)
                .ForEach(line =>
                {
                    var split = line.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    var id = int.Parse(split[0]);
                    var connected = split[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(c => int.Parse(c)).ToArray();

                    connected.ForEach(connectedId =>
                    {
                        // Add the edge (and any missing vertices if needed)
                        graph.AddVerticesAndEdge(new(id, connectedId));
                        graph.AddVerticesAndEdge(new(connectedId, id));
                    });
                });
        }

        private void FindCorners()
        {
            // Reset
            corners = [];
            midpoint = cornerA = cornerB = cornerToCorner = int.MaxValue;

            // Identifying the corners is as easy as finding nodes with only two edges
            var possibleMidpoints = new HashSet<int>();
            corners = [.. graph.Vertices.Where(v => {
                graph.TryGetInEdges(v, out var edges);
                var tempCount = edges.Count();
                if (tempCount == 2) return true;

                // Track for later so we dont' re-calculate again
                if (tempCount == 4) possibleMidpoints.Add(v);
                return false;
            })];

            var shortestPathFunc = graph.ShortestPathsAStar(e => 1, e => 1, corners[0]);

            // Find the longest path, corner to corner to help find the midpoint
            shortestPathFunc(corners[1], out var stepsA);
            shortestPathFunc(corners[2], out var stepsB);
            shortestPathFunc(corners[3], out var stepsC);

            cornerToCorner = Math.Max(Math.Max(stepsA.Count(), stepsB.Count()), stepsC.Count());

            // Finding the midpoint has two stipulations:
            // a. Must have 4 edges, anything less is on the side (tracked from earlier)
            // b. Must be cornerToCorner/2 away from the corners

            foreach (var nodeId in possibleMidpoints)
            {
                // Add a cost to taking a route along the outside edge to make calculating it faster
                shortestPathFunc = graph.ShortestPathsAStar(e => 1, v => !possibleMidpoints.Contains(v) ? 10 : 1, nodeId);

                // Check each corner, and if it doesn't match, then we continue
                // All helps by stopping at the first failed check
                // Checking 3 of 4 is enough to validate
                if (corners.Take(3).All(cornerId => shortestPathFunc(cornerId, out var cornerPath) && cornerPath.Count() == cornerToCorner / 2))
                {
                    midpoint = nodeId;
                    break;
                }
            }
        }

        protected override string? SolvePartOne()
        {
            LoadGraph(Input);
            FindCorners();

            // Time: 00:00:02.7353377
            return midpoint.ToString();
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

