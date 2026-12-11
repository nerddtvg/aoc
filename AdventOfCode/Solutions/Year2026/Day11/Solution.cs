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

            foreach(var line in input.SplitByNewline(shouldTrim: true, shouldExcludeEmpty: true))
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
                var value = long.Parse(split[2][0] == 'a' ? split[4] : split[2]);

                if (split[3] == "-")
                {
                    if (split[2][0] == 'a')
                        acc -= value;
                    else
                        acc = value - acc;
                }
                else
                    acc += value;
            }

            return acc;
        }

        private static int RunAccBackwards(string input, long end)
        {
            var accValues = new HashSet<long>(){ end };

            foreach (var line in input.SplitByNewline(shouldTrim: true, shouldExcludeEmpty: true).Reverse())
            {
                // For each accValues (our target values for this step),
                // run the commands backwards and make a new list of values
                // for the next step
                var newAccValues = new HashSet<long>();

                var split = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var acc in accValues)
                {
                    if (split.Length == 9)
                    {
                        // For conditionals, we add a condition where it is not true
                        if (split[7] == "<" && !(acc < long.Parse(split[8])))
                            newAccValues.Add(acc);

                        if (split[7] == ">" && !(acc > long.Parse(split[8])))
                            newAccValues.Add(acc);
                    }

                    // Find the value between "acc" and an integer
                    var value = long.Parse(split[2][0] == 'a' ? split[4] : split[2]);
                    long desiredValue = 0;

                    if (split[3] == "-")
                    {
                        if (split[2][0] == 'a')
                            desiredValue = acc + value;
                        else
                            desiredValue = value - acc;
                    }
                    else
                        desiredValue = acc - value;

                    // If this was a conditional, we have to make sure we can meet that condition
                    if (split.Length == 9)
                    {
                        if (split[7] == "<" && !(desiredValue < long.Parse(split[8])))
                            continue;

                        if (split[7] == ">" && !(desiredValue > long.Parse(split[8])))
                            continue;
                    }

                    newAccValues.Add(desiredValue);
                }

                accValues = newAccValues;
            }

            return accValues.Count;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0011019
            return RunAcc(Input, 2026).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return RunAccBackwards(Input, 2026).ToString();
        }
    }
}

