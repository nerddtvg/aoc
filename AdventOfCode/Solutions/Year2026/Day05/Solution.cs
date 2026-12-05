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
        private static ulong GetResult(string operations) => GetResult(GetOperations(operations));

        /// <summary>
        /// Takes a split line of operations of varying lengths and determines the result.
        /// </summary>
        /// <param name="operations"></param>
        /// <returns></returns>
        private static ulong GetResult(IEnumerable<string> operations)
        {
            ulong result = 0;
            bool first = true;

            var test = operations.ToArray();

            foreach (var operation in test)
            {
                // Short circuit: If the first operation is not pressing the only digit, it is not really valid
                // You could add the digit at the end, but that's the same as pressing it once at the beginning
                if (first && operation.Length != 3) return 0;

                first = false;

                result = PerformOperation(operation, result);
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
        protected static IEnumerable<IEnumerable<string>> GetPermutations(string input)
        {
            // GetAllCombos treats entries as unique by index, so we need to triplicate our array to get all possible values which could be 3 of the same value
            string[] operations = [.. GetOperations(input), .. GetOperations(input), .. GetOperations(input)];

            return operations.Select(op => new string[] { op }).Union(operations.GetAllCombos(2)).Union(operations.GetAllCombos(3));
        }

        /// <summary>
        /// Takes a single line of puzzle <paramref name="input"/>, gets possible permutations from GetPermutations, and uses
        /// GetResult to calculate the result for each. The distinct, individual values are added together for a result.
        /// </summary>
        protected static ulong GetPermutationResult(string input)
        {
            var outputs = new HashSet<ulong>();

            // Get up to 3 button presses (combos(3) + combos(2) + operations)
            // Add only the distinct numbers once (hashset)
            foreach (var operations in GetPermutations(input))
            {
                outputs.Add(GetResult(operations));
            }

            return outputs.Sum(o => o) ?? 0;
        }

        protected override string? SolvePartOne()
        {
            return GetPermutationResult(Input).ToString();
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

