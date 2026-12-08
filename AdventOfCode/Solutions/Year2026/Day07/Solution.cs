using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

using System.Linq;
using System.Diagnostics;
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

        private readonly string startp1 = "SHOVEL";
        private readonly string startp2 = "X";

        private (int x, int y) p1Answer;
        private (int x, int y) p2Answer;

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

            (p1Answer, p2Answer) = ProcessPuzzle(testInput, false);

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

        private ((int x, int y) p1, (int x, int y) p2) ProcessPuzzle(string input, bool fullPuzzle = true)
        {
            // Load as a list
            var instructions = input
                .SplitByNewline(shouldTrim: true)
                .Select(ParseInstructionLine)
                .GroupBy(i => i.key)
                .ToDictionary(i => i.Key, i => i.Select(t => t.instruction).ToList());

            // Get all possible points, some exist only inside the formulas
            var keys = instructions.Keys
                .Union(instructions.Values.SelectMany(i => i.SelectMany(instruction => (string[])[instruction.pointA, instruction.pointB])))
                .Where(str => !string.IsNullOrEmpty(str))
                .ToArray();

            // The Z3 context
            using var context = new Context();

            // The optimizer / solver instance
            var optimizer = context.MkOptimize();

            // Variables to hold all of the x, y coordinates
            var xCoords = keys.Select(key => (key, value: context.MkIntConst($"x{key}"))).ToDictionary();
            var yCoords = keys.Select(key => (key, value: context.MkIntConst($"y{key}"))).ToDictionary();

            instructions.ForEach(instructionSet =>
            {
                instructionSet.Value.ForEach(instruction =>
                {
                    // The point on the left side of: X is ...
                    // We include all of the derivative equations as well
                    var key = instructionSet.Key;

                    switch (instruction.type)
                    {
                        case InstructionType.Point:
                            optimizer.Add(
                                context.MkEq(
                                    xCoords[key],
                                    context.MkInt(instruction.x)
                                )
                            );

                            optimizer.Add(
                                context.MkEq(
                                    yCoords[key],
                                    context.MkInt(instruction.y)
                                )
                            );
                            break;

                        case InstructionType.Relative:
                            {
                                optimizer.Add(
                                    context.MkEq(
                                        xCoords[key],
                                        context.MkAdd(
                                            xCoords[instruction.pointA],
                                            context.MkInt(instruction.x)
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        yCoords[key],
                                        context.MkAdd(
                                            yCoords[instruction.pointA],
                                            context.MkInt(instruction.y)
                                        )
                                    )
                                );
                            }
                            break;

                        case InstructionType.Between:
                            // Z is between A and B
                            // Zx = ((Bx - Ax) / 2) + Ax
                            // Zy = ((By - Ay) / 2) + Ay
                            // Ax = 2 * Zx - Bx
                            // Ay = 2 * Zy - By
                            // Bx = 2 * Zx - Ax
                            // By = 2 * Zy - Ay
                            {
                                optimizer.Add(
                                    context.MkEq(
                                        xCoords[key],
                                        context.MkAdd(
                                            context.MkDiv(
                                                context.MkSub(
                                                    xCoords[instruction.pointB],
                                                    xCoords[instruction.pointA]
                                                ),
                                                context.MkInt(2)
                                            ),
                                            xCoords[instruction.pointA]
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        yCoords[key],
                                        context.MkAdd(
                                            context.MkDiv(
                                                context.MkSub(
                                                    yCoords[instruction.pointB],
                                                    yCoords[instruction.pointA]
                                                ),
                                                context.MkInt(2)
                                            ),
                                            yCoords[instruction.pointA]
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        xCoords[instruction.pointA],
                                        context.MkSub(
                                            context.MkMul(
                                                context.MkInt(2),
                                                xCoords[key]
                                            ),
                                            xCoords[instruction.pointB]
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        yCoords[instruction.pointA],
                                        context.MkSub(
                                            context.MkMul(
                                                context.MkInt(2),
                                                yCoords[key]
                                            ),
                                            yCoords[instruction.pointB]
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        xCoords[instruction.pointB],
                                        context.MkSub(
                                            context.MkMul(
                                                context.MkInt(2),
                                                xCoords[key]
                                            ),
                                            xCoords[instruction.pointA]
                                        )
                                    )
                                );

                                optimizer.Add(
                                    context.MkEq(
                                        yCoords[instruction.pointB],
                                        context.MkSub(
                                            context.MkMul(
                                                context.MkInt(2),
                                                yCoords[key]
                                            ),
                                            yCoords[instruction.pointA]
                                        )
                                    )
                                );
                            }
                            break;
                    }
                });
            });

            // If we let this go, it will find every possible solution forever until 2^32 attempts
            // Bounds found from original part 1 answer, include range valid for test data
            optimizer.Add(context.MkGt(xCoords[startp1], context.MkInt(10000)));
            optimizer.Add(context.MkGt(yCoords[startp1], context.MkInt(10000)));
            optimizer.Add(context.MkLe(xCoords[startp1], context.MkInt(20000)));
            optimizer.Add(context.MkLe(yCoords[startp1], context.MkInt(20000)));

            var minimizeX1 = optimizer.MkMinimize(xCoords[startp1]);
            var minimizeY1 = optimizer.MkMinimize(yCoords[startp1]);
            Optimize.Handle minimizeX2 = default!;
            Optimize.Handle minimizeY2 = default!;

            if (fullPuzzle)
            {
                minimizeX2 = optimizer.MkMinimize(xCoords[startp2]);
                minimizeY2 = optimizer.MkMinimize(yCoords[startp2]);
            }

            if (optimizer.Check() != Status.SATISFIABLE)
                throw new Exception();

            // The debug input does not include part 2
            if (fullPuzzle)
                return (
                    (
                        int.Parse($"{minimizeX1.Lower}"),
                        int.Parse($"{minimizeY1.Lower}")
                    ),
                    (
                        int.Parse($"{minimizeX2.Lower}"),
                        int.Parse($"{minimizeY2.Lower}")
                    )
                );
            else
                return (
                    (
                        int.Parse($"{minimizeX1.Lower}"),
                        int.Parse($"{minimizeY1.Lower}")
                    ),
                    (0, 0)
                );
        }

        protected override string? SolvePartOne()
        {
            // Original Time: 00:00:00.0026643
            // Z3 Rewrite Time: 00:00:00.2614799
            (p1Answer, p2Answer) = ProcessPuzzle(Input);
            return ToStringAnswer(p1Answer);
        }

        protected override string? SolvePartTwo()
        {
            // Time: 00:00:00.0002550 (Z3 processes once)
            return ToStringAnswer(p2Answer);
        }
    }
}

