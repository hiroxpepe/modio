// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Modio.Core;
using Modio.Core.Mind;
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

        /// <summary>How many floors are named in the line of what is the same.</summary>
        const int FLOORS = 5;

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

        /// <summary>The rules of the pick that are off in the runs (docs/route_sim_spec.md 11.2).</summary>
        public NextMove.Rules Off { get; set; }

        /// <summary>The floors of the start and of the goal: they are left out of the way between them (docs/route_sim_spec.md 11.3).</summary>
        public HashSet<int> Ends { get; } = new HashSet<int>();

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
            keepEnd(x: world.X, feet: world.Feet, z: world.Z);
            keepEnd(x: world.Goal.X, feet: world.Tree.TopUnder(x: world.Goal.X, z: world.Goal.Z, low: float.MinValue, high: world.Goal.Y), z: world.Goal.Z);
            StubMind? kept = null;
            for (int number = 1; number <= runs; number++) {
                uint seed = SeedOf(number: number);
                StubMind mind = carry && kept != null ? kept : MindOf(seed: seed);
                mind.Seed = seed;
                kept = mind;
                var run = new RouteRun(world: world, mind: mind, off: Off);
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

        /// <summary>For each floor, the part of a run that is the same in the other run of a pair, in the mean over the pairs of the groups (docs/route_sim_spec.md 11.3).</summary>
        public float[] SameOn() {
            var same = new float[_cells.Planes];
            int pairs = 0;
            for (int first = 0; first + GROUP <= _runs.Count; first += GROUP) {
                for (int one = first; one < first + GROUP; one++) {
                    for (int two = one + 1; two < first + GROUP; two++) {
                        pairs++;
                        float least = System.Math.Min(PanelPath.Area(cells: _cells, path: _runs[one].Path), PanelPath.Area(cells: _cells, path: _runs[two].Path));
                        foreach (int cell in _runs[one].Path.Where(cell => least > 0f && _runs[two].Path.Contains(cell))) {
                            same[_cells.Plane(cell: cell)] += _cells.Size(cell: cell) * _cells.Size(cell: cell) / least;
                        }
                    }
                }
            }
            return pairs == 0 ? same : same.Select(each => each / pairs).ToArray();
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
            if (Off != NextMove.Rules.None) {
                text.AppendLine("rules off: " + Off);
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
            int picks = _runs.Sum(run => run.Picks);
            if (picks > 0) {
                text.Append("   tops in a pick");
                for (int cut = 1; cut < RouteRun.CUTS; cut++) {
                    int tops = _runs.Sum(run => run.Cuts[cut]);
                    if (tops > 0) {
                        text.Append(" | ").Append((NextMove.Cut)cut).Append(": ").Append(say(value: (float)tops / picks, form: "0.00"));
                    }
                }
                text.AppendLine();
            }
            text.AppendLine("   gone over again: " + say(value: 100f * LevelRuns.MiddleOf(numbers: _runs.Select(run => run.Again).ToList()), form: "0") + " in 100 of the area, in the middle run");
            text.AppendLine(sameText());
            if (Ends.Count > 0) {
                text.AppendLine("   between the start and the goal: " + say(groups: Groups(runs: _runs.Select(between).ToList())));
            }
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

        /// <summary>The groups, in words.</summary>
        static string say(List<float> groups) {
            return "different by 0.75 or more: " + (groups.Count == 0 ? "none" : say(value: 100f * groups.Count(each => each >= PanelPath.DIFFERENT) / groups.Count, form: "0")
                + " in 100 of " + groups.Count + " groups, the middle group " + say(value: LevelRuns.MiddleOf(numbers: groups), form: "0.00"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Keeps the floor under the place as an end.</summary>
        void keepEnd(float x, float feet, float z) {
            int cell = PanelPath.CellAt(cells: _cells, x: x, feet: feet, z: z);
            if (cell >= 0) {
                Ends.Add(_cells.Plane(cell: cell));
            }
        }

        /// <summary>The run with the panels of the ends left out.</summary>
        RouteFacts between(RouteFacts run) {
            var path = new HashSet<int>(run.Path.Where(cell => !Ends.Contains(_cells.Plane(cell: cell))));
            return new RouteFacts(number: run.Number, seed: run.Seed, reached: run.Reached, moves: run.Moves, path: path, again: run.Again);
        }

        /// <summary>How much two runs are different, by the panels.</summary>
        float different(RouteFacts one, RouteFacts two) {
            return PanelPath.Difference(cells: _cells, first: one.Path, second: two.Path);
        }

        /// <summary>The floors with the most that is the same, in one line.</summary>
        string sameText() {
            float[] same = SameOn();
            var text = new StringBuilder("   the same: " + say(value: same.Sum(), form: "0.00") + " of a run");
            foreach (int plane in Enumerable.Range(0, same.Length).Where(plane => same[plane] > 0f).OrderByDescending(plane => same[plane]).Take(FLOORS)) {
                List<int> cells = Enumerable.Range(0, _cells.Count).Where(cell => _cells.Plane(cell: cell) == plane).ToList();
                float x = (cells.Min(cell => _cells.X(cell: cell)) + cells.Max(cell => _cells.X(cell: cell) + _cells.Size(cell: cell))) / 2f;
                float z = (cells.Min(cell => _cells.Z(cell: cell)) + cells.Max(cell => _cells.Z(cell: cell) + _cells.Size(cell: cell))) / 2f;
                text.Append(" | floor " + plane + " at " + say(value: x, form: "0.0") + "," + say(value: z, form: "0.0") + ": " + say(value: same[plane], form: "0.00"));
            }
            return text.ToString();
        }

        /// <summary>Home, the moves and the groups of some runs, in one line.</summary>
        string summary(IReadOnlyList<RouteFacts> runs) {
            List<float> moves = runs.Select(run => (float)run.Moves.Length).ToList();
            List<float> groups = Groups(runs: runs);
            string group_text = say(groups: groups);
            return "runs " + runs.Count + " | home " + runs.Count(run => run.Reached) + " | moves " + say(value: moves.Min(), form: "0") + " " + say(value: LevelRuns.MiddleOf(numbers: moves), form: "0") + " " + say(value: moves.Max(), form: "0")
                + " | " + group_text;
        }
    }
}
