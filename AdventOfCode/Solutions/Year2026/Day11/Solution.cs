using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day11 : ASolution
    {

        public Day11() : base(11, 2026, "Sprawling Warehouse")
        {
            var testInput = @"acc = acc + 48 if acc < 460
                acc = 1538 - acc
                acc = 2109 - acc if acc > 1055
                acc = acc + 513
                acc = acc + -8 if acc > 1554
                acc = 3937 - acc
                acc = 4773 - acc if acc > 2385
                acc = acc + 1 if acc > 2380
                acc = 4765 - acc if acc < 2382
                acc = acc + -1 if acc < 2384
                acc = 4769 - acc if acc < 2385
                acc = acc + -359";

            var testAccInput = 2026;
            var testExpected = 3545;
            var testActual = RunAcc(testInput, testAccInput);

            Debug.Assert(testActual == testExpected, $"[1] Expected: {testExpected}, Actual: {testActual}");

            testAccInput = 2026;
            testExpected = 40;
            testActual = RunAccBackwards(testInput, testAccInput);

            Debug.Assert(testActual == testExpected, $"[2] Expected: {testExpected}, Actual: {testActual}");
        }

        private static long RunAcc(string input, long start)
        {
            var acc = start;

            foreach (var line in input.SplitByNewline(shouldTrim: true, shouldExcludeEmpty: true))
            {
                var split = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (split.Length == 9)
                {
                    if (split[7] == "<" && !(acc < long.Parse(split[8])))
                        continue;

                    if (split[7] == ">" && !(acc > long.Parse(split[8])))
                        continue;
                }

                // Find the value between "acc" and an integer
                var value = long.Parse(split[3] == "+" ? split[4] : split[2]);

                if (split[3] == "-")
                    acc = value - acc;
                else
                    acc += value;
            }

            return acc;
        }

        private static long RunAccBackwards(string input, long end)
        {
            var accValues = new List<(long low, long high)>(){ (end, end) };

            foreach (var line in input.SplitByNewline(shouldTrim: true, shouldExcludeEmpty: true).Reverse())
            {
                // For each accValues (our target values for this step),
                // run the commands backwards and make a new list of values
                // for the next step

                // After brute force attempts, I had to change this to ranges
                var newAccValues = new List<(long low, long high)>();

                var split = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var acc in accValues)
                {
                    var (low, high) = acc;
                    var value = long.Parse(split[3] == "+" ? split[4] : split[2]);
                    var (newLow, newHigh) = split[3] == "-" ? (value - high, value - low) : (low - value, high - value);

                    if (split.Length == 9)
                    {
                        var condition = long.Parse(split[8]);

                        // For conditionals, we add a condition where it is not true
                        if (split[7] == "<")
                        {
                            low = Math.Max(low, condition);
                            newHigh = Math.Min(newHigh, condition - 1);
                        }

                        if (split[7] == ">")
                        {
                            newLow = Math.Max(newLow, condition + 1);
                            high = Math.Min(high, condition);
                        }

                        if (low <= high)
                            // This is a valid new range
                            newAccValues.Add((low, high));
                    }

                    if (newLow <= newHigh)
                        newAccValues.Add((newLow, newHigh));
                }

                // Find and merge overlapping values
                newAccValues = [.. newAccValues.OrderBy(itm => itm.low)];

                // Ranges happen here
                // Because a lot of the steps 
                for (int i = 0; i < newAccValues.Count - 1; i++)
                {
                    // Look at the next value to determine if it needs to be removed
                    if (newAccValues[i + 1].low <= newAccValues[i].high + 1)
                    {
                        newAccValues[i] = (newAccValues[i].low, newAccValues[i + 1].high);
                        newAccValues.RemoveAt(i + 1);

                        // Stay in this index and repeat
                        i--;
                    }
                }

                accValues = newAccValues;
            }

            return accValues.Sum(itm => itm.high - itm.low + 1);
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0011019
            return RunAcc(Input, 2026).ToString();
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.2903712
            return RunAccBackwards(Input, 2026).ToString();
        }
    }
}

