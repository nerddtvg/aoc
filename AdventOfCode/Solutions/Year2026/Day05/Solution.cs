using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;
using System.Numerics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day05 : ASolution
    {
        private HashSet<string> shortcuts = [];

        private string[] rawOperations = [];
        private int[] insertDigit = [];

        private int bkspIdx = -1;

        public Day05() : base(05, 2026, "Rhythmic Factory")
        {
            (string input, ulong expected)[] assertions = [
                ("", 0),
                ("[9] [oct] [bksp]", 1),
                ("[9] [/2] [/2]", 2),
                ("[9] [/2]", 4),
                ("[9] [oct] [/2]", 5),
                ("[9] [*9] [bksp]", 8),
                ("[9]", 9),
                ("[9] [oct]", 11),
                ("[9] [oct] [oct]", 13),
                ("[9] [/2] [*9]", 36),
                ("[9] [*9] [/2]", 40),
                ("[9] [9] [/2]", 49),
                ("[9] [*9]", 81),
                ("[9] [*9] [1->9]", 89),
                ("[9] [9]", 99),
                ("[9] [oct] [9]", 119),
                ("[9] [*9] [oct]", 121),
                ("[9] [9] [oct]", 143),
                ("[9] [*9] [*9]", 729),
                ("[9] [*9] [9]", 819),
                ("[9] [9] [*9]", 891),
                ("[9] [9] [9]", 999)
            ];

            foreach ((var input, var expected) in assertions)
            {
                var test = GetResult(input);

                Debug.Assert(test == expected, $"Expected: {expected}, Actual: {test}, Input: {input}");
            }

            // Check the permutation logic
            var totalInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";
            var totalResult = GetPermutationResult(totalInput);
            var totalExpected = (ulong)4268;
            Debug.Assert(totalResult == totalExpected, $"[1] Expected: {totalExpected}, Actual: {totalResult}, Input: {totalInput}");

            totalResult = GetPermutationResult(totalInput, 2);
            totalExpected = (ulong)35332647;
            Debug.Assert(totalResult == totalExpected, $"[2] Expected: {totalExpected}, Actual: {totalResult}, Input: {totalInput}");
        }

        /// <summary>
        /// Takes a line of <paramref name="operations"/> separated by spaces and determines the result.
        /// </summary>
        private ulong GetResult(string operations) => GetResult(GetOperations(operations));

        /// <summary>
        /// Takes a split line of operations of varying lengths and determines the result.
        /// </summary>
        private ulong GetResult(string[] operations, int part = 1)
        {
            ulong result = 0;

            // Part 2 has hundreds of millions of results
            // We will use known operations left to help shortcut the process

            for (int i = 0; i < operations.Length; i++)
            {
                var operation = operations[i];

                // Pressing backspace after adding a digit is a useless action
                // And we will always have a version of this same operation string
                // that is shorter to take its place
                if (i > 0 && i == bkspIdx && insertDigit.Contains(i - 1))
                {
                    return 0;
                }

                // Shortcut: If we add a digit and then bksp, skip ahead

                // Key: {result}-{join(operations)} => tResult
                var key = $"{result}-{string.Join('-', operations[i..])}";

                if (shortcuts.Contains(key))
                {
                    // We already have this result and we only care about distinct results
                    return 0;
                }

                // Otherwise save this key to keep the final result
                shortcuts.Add(key);

                var tResult = PerformOperation(operation, result);

                // Part 2 restriction: No 5 digit numbers
                if (part == 1 || tResult < 10000) result = tResult;
            }

            return result;
        }

        /// <summary>
        /// Splits a line of <paramref name="input"/> by spaces and returns and array of individual operations.
        /// </summary>
        private static string[] GetOperations(string input) => [.. input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

        /// <summary>
        /// Performs an individual <paramref name="operation"/> with a current value from <paramref name="input"/>
        /// </summary>
        private static ulong PerformOperation(string operation, ulong input)
        {
            // Everything is single digits so it makes array length assumptions easy

            if (operation == "[oct]")
            {
                // Octal
                var octal = string.Empty;
                while (input > 0)
                {
                    octal += (input % 8).ToString();
                    input /= 8;
                }

                if (octal.Length == 0) return 0;

                return Convert.ToUInt64(octal.Reverse());
            }

            if (operation == "[bksp]")
            {
                return input / 10;
            }

            if (operation[1] == '*')
            {
                // Must convert to string to prevent using char integer value
                return input * ((ulong)operation[2] - 48);
            }

            if (operation[1] == '/')
            {
                // Must convert to string to prevent using char integer value
                return input / ((ulong)operation[2] - 48);
            }

            if (operation.Length == 3)
            {
                // No arrow
                // Just a number in brackets
                return (input * 10) + operation[1] - 48;
            }

            if (operation.Length == 6)
            {
                // Arrow with single digits
                return Convert.ToUInt64(input.ToString().Replace(operation[1], operation[4]));
            }

            throw new Exception($"Invalid operation: {operation}");
        }

        /// <summary>
        /// Faster to refer to operations by indexing
        /// </summary>
        /// <param name="length"></param>
        /// <param name="depth"></param>
        /// <returns></returns>
        protected IEnumerable<int[]> GetIndexes(int length, int maxDepth, int depth)
        {
            for (int i = 0; i < length; i++)
                // Return our instance first, then add more if there is room
                yield return new int[] { i };

            // Split into two loops so the end result is always shortest operation strings first
            if (depth < maxDepth - 1)
                foreach (var ret in GetIndexes(length, maxDepth, depth + 1))
                    for (int i = 0; i < length; i++)
                    {
                        // // If we are adding a digit and thenk bksp, then this is not a valid operation
                        // // We will always have one shorter that matches the same remaining button pushes
                        // if (insertDigit.Contains(ret[^1]) && i == bkspIdx) continue;

                        yield return [.. ret, i];
                    }
        }

        /// <summary>
        /// Gets permutations of 1, 2, and 3 in length, as split by GetOperations from the given <paramref name="input"/>
        /// </summary>
        protected IEnumerable<string[]> GetPermutations(string input, int part = 1)
        {
            // GetAllCombos treats entries as unique by index, so we need to replicate our array to get all possible values
            rawOperations = [.. GetOperations(input)];

            // We have to always start with a digit, otherwise any other operation always equals zero
            insertDigit = [.. rawOperations
                .Select((op, idx) => (op, idx))
                .Where(itm => itm.op.Length == 3)
                .Select(itm => itm.idx)];

            bkspIdx = rawOperations.IndexOf("[bksp]");

            foreach (var combo in GetIndexes(rawOperations.Length, part == 1 ? 3 : rawOperations.Length * 2, 0))
            {
                // If we start with non-digit, skip it
                if (!insertDigit.Contains(combo[0])) continue;

                yield return combo
                    .Select(idx => rawOperations[idx])
                    .ToArray();
            }
        }

        /// <summary>
        /// Takes a single line of puzzle <paramref name="input"/>, gets possible permutations from GetPermutations, and uses
        /// GetResult to calculate the result for each. The distinct, individual values are added together for a result.
        /// </summary>
        protected ulong GetPermutationResult(string input, int part = 1)
        {
            var outputs = new HashSet<ulong>();
            shortcuts = [];

            var memory = new Dictionary<int, bool>();

            // Get up to 3 button presses (combos(3) + combos(2) + operations)
            // Add only the distinct numbers once (hashset)
            GetPermutations(input, part).ForEach(operations => { /* Console.WriteLine($"{operations.Length}: {string.Join(" ", operations)}"); */ if (outputs.Add(GetResult(operations, part))) { memory[operations.Length] = true; }; });

            return outputs.Sum(o => o) ?? 0;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0045407
            return GetPermutationResult(Input).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
            return GetPermutationResult(Input, 2).ToString();
        }
    }
}

