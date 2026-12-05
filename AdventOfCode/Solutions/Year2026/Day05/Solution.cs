using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day05 : ASolution
    {
        private Dictionary<string, ulong> shortcuts = [];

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
            Debug.Assert(totalResult == totalExpected, $"Expected: {totalExpected}, Actual: {totalResult}, Input: {totalInput}");
        }

        /// <summary>
        /// Takes a line of <paramref name="operations"/> separated by spaces and determines the result.
        /// </summary>
        private ulong GetResult(string operations) => GetResult(GetOperations(operations));

        /// <summary>
        /// Takes a split line of operations of varying lengths and determines the result.
        /// </summary>
        private ulong GetResult(IEnumerable<string> operations, int part = 1)
        {
            ulong result = 0;

            // Part 2 has hundreds of millions of results
            // We will use known operations left to help shortcut the process
            // This requires knowing the full enumeration
            var tOperations = operations.ToArray();

            // Keys to save at the end
            var keys = new List<string>();

            for (int i = 0; i < tOperations.Length; i++)
            {
                var operation = tOperations[i];

                // Key: {result}-{join(operations)} => tResult
                var key = $"{result}-{string.Join('-', tOperations[i..])}";

                if (shortcuts.TryGetValue(key, out ulong tResult))
                {
                    return tResult;
                }

                // Otherwise save this key to keep the final result
                keys.Add(key);

                tResult = PerformOperation(operation, result);

                // Part 2 restriction: No 5 digit numbers
                if (part == 1 || tResult < 10000) result = tResult;
            }

            // Save each step as a shortcut
            keys.ForEach(key => shortcuts.Add(key, result));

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
                // Removing the only digit leaves only 0
                if (input < 10) return 0;

                var str = input.ToString();
                return Convert.ToUInt64(str[..(str.Length - 1)]);
            }

            if (operation[1] == '*')
            {
                // Must convert to string to prevent using char integer value
                return input * Convert.ToUInt64($"{operation[2]}");
            }

            if (operation[1] == '/')
            {
                // Must convert to string to prevent using char integer value
                return input / Convert.ToUInt64($"{operation[2]}");
            }

            if (operation.Length == 3)
            {
                // No arrow
                // Just a number in brackets
                return Convert.ToUInt64($"{input}{operation[1]}");
            }

            if (operation.Length == 6)
            {
                // Arrow with single digits
                return Convert.ToUInt64(input.ToString().Replace(operation[1], operation[4]));
            }

            throw new Exception($"Invalid operation: {operation}");
        }

        /// <summary>
        /// Gets permutations of 1, 2, and 3 in length, as split by GetOperations from the given <paramref name="input"/>
        /// </summary>
        protected static IEnumerable<IEnumerable<string>> GetPermutations(string input, int part = 1)
        {
            // GetAllCombos treats entries as unique by index, so we need to replicate our array to get all possible values
            string[] rawOperations = [.. GetOperations(input)];

            if (part == 1)
            {
                foreach (var combo in rawOperations.Select(op => new string[] { op }).Union(((string[])[.. rawOperations, .. rawOperations]).GetAllCombos(2)).Union(((string[])[.. rawOperations, .. rawOperations, .. rawOperations]).GetAllCombos(3)))
                    yield return combo;

                yield break;
            }

            string[] replicatedOperations = new string[rawOperations.Length * rawOperations.Length];
            for (int copy = 0; copy < rawOperations.Length; copy++)
            {
                // Replicate this array as many times as the array is long
                Array.Copy(rawOperations, 0, replicatedOperations, copy * rawOperations.Length, rawOperations.Length);
            }

            // Start with the basic array
            foreach (var op in rawOperations)
                yield return new string[] { op };

            // Now append all array lengths 2 .. Length
            for (int length = 2; length < rawOperations.Length; length++)
                foreach (var combo in replicatedOperations.GetAllCombos(length))
                    yield return combo;
        }

        /// <summary>
        /// Takes a single line of puzzle <paramref name="input"/>, gets possible permutations from GetPermutations, and uses
        /// GetResult to calculate the result for each. The distinct, individual values are added together for a result.
        /// </summary>
        protected ulong GetPermutationResult(string input, int part = 1)
        {
            var outputs = new HashSet<ulong>();

            // Get up to 3 button presses (combos(3) + combos(2) + operations)
            // Add only the distinct numbers once (hashset)
            foreach (var operations in GetPermutations(input, part))
            {
                outputs.Add(GetResult(operations));
            }

            return outputs.Sum(o => o) ?? 0;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0045407
            return GetPermutationResult(Input).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return GetPermutationResult(Input, 2).ToString();
        }
    }
}

