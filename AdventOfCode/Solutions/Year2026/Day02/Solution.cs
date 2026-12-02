using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day02 : ASolution
    {
        private string waypoints = "roygbv";

        public Day02() : base(02, 2026, "Fulminating Farmland")
        {
            (int a, int b)[] assertions = [
                (MeasureDistance("roygbv"), 11),
                (MeasureDistance("vbgyor"), 30),
                (MeasureDistance("vvvvvv"), 35),

                (MeasureDistance("vrvbvg", 2), 33),
                (MeasureDistance("groovyyoyo", 2), 55),
                (MeasureDistance("roygbvroygbvroygbv", 2), 103)
            ];

            foreach(var assertion in assertions)
            {
                Debug.Assert(assertion.a == assertion.b, $"Expected: {assertion.b}, Received: {assertion.a}");
            }
        }

        private int MeasureDistance(string program, int part = 1)
        {
            int ret = 0;
            int pos = 0;

            if (part == 2)
            {
                // Rearrange the program so that the ordering is in descending order of the indexes,
                // but ensure index 0 is always first by changing its value to the highest
                var values = waypoints
                    .Select((c, idx) => (c, idx: idx == 0 ? waypoints.Length : idx))
                    .ToDictionary(kvp => kvp.c, kvp => kvp.idx);

                // Re-establish the string
                program = program.OrderByDescending(c => values[c]).JoinAsString();
            }

            foreach (var c in program)
            {
                // Get the index of the letter we need
                var index = waypoints.IndexOf(c);

                if (index <= pos)
                {
                    ret += (waypoints.Length - pos) + index;
                }
                else
                {
                    ret += index - pos;
                }

                pos = index;
            }

            return ret;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0002734
            return MeasureDistance(Input).ToString();
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0005669
            return MeasureDistance(Input, 2).ToString();
        }
    }
}

