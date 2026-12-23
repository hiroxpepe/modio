// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Modio.Core.World;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The runs of one level and the measures of them (Tools~/Measure/README.md): for each run the order of the boxes, the seconds
    /// and the jumps; for the level how much the runs are the same, and how many seconds the mean is over the quickest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LevelRuns {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many reasons are written for each run.</summary>
        const int REASONS_SHOWN = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The name of the level.</summary>
        readonly string _name;

        /// <summary>The order of the boxes of each run.</summary>
        readonly List<List<int>> _orders = new List<List<int>>();

        /// <summary>The facts of each run.</summary>
        readonly List<RunFacts> _facts = new List<RunFacts>();

        /// <summary>The words for the table and for Home of each run.</summary>
        readonly List<string> _marks = new List<string>();

        /// <summary>The panels that each run went over (docs/modio_spec.md 13.61).</summary>
        readonly List<HashSet<int>> _paths = new List<HashSet<int>>();

        /// <summary>The panels of the level, made from the boxes of the first log.</summary>
        PlaneCells? _cells;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the runs of a level, with none in it.</summary>
        public LevelRuns(string name) {
            _name = name;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many runs there are.</summary>
        public int Count => _orders.Count;

        /// <summary>How many runs went back more than 1 m in the first 25 seconds (docs/modio_spec.md 13.40.7).</summary>
        public int BackRuns => _facts.Count(facts => facts.BackMost > RunFacts.BACK_LIMIT);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The middle one of the numbers, or the mean of the two in the middle; 0 for none.</summary>
        public static float MiddleOf(List<float> numbers) {
            if (numbers.Count == 0) {
                return 0f;
            }
            List<float> sorted = numbers.OrderBy(value => value).ToList();
            int middle = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2f;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts in one run, from the lines of its log.</summary>
        public void Add(string[] lines) {
            float[,] boxes = RunLog.Boxes(lines: lines);
            List<TraceRecord> records = RunLog.Records(lines: lines);
            _orders.Add(BoxOrder.Of(boxes: boxes, records: records));
            _facts.Add(new RunFacts(records: records));
            _cells ??= new PlaneCells(boxes: boxes);
            _paths.Add(PanelPath.Of(cells: _cells, records: records));
            _marks.Add(marksText(boxes: boxes, marks: RunLog.Marks(lines: lines)));
        }

        /// <summary>How much the runs are the same, as the mean of the pairs; 1 for fewer than two runs.</summary>
        public float MeanSame(out int same_pairs) {
            List<float> pairs = SameOrder.Pairs(runs: _orders, same: out same_pairs);
            return pairs.Count == 0 ? 1f : pairs.Sum() / pairs.Count;
        }

        /// <summary>How many times the mean seconds of the runs is over the seconds of the quickest, by the sum of the log.</summary>
        public float SecondsOverQuickest() {
            float quickest = _facts.Min(facts => facts.Seconds);
            return _facts.Average(facts => facts.Seconds) / quickest;
        }

        /// <summary>How much each pair of the runs is different by the panels (pair 1 with 2, 1 with 3, then 2 with 3).</summary>
        public List<float> Differences() {
            var pairs = new List<float>();
            for (int i = 0; i < _paths.Count; i++) {
                for (int j = i + 1; j < _paths.Count; j++) {
                    pairs.Add(PanelPath.Difference(cells: _cells!, first: _paths[i], second: _paths[j]));
                }
            }
            return pairs;
        }

        /// <summary>The report of the level: one line for each run, then the measures of the level.</summary>
        public string Report() {
            var text = new StringBuilder();
            for (int run = 0; run < _orders.Count; run++) {
                RunFacts facts = _facts[run];
                string reasons = string.Join(", ", facts.Reasons.Take(REASONS_SHOWN).Select(reason => reason.Code + " " + reason.Seconds.ToString("0.0", CultureInfo.InvariantCulture)));
                text.AppendLine(_name + " run" + (run + 1) + " | log sec " + facts.Seconds.ToString("0.0", CultureInfo.InvariantCulture)
                    + " | order " + string.Join(">", _orders[run]) + " | back most " + facts.BackMost.ToString("0.0", CultureInfo.InvariantCulture));
                text.AppendLine("   long " + facts.LongSpeeds.Count + " speeds " + string.Join(" ", facts.LongSpeeds.Select(speed => speed.ToString("0.00", CultureInfo.InvariantCulture)))
                    + " | other jumps " + facts.ShortJumps + " | least y " + facts.Least.ToString("0.00", CultureInfo.InvariantCulture) + " | time by reason: " + reasons);
                text.AppendLine("   at rest with no button " + facts.RestSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " s | longest frame " + facts.LongestFrame.ToString("0.000", CultureInfo.InvariantCulture) + " s | " + _marks[run]);
                text.AppendLine("   picks " + facts.Picks.Count + " rows " + string.Join(" ", facts.Picks));
            }
            float mean = MeanSame(same_pairs: out int same);
            text.AppendLine(_name + " mean same " + mean.ToString("0.000", CultureInfo.InvariantCulture) + " pairs " + pairsText(pairs: SameOrder.Pairs(runs: _orders, same: out int _)) + " | same pairs " + same
                + " | log sec quickest " + _facts.Min(facts => facts.Seconds).ToString("0.0", CultureInfo.InvariantCulture)
                + " mean " + _facts.Average(facts => facts.Seconds).ToString("0.0", CultureInfo.InvariantCulture)
                + " ratio " + SecondsOverQuickest().ToString("0.00", CultureInfo.InvariantCulture)
                + " | went back more than 1 m: " + BackRuns + " of " + Count);
            List<float> differences = Differences();
            text.AppendLine(_name + " panels different mean " + (differences.Count == 0 ? 0f : differences.Average()).ToString("0.000", CultureInfo.InvariantCulture) + " pairs " + pairsText(pairs: differences)
                + " | median " + MiddleOf(numbers: differences).ToString("0.00", CultureInfo.InvariantCulture) + " | different ways: " + differences.Count(difference => difference >= PanelPath.DIFFERENT) + " of " + differences.Count + " pairs");
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The table of the steps, and whether Home was found in sight or while a box hid it (docs/modio_spec.md 13.60.4).</summary>
        static string marksText(float[,] boxes, RunMarks? marks) {
            string table = marks == null ? "table none" : "table " + marks.Leaves + " leaves " + marks.Seconds.ToString("0.000", CultureInfo.InvariantCulture) + " s";
            if (marks?.Home == null || marks.Found == null) {
                return table + " | home not found";
            }
            return table + (RunMarks.Hidden(boxes: boxes, eye: marks.Found, home: marks.Home) ? " | home found hidden" : " | home found in sight");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The number of each pair of the runs, written as "1-2 0.71, 1-3 0.57".</summary>
        string pairsText(List<float> pairs) {
            var names = new List<string>();
            for (int i = 0; i < _orders.Count; i++) {
                for (int j = i + 1; j < _orders.Count; j++) {
                    names.Add((i + 1) + "-" + (j + 1) + " " + pairs[names.Count].ToString("0.00", CultureInfo.InvariantCulture));
                }
            }
            return string.Join(", ", names);
        }
    }
}
