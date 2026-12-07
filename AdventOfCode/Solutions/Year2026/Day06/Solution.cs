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
        private Dictionary<string, int> savedDistances = [];

        private bool printDebug = false;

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

        private int GetDistance(int start, int end)
        {
            var key = $"{Math.Min(start, end)}-{Math.Max(start, end)}";

            if (savedDistances.TryGetValue(key, out var distance))
                return distance;

            var shortestPathFunc = graph.ShortestPathsAStar(e => 1, e => 1, start);
            if (!shortestPathFunc(end, out var resultPath)) throw new Exception("Unable to find path.");
            distance = resultPath.Count();

            savedDistances.Add(key, distance);

            return distance;
        }

        private (int x, int y, int id)[] CalculateCoords(List<(int x, int y, int id)> points, int destination)
        {
            // https://math.stackexchange.com/questions/884807/find-x-location-using-3-known-x-y-location-using-trilateration

            // We are using Manhattan Distances and grids here, so integer math is fine
            // Find the distance / radius between each point and the destination

            // Static coordinates
            List<(int x, int y, int distance)> coordinatesToCheck = [
                (47, 30, GetDistance(1, destination)),
                (29, 59, GetDistance(2, destination)),
                (56, 35, GetDistance(3, destination))
            ];

            coordinatesToCheck.AddRange(points.Select(pt => (pt.x, pt.y, GetDistance(destination, pt.id))));

            // Find our bounding box
            var minX = int.MinValue;
            var maxX = int.MaxValue;
            var minY = int.MinValue;
            var maxY = int.MaxValue;

            coordinatesToCheck.ForEach((pt, idx) =>
            {
                if (printDebug) Console.WriteLine($"point{idx + 1}: ({pt.x}, {pt.y}), distance: [{pt.distance}]");

                minX = Math.Max(minX, pt.x - pt.distance);
                maxX = Math.Min(maxX, pt.x + pt.distance);
                minY = Math.Max(minY, pt.y - pt.distance);
                maxY = Math.Min(maxY, pt.y + pt.distance);
            });

            (int x, int y)[] newPoints = [(minX, minY), (minX, maxY), (maxX, maxY), (maxX, minY)];

            // One of the four corners provided should be the answer
            if (printDebug) Console.WriteLine($"Bounding Box: {string.Join(", ", newPoints.Select(pt => $"({pt.x}, {pt.y})"))}");

            var ret = new List<(int x, int y, int id)>();

            // The point should exist along these lines
            // Find all of the points and check them
            foreach (var possiblePoint in newPoints.SelectMany((pt, idx) => idx == 0 ? newPoints[^1].GetPointsBetweenInclusive(pt) : newPoints[idx - 1].GetPointsBetweenInclusive(pt))) 
            {
                if (Enumerable
                    .Range(0, coordinatesToCheck.Count)
                    .All(idx =>
                    {
                        var d = (coordinatesToCheck[idx].x, coordinatesToCheck[idx].y).ManhattanDistance(possiblePoint);

                        if (printDebug) Console.WriteLine($"[{possiblePoint.Item1}, {possiblePoint.Item2}] -> [{coordinatesToCheck[idx].x}, {coordinatesToCheck[idx].y}]: {d}, should be: {coordinatesToCheck[idx].distance}");

                        return d == coordinatesToCheck[idx].distance;
                    })
                )
                    ret.Add((possiblePoint.Item1, possiblePoint.Item2, destination));
            }

            return [.. ret];
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0644221

            // Went to Reddit
            // Found help with: https://www.reddit.com/r/adventofcode/comments/1ye4t2n/2026_day_06_part_2_gps_didnt_work_so_i_recruited/
            // Idea: Need more than 3 coordinates to get it down to one which is why I always had a line of values

            List<(int x, int y, int id)> points = [];

            foreach (var node in graph.Vertices)
            {
                // Can't compare to nodes we know
                if (node <= 3) continue;

                var result = CalculateCoords(points, 2026);
                if (result.Length == 1)
                {
                    Console.WriteLine($"Number of Extra Points: {points.Count}");
                    return $"{result[0].x},{result[0].y}";
                }

                // Otherwise try to see if we can match this node on the edges
                result = CalculateCoords(points, node);
                if (result.Length == 1)
                    points.Add(result[0]);
            }

            return $"Indeterminate";
        }
    }
}

