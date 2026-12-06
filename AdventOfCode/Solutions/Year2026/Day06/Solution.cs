using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;

using QuikGraph;
using QuikGraph.Algorithms;
using QuikGraph.Algorithms.Ranking;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day06 : ASolution
    {
        private BidirectionalGraph<int, Edge<int>> graph = new();
        private int[] corners = [];
        private int cornerToCorner = int.MaxValue;
        private int midpoint = int.MaxValue;
        private Dictionary<int, (int x, int y)> coordinates = [];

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

            var p2Test = CalculateCoords((11, 20), (10, 22), (12, 20), 7);

            Debug.Assert(p2Test == "12,22", $"Coordinates Expected: 12,22, Actual: {p2Test}");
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
            midpoint = cornerToCorner = int.MaxValue;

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

        private string CalculateCoords((int x, int y) pt1, (int x, int y) pt2, (int x, int y) pt3, int destination)
        {
            // https://math.stackexchange.com/questions/884807/find-x-location-using-3-known-x-y-location-using-trilateration

            // We are using Manhattan Distances and grids here, so integer math is fine
            // Find the distance / radius between each point and the destination

            var shortestPathFunc = graph.ShortestPathsAStar(e => 1, e => 1, destination);

            if (!shortestPathFunc(1, out var path1)) throw new Exception("Unknown path");
            if (!shortestPathFunc(2, out var path2)) throw new Exception("Unknown path");
            if (!shortestPathFunc(3, out var path3)) throw new Exception("Unknown path");

            var r1 = path1.Count();
            var r2 = path2.Count();
            var r3 = path3.Count();

            Console.WriteLine($"pt1: ({pt1.x}, {pt1.y})");
            Console.WriteLine($"pt2: ({pt2.x}, {pt2.y})");
            Console.WriteLine($"pt3: ({pt3.x}, {pt3.y})");

            Console.WriteLine($"r1: {r1}");
            Console.WriteLine($"r2: {r2}");
            Console.WriteLine($"r3: {r3}");

            var A = (-2 * pt1.x) + (2 * pt2.x);
            var B = (-2 * pt1.y) + (2 * pt2.y);
            var C = (r1 * r1) - (r2 * r2) - (pt1.x * pt1.x) + (pt2.x * pt2.x) - (pt1.y * pt1.y) + (pt2.y * pt2.y);

            var D = (-2 * pt2.x) + (2 * pt3.x);
            var E = (-2 * pt2.y) + (2 * pt3.y);
            var F = (r2 * r2) - (r3 * r3) - (pt2.x * pt2.x) + (pt3.x * pt3.x) - (pt2.y * pt2.y) + (pt3.y * pt3.y);

            var x = (int)Math.Round(1.0 * ((C * E) - (F * B)) / ((E * A) - (B * D)));
            var y = (int)Math.Round(1.0 * ((C * D) - (A * F)) / ((B * D) - (A * E)));

            return $"{x},{y}";
        }

        protected override string? SolvePartTwo()
        {
            return CalculateCoords((47, 30), (29, 59), (56, 35), 2026);
        }
    }
}

