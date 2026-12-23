// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Modio.Core.Mind;
using Modio.Measure;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The route simulator. Use: Simulator --level Level_1 a.log --runs 300 [--home x,y,z] [--carry] [--seed number] [--off rows,forward,room,early,doors,straight], or Simulator --check a.log b.log
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Program {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const string USE = "Use: Simulator --level <name> <log> [--runs <number>] [--home <across>,<up>,<ahead>] [--carry] [--seed <number>] [--off rows,forward,room,early,doors,straight]\n     Simulator --check <log> <log> ...";

        /// <summary>How many runs are made when no number is given.</summary>
        const int RUNS = 300;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Makes the runs of a level and writes the report, or checks logs of the PC.</summary>
        public static int Main(string[] words) {
            string name = "", log = "";
            int runs = RUNS;
            float[]? home = null;
            bool carry = false;
            uint? seed = null;
            NextMove.Rules off = NextMove.Rules.None;
            var checks = new List<string>();
            for (int at = 0; at < words.Length; at++) {
                switch (words[at]) {
                    case "--level" when at + 2 < words.Length:
                        name = words[++at];
                        log = words[++at];
                        break;
                    case "--runs" when at + 1 < words.Length:
                        runs = int.Parse(words[++at], CultureInfo.InvariantCulture);
                        break;
                    case "--home" when at + 1 < words.Length:
                        home = Array.ConvertAll(words[++at].Split(','), part => float.Parse(part, CultureInfo.InvariantCulture));
                        break;
                    case "--seed" when at + 1 < words.Length:
                        seed = uint.Parse(words[++at], CultureInfo.InvariantCulture);
                        break;
                    case "--off" when at + 1 < words.Length && Enum.TryParse(words[at + 1], ignoreCase: true, out off):
                        at++;
                        break;
                    case "--carry":
                        carry = true;
                        break;
                    case "--check":
                        checks.AddRange(words[(at + 1)..]);
                        at = words.Length;
                        break;
                    default:
                        Console.Error.WriteLine(USE);
                        return 1;
                }
            }
            if (log.Length == 0 && checks.Count == 0) {
                Console.Error.WriteLine(USE);
                return 1;
            }
            try {
                return checks.Count > 0 ? check(logs: checks) : make(name: name, log: log, runs: runs, home: home, carry: carry, seed: seed, off: off);
            } catch (InvalidDataException error) {
                Console.Error.WriteLine(error.Message);
                return 1;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Makes the runs of a level, or the one run of a seed, move by move.</summary>
        static int make(string name, string log, int runs, float[]? home, bool carry, uint? seed, NextMove.Rules off) {
            RouteWorld world = RouteLog.World(name: log, lines: File.ReadAllLines(log), home: home);
            if (seed != null) {
                write(world: world, seed: seed.Value, off: off);
                return 0;
            }
            var level = new RouteLevel(name: name, cells: world.Cells) { Off = off };
            level.Make(world: world, runs: runs, carry: carry);
            Console.Write(level.Report());
            return 0;
        }

        /// <summary>Writes one run, move by move.</summary>
        static void write(RouteWorld world, uint seed, NextMove.Rules off) {
            var run = new RouteRun(world: world, mind: RouteLevel.MindOf(seed: seed), off: off);
            run.Go();
            Console.WriteLine(RouteLevel.WARNING);
            for (int at = 0; at < run.Moves; at++) {
                RouteMove move = run.MoveAt(index: at);
                world.Tree.Middle(leaf: move.Step.Leaf, x: out float x, z: out float z);
                Console.WriteLine((at + 1) + " row " + move.Row + " tops " + move.Tops + " " + move.Step.Move + " leaf " + move.Step.Leaf + " at " + x.ToString("0.00", CultureInfo.InvariantCulture) + ","
                    + world.Tree.LowUp(leaf: move.Step.Leaf).ToString("0.00", CultureInfo.InvariantCulture) + "," + z.ToString("0.00", CultureInfo.InvariantCulture));
            }
            Console.WriteLine(run.Reached ? "home" : "not there");
        }

        /// <summary>Checks each log, and gives 0 when every pick of every log is the same.</summary>
        static int check(List<string> logs) {
            bool same = true;
            foreach (string log in logs) {
                var check = new LogCheck(name: log, lines: File.ReadAllLines(log));
                same &= check.Same;
                Console.WriteLine(log + ": " + check.Picks + " picks the same" + (check.Same ? ", all of them" : ", then at record " + check.FirstOther + " " + check.Words));
            }
            return same ? 0 : 1;
        }
    }
}
