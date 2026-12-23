// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What a run did, from the records of its log: the seconds, the jumps, the lowest place, and the seconds for each reason.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RunFacts {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The reason code when a long jump starts, when a short jump starts, and the one that comes before a short jump that is not new.</summary>
        const string LONG_JUMP = "W27", SHORT_JUMP = "W23", AFTER_SHORT = "W26";

        /// <summary>The seconds at the start of a run that the goes back are looked at in (docs/modio_spec.md 13.40.7).</summary>
        const float BACK_SECONDS = 25f;

        /// <summary>A body slower than this, in m/s, is at rest.</summary>
        const float REST_SPEED = 0.01f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far behind the highest ahead place, in m, a go back is counted for a run.</summary>
        public const float BACK_LIMIT = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Reads the facts from the records.</summary>
        public RunFacts(IReadOnlyList<TraceRecord> records) {
            LongSpeeds = new List<float>();
            Picks = new List<int>();
            string wish = "";
            var seconds = new Dictionary<string, float>();
            Least = records.Count == 0 ? 0f : float.MaxValue;
            float highest = float.MinValue, back = 0f;
            for (int at = 0; at < records.Count; at++) {
                TraceRecord record = records[at];
                Seconds += record.Time;
                if (record.Wish != wish) {
                    wish = record.Wish;
                    keepPick(wish: wish);
                }
                Least = Math.Min(Least, record.Y);
                LongestFrame = Math.Max(LongestFrame, record.Real);
                if (record.Grounded && !record.Given && record.Speed < REST_SPEED) {
                    RestSeconds += record.Time;
                }
                if (Seconds <= BACK_SECONDS && record.Grounded) {
                    highest = Math.Max(highest, record.Z);
                    back = Math.Max(back, highest - record.Z);
                }
                if (at == 0) {
                    continue;
                }
                string before = records[at - 1].Code;
                seconds[record.Code] = (seconds.TryGetValue(record.Code, out float held) ? held : 0f) + record.Time;
                if (record.Code == LONG_JUMP && before != LONG_JUMP) {
                    LongSpeeds.Add(record.Speed);
                }
                if (record.Code == SHORT_JUMP && before != SHORT_JUMP && before != AFTER_SHORT) {
                    ShortJumps++;
                }
            }
            BackMost = back;
            Reasons = seconds.OrderByDescending(pair => pair.Value).Select(pair => (pair.Key, pair.Value)).ToList();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The seconds of the run: the sum of the times of the frames in the log.</summary>
        public float Seconds { get; }

        /// <summary>The speeds at which the long jumps started.</summary>
        public List<float> LongSpeeds { get; }

        /// <summary>The row of 13.4.5 that each move was picked from, in order (docs/npc_log_spec.md 4). In a log from before TASK-156 the numbers are the old wishes.</summary>
        public List<int> Picks { get; }

        /// <summary>How many short jumps started.</summary>
        public int ShortJumps { get; }

        /// <summary>The lowest height of the body in the run.</summary>
        public float Least { get; }

        /// <summary>The most that the body was behind the highest ahead place it had been at, in the first seconds of the run (docs/modio_spec.md 13.40.7).</summary>
        public float BackMost { get; }

        /// <summary>The seconds on the ground at rest with no button given, for any reason (docs/modio_spec.md 13.60.4 row 1).</summary>
        public float RestSeconds { get; }

        /// <summary>The seconds of the longest frame, by the clock with no upper limit (docs/modio_spec.md 13.60.4 row 4).</summary>
        public float LongestFrame { get; }

        /// <summary>The reasons and the seconds for each, the most seconds first.</summary>
        public List<(string Code, float Seconds)> Reasons { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Keeps the row of a wish; a wish of 0 is before the first pick.</summary>
        void keepPick(string wish) {
            int end = wish.IndexOf(',');
            if (end > 0 && int.TryParse(wish.Substring(0, end), out int row) && row != 0) {
                Picks.Add(row);
            }
        }
    }
}
