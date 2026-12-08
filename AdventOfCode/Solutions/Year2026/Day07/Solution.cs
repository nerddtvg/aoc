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
        private Dictionary<string, (int x, int y)> savedPoints = [];
        private Dictionary<string, int> lastCheck = [];
        private HashSet<string> stack = [];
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

        private void AddInstruction(string key, Instruction instruction)
        {
            if (instructions.TryGetValue(key, out var list))
                list.Add(instruction);
            else
                instructions.Add(key, [instruction]);
        }

        private void LoadInstructions(string input)
        {
            instructions = [];
            savedPoints = [];
            stack = [];
            lastCheck = [];

            // Load as a list
            instructions = input
                .SplitByNewline(shouldTrim: true)
                .Select(ParseInstructionLine)
                .GroupBy(i => i.key)
                .ToDictionary(i => i.Key, i => i.Select(t => t.instruction).ToList());

            // Check for some special cases where:
            // A is between B and C
            // A is between C and Z
            // Create new instructions:
            // B is equal to Z
            // Z is equal to B
            instructions
                .Select(item => (item.Key, item.Value.Where(i => i.type == InstructionType.Between).ToList()))
                .Where(item => item.Item2.Count > 1)
                .ToArray() // Modifying within the ForEach
                .ForEach(item =>
                {
                    var betweenPoints = item.Item2.SelectMany(i => (string[])[i.pointA, i.pointB]).Distinct().ToArray();

                    foreach (var possiblePoint in betweenPoints)
                    {
                        if (item.Item2.Count(i => i.pointA == possiblePoint || i.pointB == possiblePoint) > 1)
                        {
                            // This point is shared, identify the other point and make an Equals entry for it
                            var otherPoints = item.Item2
                                .Where(i => i.pointA == possiblePoint || i.pointB == possiblePoint)
                                .SelectMany(i => (string[])[i.pointA, i.pointB])
                                .Where(i => i != possiblePoint)
                                .ToArray();

                            otherPoints.GetAllCombos(2).ForEach(combo => AddInstruction(combo[0], new(InstructionType.Equal, pointA: combo[1])));
                        }
                    }
                });

            // A is x1,y1 from B
            // A is x2,y2 from C
            // Create new instructions:
            // B is equal to C + x2,y2 - x1,y1
            // C is equal to B + x1,y1 - x2,y2
            instructions.Select(item => (item.Key, item.Value.Where(i => i.type == InstructionType.Relative).ToList()))
                .Where(item => item.Item2.Count() > 1)
                .ToArray() // Modifying within the ForEach
                .ForEach(item =>
                {
                    // For every combination of 2 points, add new instructions per the formulas above
                    item.Item2.GetAllCombos(2)
                        .ForEach(combo =>
                        {
                            var B = combo[0];
                            var C = combo[1];

                            AddInstruction(B.pointA, new(InstructionType.Relative, pointA: C.pointA, x: C.x - B.x, y: C.y - B.y));
                            AddInstruction(C.pointA, new(InstructionType.Relative, pointA: B.pointA, x: B.x - C.x, y: B.y - C.y));
                        });
                });
        }

        private (int x, int y)? GetPoint(string key, Instruction instruction)
        {
            if (instruction.type == InstructionType.Point)
            {
                savedPoints.Add(key, (instruction.x, instruction.y));
                Console.WriteLine($"Point: {key}");
                return savedPoints[key];
            }

            if (instruction.type == InstructionType.Equal)
            {
                var a = GetPoint(instruction.pointA);

                if (a.HasValue)
                {
                    Console.WriteLine($"Equal: {key}");
                    savedPoints.Add(key, a.Value);
                    return savedPoints[key];
                }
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

            return null;
        }

        private (int x, int y)? GetPoint(string key, bool stuck = false)
        {
            if (savedPoints.TryGetValue(key, out var point))
            {
                Console.WriteLine($"Cached: {key}");
                return point;
            }

            // Prevent overflows with recursive lookups
            if (stack.Contains(key)) return null;

            // If the known stack has not changed since the last time we tried to look up this value,
            // skip it because there is no new information
            if (lastCheck.TryGetValue(key, out var lastCheckValue))
                if (lastCheckValue == savedPoints.Count)
                    return null;
                else
                    lastCheck[key] = savedPoints.Count;
            else
                lastCheck.Add(key, savedPoints.Count);

            try
            {
                stack.Add(key);

                if (!stuck) Console.WriteLine($"Checking: {key}");

                // We have a set of instructions we can use, try it
                if (instructions.TryGetValue(key, out var keyInstructions))
                {
                    // Try each type
                    foreach (var instruction in keyInstructions)
                    {
                        var attempt = GetPoint(key, instruction);

                        if (attempt.HasValue)
                            return attempt;
                    }
                }

                // No result, let's look for equations that have this value in the operation
                // and try to work backwards
                foreach (var tInstruction in instructions.SelectMany(iList => { var k = iList.Key; return iList.Value.Where(i => i.pointA == key || i.pointB == key).Select(v => (key: k, instruction: v)); }))
                {
                    // Go through and see if we can solve any of these backwards

                    // if (key == "RWFWJK") System.Diagnostics.Debugger.Break();

                    var Z = GetPoint(tInstruction.key, true);
                    if (!Z.HasValue) continue;

                    // How about a Relative result? Work backwards
                    if (tInstruction.instruction.type == InstructionType.Relative)
                    {
                        savedPoints.Add(key, (Z.Value.x - tInstruction.instruction.x, Z.Value.y - tInstruction.instruction.y));
                        return savedPoints[key];
                    }

                    if (tInstruction.instruction.type == InstructionType.Between)
                    {
                        // Z is between A and B == A --> Z --> B => A + (A --> Z) * 2 = B
                        // Z is between B and A == B --> Z --> A => B + (B --> Z) * 2 = A

                        var otherKey = ((string[])[tInstruction.instruction.pointA, tInstruction.instruction.pointB]).First(i => i != key);
                        var otherPoint = GetPoint(otherKey, true);

                        if (otherPoint.HasValue)
                        {
                            savedPoints.Add(key, (Z.Value.x - otherPoint.Value.x + Z.Value.x, Z.Value.y - otherPoint.Value.y + Z.Value.y));
                            return savedPoints[key];
                        }
                    }
                }

                return null;
            }
            finally
            {
                stack.Remove(key);
            }
        }

        protected override string? SolvePartOne()
        {
            // Time: 00:00:00.0026643
            LoadInstructions(Input);
            return ToStringAnswer(GetPoint(start) ?? (0, 0));
        }

        protected override string? SolvePartTwo()
        {
            var a = ToStringAnswer(GetPoint("X") ?? (0, 0));
            Console.WriteLine(string.Join(", ", lastCheck.Keys.Where(k => !savedPoints.ContainsKey(k)).OrderBy(c => c)));
            return a;
        }
    }
}

