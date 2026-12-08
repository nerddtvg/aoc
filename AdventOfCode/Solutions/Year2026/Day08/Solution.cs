using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day08 : ASolution
    {

        public Day08() : base(08, 2026, "Word Pass")
        {
            var testExpected = "dceacbed";
            var testInput = @"
                Seed: abcde
                Password start: 60
                Password length: 8";
            var testResult = GetPasswordP2(testInput, 1);

            Debug.Assert(testResult == testExpected, $"Expected: {testExpected}, Actual: {testResult}");

            testExpected = "edebcaac";
            testResult = GetPasswordP2(testInput, 2);

            Debug.Assert(testResult == testExpected, $"Expected: {testExpected}, Actual: {testResult}");
        }

        private (string seed, int start, int length) ParseInput(string input)
        {
            var inputLines = input
                .SplitByNewline(shouldTrim: true)
                .Select(line => line.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .ToArray();

            return (inputLines[0][1], int.Parse(inputLines[1][1]), int.Parse(inputLines[2][1]));
        }

        private string GetPasswordP1(string input)
        {
            // Brute force this knowing it will be rewritten for Part 2
            (var password, var start, var length) = ParseInput(input);

            int step = 1;

            do
            {
                // Grab step number of characters starting at step-1
                var selection = password.Substring(step - 1, step).Reverse();
                password += selection;

                step++;
            } while (password.Length < start + length);

            return password.Substring(start - 1, length);
        }
        
        private string GetPasswordP2(string input, int part = 1)
        {
            (var seed, var tStart, var length) = ParseInput(input);

            // Remove one because we are using zero-based indices
            var start = (part == 2 ? 100000000000000 : 0) + tStart - 1;

            // Explanation: https://old.reddit.com/r/adventofcode/comments/1yfoqla/2026_day_8_solutions/19ttbix98utxf/

            // Each extension of the password increases its length by a triangular number
            // seed + 1
            // seed + 1 + 2 = seed + 3
            // seed + 1 + 2 + 3 = seed + 6
            // and so on...
            // Using that, we can determine which "extension" a specific index belongs to
            // and from that, we can determine the source digit and reversal required to
            // retrieve the original seed character

            var password = string.Empty;

            for (var i = 0; i < length; i++)
            {
                // For each character we need:
                // Identify the extension index
                var extensionIndex = start + i;

                do
                {
                    if (extensionIndex < 0) throw new OverflowException();

                    // If we are within the seed, return that character
                    if (extensionIndex < seed.Length)
                    {
                        password += seed[(int)extensionIndex];
                        break;
                    }

                    // Reset to just our extension component
                    extensionIndex -= seed.Length;

                    // Identify the extension this was added in
                    var extension = ((long)Math.Sqrt(8 * extensionIndex + 1) - 1) / 2;

                    // Identify the index from the end
                    var lastIndexFromExtensionFromEnd = extension * (extension + 1) / 2 - extensionIndex;

                    // If we haven't found the character, loop again
                    extensionIndex = 2 * extension + lastIndexFromExtensionFromEnd;
                } while (true);
            }

            return password;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0003348
            // return GetPasswordP2(Input, 1);

            // Attempted with P2 code:
            // Time: 00:00:00.0002325
            return GetPasswordP2(Input, 1);
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0002018
            return GetPasswordP2(Input, 2);
        }
    }
}

