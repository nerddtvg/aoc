using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;


namespace AdventOfCode.Solutions.Year2026
{

    class Day01 : ASolution
    {

        public Day01() : base(01, 2026, "Dusty Shed")
        {

        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0008053
            return Input.ToIntArray("\n").GroupBy(x => x).OrderByDescending(x => x.Count()).Select(x => x.Key).Take(3).Aggregate((Int64)1, (a, b) => a * b).ToString();
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0015617
            return Input.ToIntArray("\n").GroupBy(x => x).OrderBy(x => x.Count()).Select(x => x.Key).Take(3).Aggregate((Int64)1, (a, b) => a * b).ToString();
        }
    }
}

