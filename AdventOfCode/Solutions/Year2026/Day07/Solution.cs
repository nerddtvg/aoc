using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;


namespace AdventOfCode.Solutions.Year2026
{

    class Day07 : ASolution
    {
        private enum InstructionType
        {
            Point,
            Relative,
            Between,
            Double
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
        private Dictionary<string, (int x, int y)> savedPoints = [];
        private readonly string start = "SHOVEL";

        public Day07() : base(07, 2026, "Lava Flows")
        {
            LoadInstructions(Input);

            var testInput = @"
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B";

            LoadInstructions(testInput);
            var answer = ToStringAnswer(GetPoint(start) ?? (0, 0));

            Debug.Assert(answer == "10185,13797", $"Expected: 10185,13797, Actual: {answer}");
        }

        private static string ToStringAnswer((int x, int y) pt) => $"{pt.x},{pt.y}";

        private static (string key, Instruction instruction) ParseInstructionLine(string line)
        {
            var split = line.Split(' ');

            if (split[2] == "between")
            {
                return  (split[0], new(InstructionType.Between, pointA: split[3], pointB: split[5]));
            }
            else if (split[2] == "at")
            {
                var split2 = split[3].Split(',');
                return  (split[0], new(InstructionType.Point, x: int.Parse(split2[0]), y: int.Parse(split2[1])));
            }
            else
            {
                var split2 = split[2].Split(',');
                return (split[0], new(InstructionType.Relative, x: int.Parse(split2[0]), y: int.Parse(split2[1]), pointA: split[4]));
            }
        }

        private void LoadInstructions(string input)
        {
            instructions = [];
            savedPoints = [];

            // Load as a list
            instructions = input
                .SplitByNewline(shouldTrim: true)
                .Select(ParseInstructionLine)
                .GroupBy(i => i.key)
                .ToDictionary(i => i.Key, i => i.Select(t => t.instruction).ToList());
        }

        private (int x, int y)? GetPoint(string key)
        {
            if (savedPoints.TryGetValue(key, out var point))
            {
                Console.WriteLine($"Cached: {key}");
                return point;
            }

            // We have a set of instructions we can use, try it
            if (instructions.TryGetValue(key, out var keyInstructions))
            {
                // Try each type
                foreach (var instruction in keyInstructions)
                {
                    if (instruction.type == InstructionType.Point)
                    {
                        savedPoints.Add(key, (instruction.x, instruction.y));
                        Console.WriteLine($"Point: {key}");
                        return savedPoints[key];
                    }

                    if (instruction.type == InstructionType.Between)
                    {
                        var a = GetPoint(instruction.pointA);
                        var b = GetPoint(instruction.pointB);

                        if (a.HasValue && b.HasValue)
                        {
                            Console.WriteLine($"Between: {key}");
                            savedPoints.Add(key, ((b.Value.x - a.Value.x) / 2 + a.Value.x, (b.Value.y - a.Value.y) / 2 + a.Value.y));
                            return savedPoints[key];
                        }
                    }

                    if (instruction.type == InstructionType.Relative)
                    {
                        var a = GetPoint(instruction.pointA);

                        if (a.HasValue)
                        {
                            Console.WriteLine($"Relative: {key}");
                            savedPoints.Add(key, a.Value.Add((instruction.x, instruction.y)));
                            return savedPoints[key];
                        }
                    }
                }
            }

            // No result, let's look for equations that have this value in the operation
            // and try to work backwards

            // Turns out this was not needed for Part 1

            return null;
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0026643
            LoadInstructions(Input);
            return ToStringAnswer(GetPoint(start) ?? (0, 0));
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

