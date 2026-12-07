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

            var p2Test = CalculateCoords([(11, 20), (10, 22), (12, 20)], 7);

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

        private static (int u, int v) ToUV((int x, int y) pt) => (pt.x + pt.y, pt.x - pt.y);

        private static (int y, int x) FromUV((int u, int v) pt) => ((pt.u + pt.v) / 2, (pt.u - pt.v) / 2);

        private string CalculateCoords((int x, int y)[] points, int destination)
        {
            // https://math.stackexchange.com/questions/884807/find-x-location-using-3-known-x-y-location-using-trilateration

            // We are using Manhattan Distances and grids here, so integer math is fine
            // Find the distance / radius between each point and the destination

            var shortestPathFunc = graph.ShortestPathsAStar(e => 1, e => 1, destination);

            // Prep an array of unknown length
            var distances = Enumerable.Range(0, points.Length).ToArray();

            // Find our bounding box
            // In (u, v) space (this translation ensures it is only a single corner of the diamond that applies)
            var minX = int.MinValue;
            var maxX = int.MaxValue;
            var minY = int.MinValue;
            var maxY = int.MaxValue;

            points.ForEach((pt, idx) =>
            {
                if (!shortestPathFunc(idx + 1, out var path)) throw new Exception("Unknown path");

                distances[idx] = path.Count();

                Console.WriteLine($"point{idx + 1}: ({pt.x}, {pt.y}), distance: [{distances[idx]}]");

                (var u, var v) = ToUV(pt);

                minX = Math.Max(minX, u - distances[idx]);
                maxX = Math.Min(maxX, u + distances[idx]);
                minY = Math.Max(minY, v - distances[idx]);
                maxY = Math.Min(maxY, v + distances[idx]);
            });

            (int x, int y)[] newPoints = [FromUV((minX, minY)), FromUV((minX, maxY)), FromUV((maxX, maxY)), FromUV((maxX, minY))];

            // One of the four corners provided should be the answer
            Console.WriteLine($"Bounding Box: {string.Join(", ", newPoints.Select(pt => $"({pt.x}, {pt.y})"))}");

            // The point should exist along these lines
            // Find all of the points and return the first and only match
            foreach (var possiblePoint in newPoints)
            {
                if (Enumerable
                    .Range(0, points.Length)
                    .All(idx =>
                    {
                        var d = points[idx].ManhattanDistance(possiblePoint);

                        Console.WriteLine($"[{possiblePoint.x}, {possiblePoint.y}] -> [{points[idx].x}, {points[idx].y}]: {d}, should be: {distances[idx]}");

                        return d == distances[idx];
                    })
                )
                    return $"{possiblePoint.x},{possiblePoint.y}";
            }

            return $"Indeterminate";
        }

        protected override string? SolvePartTwo()
        {
            return CalculateCoords([(47, 30), (29, 59), (56, 35)], 2026);
        }
    }
}

