using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day04 : ASolution
    {

        public Day04() : base(04, 2026, "Perilous Pier")
        {
            (string input, int length)[] assertions = [
                ("rgbrgbrgbr", 3),
                ("?rv", 2),
                ("o??v???y", 5),
                ("??bg?v??", 4),
                ("??b?????", 1),
                ("???", 1)
            ];

            foreach((var input, var length) in assertions)
            {
                var answer = FindPatternLength(input);
                Debug.Assert(length == answer, $"Expected: {length}, Actual: {answer}, Input: {input}");
            }
        }

        private static int FindPatternLength(string input)
        {
            // Not identifying the actual pattern, just the length
            // This means we only need to check if characters _could_ match
            for (int length = 1; length <= input.Length; length++)
            {
                // If length is 1, then every character must be ? or c
                // If length is anything else, we check multiples

                var tempInput = input.ToCharArray();

                // We only have to check if the pattern that repeats is valid, start at length
                for (int idx=length-1; idx<tempInput.Length; idx++)
                {
                    // If the pattern character is ?, replace it with the first instance
                    // so we can compare the rest of the characters
                    if (tempInput[idx % length] == '?') tempInput[idx % length] = tempInput[idx];

                    // ? is wildcard, allow it
                    // Unmatched character
                    if (tempInput[idx] != '?' && tempInput[idx] != tempInput[idx % length]) break;

                    // Matched character
                    // If we have reached the end, that's our minimum length
                    if (idx == tempInput.Length - 1)
                        return length;
                }
            }

            return 0;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0070582
            return Input.SplitByNewline().Sum(FindPatternLength).ToString();
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0165484
            return FindPatternLength(Input.Replace("\n", "").Replace("\r", "")).ToString();
        }
    }
}

