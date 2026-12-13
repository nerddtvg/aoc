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

    class Day12 : ASolution
    {
        private int length;

        /// <summary>
        /// A recursive grid collapsed into a single line
        /// </summary>
        private readonly Dictionary<char, string> recursive = [];

        /// <summary>
        /// A mundane grid collapsed into a single line
        /// </summary>
        private readonly Dictionary<char, string> mundane = [];

        /// <summary>
        /// Dictionary tracking the known distances between doors in the "mundane" rooms
        /// </summary>
        /// <param name="enter">The character index of the enter door</param>
        /// <param name="exit">The character index of the exit door</param>
        /// <returns>Distance in ulong, 0 is an impossible path [default]</returns>
        private readonly Dictionary<char, Dictionary<(int enter, int exit), ulong>> mundaneDistance = [];

        /// <summary>
        /// The character index delta (1, -1, -wh, wh) that corresponds to moving right, left, up, and down
        /// </summary>
        private int[] moves = [];

        /// <summary>
        /// The character index of room[roomIdx] that corresponds to a door
        /// </summary>
        private int[] doors = [];
        private Dictionary<(char room, int depth, int start, int end), ulong> seen = [];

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

            LoadGrids(testInput);
            var testActual = CalculateDistance('T', 9, MoveToDoor(-1), MoveToDoor(1));
            ulong testExpected = 19472200;

            Debug.Assert(testExpected == testActual, $"Expected: {testExpected}, Actual: {testActual}");
        }

        private int MoveToDoor(int move) => doors[moves.IndexOf(move)];
        private int MoveToDoorBackside(int move) => doors[(moves.IndexOf(move) + 2) % 4];
        private int DoorToMove(int door) => moves[doors.IndexOf(door)];

        private void LoadGrids(string input)
        {
            int wh = 0;

            int up, down, left, right;
            up = down = left = right = 0;

            recursive.Clear();
            mundane.Clear();

            var mundaneGraph = new Dictionary<char, UndirectedGraph<int, Edge<int>>>();

            seen = [];

            var split = input.SplitByBlankLine(shouldTrim: true);

            for (int i = 0; i < split.Length - 1; i += 3)
            {
                var room = split[i][0].Split('"')[1][0];
                recursive[room] = split[i + 1].JoinAsString();
                mundane[room] = split[i + 2].JoinAsString();

                // Set helper values
                if (wh == 0)
                {
                    wh = (int)Math.Sqrt(recursive[room].Length);

                    // Save entry and exit points
                    up = wh / 2;
                    left = wh * (wh / 2);
                    right = wh * (wh / 2 + 1) - 1;
                    down = (wh * wh) - (wh / 2) - 1;

                    doors = [right, down, left, up];
                    moves = [1, wh, -1, -wh];
                    length = recursive[room].Length;
                }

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
                doors.GetAllCombos()
                    .ForEach(combo =>
                    {
                        var shortest = mundaneGraph[room].ShortestPathsDijkstra(e => 1, combo[0]);
                        if (shortest(combo[1], out var path))
                        {
                            var l = (ulong)path.Count();
                            mundaneDistance[room][(combo[0], combo[1])] = l;
                            mundaneDistance[room][(combo[1], combo[0])] = l;
                        }
                    });
            }
        }

        private ulong CalculateDistance(char room, int roomDepth, int roomEnter, int roomExit)
        {
            if (roomDepth == 0)
            {
                // Return the mundane version of this
                var t = mundaneDistance[room].TryGetValue((roomEnter, roomExit), out var distance) ? distance : 0;

                return t;
            }

            // If we have seen this before
            if (seen.TryGetValue((room, roomDepth, roomEnter, roomExit), out var seenBeforeDistance))
            {
                return seenBeforeDistance;
            }

            // For each room at a depth, we enter from roomEnter and exit at roomExit
            // We traverse the room character by character by (move) and attempt to
            // make it to roomExit.

            // When we move character to character, we add 1 to the distance to step
            // into the next room.

            // If we are in the "roomExit" character, we also need to exit in the
            // same direction to finish a level.

            // If a distance is zero, there was no solution.

            // Previous attempts at this combined weighted BFS/A* with DFS and it caused
            // lots of confusion with distance tracking. This is only A* now.

            /// <summary>
            /// The working A* queue. The priority is the distance.
            /// </summary>
            /// <param name="currentIndex">The current index of room</param>
            /// <param name="roomEnter">The current index of room at depth-1</param>
            /// <typeparam name="ulong">Current distance</typeparam>
            var queue = new PriorityQueue<(int currentIndex, int subRoomEnter), ulong>();

            // To start, we queue up the moves!
            queue.Enqueue((roomEnter, roomEnter), 0);

            while(queue.TryDequeue(out var element, out var currentDistance))
            {
                var (currentIndex, currentSubRoomEnter) = element;

                ulong found = 0;

                // Loop through possible moves and return the value
                // If we are in the final step, we have to go out the roomExit direction
                (currentIndex == roomExit ? [DoorToMove(roomExit)] : moves)
                    // Cheap way to break out of Linq ForEach
                    .TakeWhile(i => found == 0)
                    .ForEach(move =>
                    {
                        // Get our next room to try
                        var newIndex = currentIndex + move;

                        // If this is an invalid move, skip
                        // This WILL be invalid for some roomExits so we skip over that
                        if (currentIndex != roomExit && (newIndex < 0 || newIndex >= length)) return;

                        var currentSubRoomExit = MoveToDoor(move);

                        // No backtracking
                        if (currentSubRoomExit == currentSubRoomEnter) return;

                        var nextDistance = CalculateDistance(recursive[room][currentIndex], roomDepth - 1, currentSubRoomEnter, currentSubRoomExit);

                        // If we have no result, we have no path
                        if (nextDistance == 0) return;

                        var totalDistance = currentDistance + nextDistance;

                        // Did we find the end?
                        if (currentIndex == roomExit)
                        {
                            found = totalDistance;
                            return;
                        }

                        // Otherwise we move up a character and try again
                        // currentSubRoomExit is the door at the far side of the room
                        // and our next step is to start on the backside of that door
                        // Add 1 for that next step into the next room
                        queue.Enqueue((newIndex, MoveToDoorBackside(move)), totalDistance + 1);
                    });

                if (found > 0)
                {
                    seen.Add((room, roomDepth, roomEnter, roomExit), found);
                    return found;
                }
            }

            // No solution, save it
            seen.Add((room, roomDepth, roomEnter, roomExit), 0);

            return 0;
        }

        protected override string? SolvePartOne()
        {
            // Input secrets:
            // The input is special in that we don't need to check all inputs/outputs
            // for the left and right sides. The input is setup so that we only need
            // to check the dead center of each side. This includes up/down for
            // transiting between rooms.

            // Time: 00:00:00.7002546
            LoadGrids(Input);
            return CalculateDistance('T', 9, MoveToDoor(-1), MoveToDoor(1)).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return "Finished";
        }
    }
}

