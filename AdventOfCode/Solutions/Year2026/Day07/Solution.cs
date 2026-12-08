using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;
using Z3.Linq;
using Microsoft.Z3;


namespace AdventOfCode.Solutions.Year2026
{

    class Day07 : ASolution
    {
        private enum InstructionType
        {
            Point,
            Relative,
            Between,
            Equal
        }

        private class Instruction(InstructionType type, int x = 0, int y = 0, string pointA = "", string pointB = "")
        {
            public InstructionType type = type;

            public int x = x;
            public int y = y;

            public string pointA = pointA;
            public string pointB = pointB;
        }

        private Dictionary<string, List<Instruction>> instructions = [];
        private readonly string startp1 = "SHOVEL";
        private readonly string startp2 = "X";

        private (int x, int y) p1Answer;
        private (int x, int y) p2Answer;

        public sealed class Solver
        {
            public required int[] X { get; set; }
            public required int[] Y { get; set; }
        }

        public Day07() : base(07, 2026, "Lava Flows")
        {
            var testInput = @"
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B";

            (p1Answer, p2Answer) = LoadInstructions(testInput);

            Debug.Assert(ToStringAnswer(p1Answer) == "10185,13797", $"Expected: 10185,13797, Actual: {p1Answer}");
        }

        private static string ToStringAnswer((int x, int y) pt) => $"{pt.x},{pt.y}";

        private static (string key, Instruction instruction) ParseInstructionLine(string line)
        {
            var split = line.Split(' ');

            if (split[2] == "between")
            {
                return (split[0], new(InstructionType.Between, pointA: split[3], pointB: split[5]));
            }
            else if (split[2] == "at")
            {
                var split2 = split[3].Split(',');
                return (split[0], new(InstructionType.Point, x: int.Parse(split2[0]), y: int.Parse(split2[1])));
            }
            else
            {
                var split2 = split[2].Split(',');
                return (split[0], new(InstructionType.Relative, x: int.Parse(split2[0]), y: int.Parse(split2[1]), pointA: split[4]));
            }
        }

        private ((int x, int y) p1, (int x, int y) p2) LoadInstructions(string input)
        {
            instructions = [];

            // Load as a list
            instructions = input
                .SplitByNewline(shouldTrim: true)
                .Select(ParseInstructionLine)
                .GroupBy(i => i.key)
                .ToDictionary(i => i.Key, i => i.Select(t => t.instruction).ToList());

            // Get all possible points, some exist only inside the formulas
            var keys = instructions.Keys
                .Union(instructions.Values.SelectMany(i => i.SelectMany(instruction => (string[])[instruction.pointA, instruction.pointB])))
                .Where(str => !string.IsNullOrEmpty(str))
                .Select((key, idx) => (key, value: idx)) // Populate a static array with known indicies for later
                .ToDictionary();

            using var context = new Z3Context();
            var theorem = context.NewTheorem(new Solver { X = new int[keys.Count], Y = new int[keys.Count] });

            instructions.ForEach(instructionSet =>
            {
                instructionSet.Value.ForEach(instruction =>
                {
                    // All of these values must be a directly resolvable variable, no objects or structs

                    // The point on the left side of: X is ...
                    var key = keys[instructionSet.Key];

                    var instructionX = instruction.x;
                    var instructionY = instruction.y;

                    keys.TryGetValue(instruction.pointA, out var pointAKey);
                    keys.TryGetValue(instruction.pointB, out var pointBKey);

                    switch (instruction.type)
                    {
                        case InstructionType.Point:
                            theorem = theorem.Where(t => t.X[key] == instructionX && t.Y[key] == instructionY);
                            break;

                        case InstructionType.Relative:
                            theorem = theorem.Where(t => t.X[key] == instructionX + t.X[pointAKey] && t.Y[key] == instructionY + t.Y[pointAKey]);
                            break;

                        case InstructionType.Between:
                            theorem = theorem.Where(t => t.X[key] == (t.X[pointAKey] + t.X[pointBKey]) / 2 && t.Y[key] == (t.Y[pointAKey] + t.Y[pointBKey]) / 2);
                            break;
                    }
                });
            });

            var solution = theorem.Solve();

            if (solution is null || solution.X is null || solution.Y is null)
                throw new Exception("Unable to solve.");

            return ((solution.X[keys[startp1]], solution.Y[keys[startp1]]), (solution.X[keys[startp2]], solution.Y[keys[startp2]]));
        }

        protected override string? SolvePartOne()
        {
            // Original Time: 00:00:00.0026643
            // Z3 Rewrite Time: 00:00:00.0026643
            (p1Answer, p2Answer) = LoadInstructions(Input);
            return ToStringAnswer(p1Answer);
        }

        protected override string? SolvePartTwo()
        {
            return ToStringAnswer(p2Answer);
        }
    }
}

