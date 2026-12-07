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

        private Dictionary<string, (InstructionType type, int x, int y, string pointA, string pointB)> instructions = [];
        private readonly string start = "SHOVEL";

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

            LoadInstructions(testInput);
            var answer = ToStringAnswer(GetPoint(start));

            Debug.Assert(answer == "10185,13797", $"Expected: 10185,13797, Actual: {answer}");
        }

        private static string ToStringAnswer((int x, int y) pt) => $"{pt.x},{pt.y}";

        private void LoadInstructions(string input)
        {
            instructions = [];

            input.SplitByNewline(shouldTrim: true)
                .ForEach(line =>
                {
                    var split = line.Split(' ');

                    if (split[2] == "between")
                    {
                        instructions.Add(split[0], (InstructionType.Between, 0, 0, split[3], split[5]));
                    }
                    else if (split[2] == "at")
                    {
                        var split2 = split[3].Split(',');
                        instructions.Add(split[0], (InstructionType.Point, int.Parse(split2[0]), int.Parse(split2[1]), string.Empty, string.Empty));
                    }
                    else
                    {
                        var split2 = split[2].Split(',');
                        instructions.Add(split[0], (InstructionType.Relative, int.Parse(split2[0]), int.Parse(split2[1]), split[4], string.Empty));
                    }
                });
        }

        private (int x, int y) GetPoint(string key)
        {
            var instruction = instructions[key];

            if (instruction.type == InstructionType.Point)
                return (instruction.x, instruction.y);

            if (instruction.type == InstructionType.Between)
            {
                var a = GetPoint(instruction.pointA);
                var b = GetPoint(instruction.pointB);

                return ((b.x - a.x) / 2 + a.x, (b.y - a.y) / 2 + a.y);
            }

            if (instruction.type == InstructionType.Relative)
            {
                var a = GetPoint(instruction.pointA);

                return a.Add((instruction.x, instruction.y));
            }

            throw new Exception("Invalid instruction");
        }

        protected override string? SolvePartOne()
        {
            LoadInstructions(Input);
            return ToStringAnswer(GetPoint(start));
        }

        protected override string? SolvePartTwo()
        {
            return string.Empty;
        }
    }
}

