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

        public Day05() : base(05, 2026, "Rhythmic Factory")
        {
            var totalInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";
            var totalResult = GetPermutationResult(totalInput);
            var totalExpected = 4268;
            Debug.Assert(totalResult == totalExpected, $"[1] Expected: {totalExpected}, Actual: {totalResult}, Input: {totalInput}");

            totalResult = GetPermutationResult(totalInput, 2);
            totalExpected = 35332647;
            Debug.Assert(totalResult == totalExpected, $"[2] Expected: {totalExpected}, Actual: {totalResult}, Input: {totalInput}");
        }

        /// <summary>
        /// Performs an individual <paramref name="operation"/> with a current value from <paramref name="input"/>
        /// </summary>
        private static int PerformOperation(string operation, int input)
        {
            // Everything is single digits so it makes array length assumptions easy

            if (operation == "[oct]")
            {
                // Octal
                var power = 0;
                int newValue = 0;

                while (input > 0)
                {
                    newValue += input % 8 * (int)Math.Pow(10, power++);
                    input /= 8;
                }

                return newValue;
            }

            if (operation == "[bksp]")
            {
                return input / 10;
            }

            if (operation[1] == '*')
            {
                // Must convert to string to prevent using char integer value
                return input * (operation[2] - 48);
            }

            if (operation[1] == '/')
            {
                // Must convert to string to prevent using char integer value
                return input / (operation[2] - 48);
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
                return Convert.ToInt32(input.ToString().Replace(operation[1], operation[4]));
            }

            throw new Exception($"Invalid operation: {operation}");
        }

        /// <summary>
        /// Takes a single line of puzzle <paramref name="input"/> and uses PerformOperation to calculate the result for each level.
        /// The distinct, individual values are added together for a result.
        /// </summary>
        protected static int GetPermutationResult(string input, int part = 1)
        {
            var outputs = new HashSet<int>();

            var memory = new List<int>() { 0 };

            // Parse the operations
            string[] rawOperations = input.Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            // After a bad attempt at brute forcing with shortcuts, I realized I need to work the tech tree upwards
            // If we track what numbers we get on each increment up, we can figure out when we stop adding more values
            int maxDepth = part == 1 ? 3 : int.MaxValue;
            for(int depth = 1; depth <= maxDepth; depth++)
            {
                // Each time, we start with memory
                var newMemory = new List<int>();

                // Then we press every button possible and record the result
                foreach (var starting in memory)
                {
                    foreach (var operation in rawOperations)
                    {
                        var result = PerformOperation(operation, starting);

                        // Cannot be a 5-digit number or larger
                        if (result >= 10000) continue;

                        // Save for next time
                        if (result > 0 && outputs.Add(result))
                        {
                            newMemory.Add(result);
                        }
                    }
                }

                if (newMemory.Count == 0) break;

                // Next round!
                memory = newMemory;
            }

            return outputs.Sum();
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0045407
            // Time: 00:00:00.0002766 (rewrite with Part 2)
            return GetPermutationResult(Input).ToString();
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0115270
            return GetPermutationResult(Input, 2).ToString();
        }
    }
}

