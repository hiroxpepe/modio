// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Modio.Core;
using Modio.Core.World;
using Modio.Measure;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Many runs of one level, and what they tell (docs/route_sim_spec.md 4).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteLevel {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many runs are one group, as on the PC (docs/modio_spec.md 13.61.3), how many starts the mind has, and how many of the first moves are looked at.</summary>
        const int GROUP = 3, ENTRIES = 4, FIRST_MOVES = 5;

        /// <summary>The highest row of 13.4.5 that a move is picked from.</summary>
        const int ROWS = 10;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The first line of each report.</summary>
        public const string WARNING = "choices only: every move is taken as done; the aim is read on the PC";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly string _name;
        readonly PlaneCells _cells;
        readonly List<RouteFacts> _runs = new List<RouteFacts>();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the level, with no run in it.</summary>
        public RouteLevel(string name, PlaneCells cells) {
            _name = name;
            _cells = cells;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The runs, in order.</summary>
        public IReadOnlyList<RouteFacts> Runs => _runs;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The seed of a run from its number: its bits are mixed, so that the start of the mind, which goes by the last two bits, comes by chance
        /// and not in turn (docs/route_sim_spec.md 3 row 4). Never 0.
        /// </summary>
        public static uint SeedOf(int number) {
            uint seed = (uint)(Chance.Unit(seed: 1u, cell: number, step: 1) * 4294967296.0);
            return seed == 0u ? 1u : seed;
        }

        /// <summary>The mind of a first run of a play, as SharedMind.Begin makes it.</summary>
        public static StubMind MindOf(uint seed) {
            var mind = new StubMind { Seed = seed };
            mind.Start(entry: (int)(seed & 3u));
            return mind;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Makes the runs with the numbers from 1. With carry, one mind goes through all of them.</summary>
        public void Make(RouteWorld world, int runs, bool carry) {
            StubMind? kept = null;
            for (int number = 1; number <= runs; number++) {
                uint seed = SeedOf(number: number);
                StubMind mind = carry && kept != null ? kept : MindOf(seed: seed);
                mind.Seed = seed;
                kept = mind;
                var run = new RouteRun(world: world, mind: mind);
                run.Go();
                Add(run: new RouteFacts(number: number, seed: seed, run: run));
            }
        }

        /// <summary>Puts in one run.</summary>
        public void Add(RouteFacts run) {
            _runs.Add(run);
        }

        /// <summary>The middle one of the three pairs of each group of three runs, in order. The runs left over are not in it.</summary>
        public List<float> Groups(IReadOnlyList<RouteFacts> runs) {
            var groups = new List<float>();
            for (int first = 0; first + GROUP <= runs.Count; first += GROUP) {
                groups.Add(LevelRuns.MiddleOf(numbers: new List<float> {
                    different(one: runs[first], two: runs[first + 1]), different(one: runs[first], two: runs[first + 2]), different(one: runs[first + 1], two: runs[first + 2])
                }));
            }
            return groups;
        }

        /// <summary>For the move with the number from 0: how many in 100 of the runs that have it go to the top that is gone to the most; tops is how many tops there were to pick from, in the mean.</summary>
        public float StartOf(int move, out float tops) {
            List<RouteMove> moves = _runs.Where(run => run.Moves.Length > move).Select(run => run.Moves[move]).ToList();
            tops = moves.Count == 0 ? 0f : (float)moves.Average(each => each.Tops);
            return moves.Count == 0 ? 0f : 100f * moves.GroupBy(each => each.Top).Max(group => group.Count()) / moves.Count;
        }

        /// <summary>The report (docs/route_sim_spec.md 4).</summary>
        public string Report(bool is_checked = false) {
            var text = new StringBuilder();
            text.AppendLine(WARNING);
            if (!is_checked) {
                text.AppendLine("not checked against the PC");
            }
            if (_runs.Count == 0) {
                return text.AppendLine(_name + " no runs").ToString();
            }
            text.AppendLine(_name + " " + summary(runs: _runs));
            for (int move = 0; move < FIRST_MOVES; move++) {
                float part = StartOf(move: move, tops: out float tops);
                text.AppendLine("   move " + (move + 1) + ": " + say(value: part, form: "0") + " in 100 go to one top, of " + say(value: tops, form: "0.0") + " to pick from");
            }
            int all = _runs.Sum(run => run.Moves.Length);
            text.Append("   rows");
            for (int row = 1; row <= ROWS; row++) {
                int count = _runs.Sum(run => run.Moves.Count(each => each.Row == row));
                if (count > 0) {
                    text.Append(" | ").Append(row).Append(": ").Append(say(value: 100f * count / all, form: "0.0"));
                }
            }
            text.AppendLine();
            text.AppendLine("   gone over again: " + say(value: 100f * LevelRuns.MiddleOf(numbers: _runs.Select(run => run.Again).ToList()), form: "0") + " in 100 of the area, in the middle run");
            for (int entry = 0; entry < ENTRIES; entry++) {
                List<RouteFacts> runs = _runs.Where(run => run.Entry == entry).ToList();
                if (runs.Count > 0) {
                    text.AppendLine("   mind " + (entry + 1) + ": " + summary(runs: runs));
                }
            }
            RouteFacts most = _runs.OrderByDescending(run => run.Moves.Length).First();
            text.AppendLine("   the most moves: run " + most.Number + " seed " + most.Seed + (most.Reached ? "" : " not there, last leaf " + most.LastLeaf) + " rows " + string.Join(" ", most.Moves.Select(each => each.Row)));
            foreach (RouteFacts run in _runs.Where(run => !run.Reached)) {
                text.AppendLine("   not there: run " + run.Number + " seed " + run.Seed + " moves " + run.Moves.Length + (run.Moves.Length == RouteRun.MOST_MOVES ? " a loop" : "") + " last leaf " + run.LastLeaf);
            }
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A number as the report writes it.</summary>
        static string say(float value, string form) {
            return value.ToString(form, CultureInfo.InvariantCulture);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>How much two runs are different, by the panels.</summary>
        float different(RouteFacts one, RouteFacts two) {
            return PanelPath.Difference(cells: _cells, first: one.Path, second: two.Path);
        }

        /// <summary>Home, the moves and the groups of some runs, in one line.</summary>
        string summary(IReadOnlyList<RouteFacts> runs) {
            List<float> moves = runs.Select(run => (float)run.Moves.Length).ToList();
            List<float> groups = Groups(runs: runs);
            string group_text = groups.Count == 0 ? "none" : say(value: 100f * groups.Count(each => each >= PanelPath.DIFFERENT) / groups.Count, form: "0")
                + " in 100 of " + groups.Count + " groups, the middle group " + say(value: LevelRuns.MiddleOf(numbers: groups), form: "0.00");
            return "runs " + runs.Count + " | home " + runs.Count(run => run.Reached) + " | moves " + say(value: moves.Min(), form: "0") + " " + say(value: LevelRuns.MiddleOf(numbers: moves), form: "0") + " " + say(value: moves.Max(), form: "0")
                + " | different by 0.75 or more: " + group_text;
        }
    }
}
