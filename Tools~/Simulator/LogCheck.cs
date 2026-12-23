// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;
using Modio.Measure;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Check 1 of docs/route_sim_spec.md 6: the guide of the game is given a log of the PC, frame by frame, and its picks are set beside those of
    /// the log, till the first one that is not the same.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LogCheck {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How near two numbers of a wish are the same: the log has 3 places.</summary>
        const float SAME = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the check of a log. An error says why a log can not be checked.</summary>
        public LogCheck(string name, string[] lines) {
            RunMarks? marks = RunLog.Marks(lines: lines);
            if (marks?.Seed == null || marks.Mind == null || marks.Home == null) {
                throw new InvalidDataException(name + ": no seed, no mind or no Home in the marks");
            }
            List<TraceRecord> records = RunLog.Records(lines: lines);
            string head = lines.FirstOrDefault(line => line.StartsWith("head ", StringComparison.Ordinal)) ?? "";
            if (word(head: head, name: "records=") != word(head: head, name: "total=")) {
                throw new InvalidDataException(name + ": the first records are gone");
            }
            if (madeAgain(records: records)) {
                throw new InvalidDataException(name + ": the guide was made again in the middle (a fall, or another level)");
            }
            check(boxes: RunLog.Boxes(lines: lines), marks: marks, records: records);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when every pick is the same.</summary>
        public bool Same => FirstOther < 0;

        /// <summary>How many picks were the same.</summary>
        public int Picks { get; private set; }

        /// <summary>The number of the record, from 0, at which the guide did not pick as the log; -1 for none.</summary>
        public int FirstOther { get; private set; } = -1;

        /// <summary>The wish of the log and that of the guide at that record.</summary>
        public string Words { get; private set; } = "";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The words after a name in the head, or nothing.</summary>
        static string word(string head, string name) {
            int at = head.IndexOf(name, StringComparison.Ordinal);
            return at < 0 ? "" : head.Substring(at + name.Length).Split(' ')[0];
        }

        /// <summary>True when the wish goes back to none after a pick.</summary>
        static bool madeAgain(List<TraceRecord> records) {
            bool picked = false;
            foreach (TraceRecord record in records) {
                bool none = record.Wish.StartsWith("0,", StringComparison.Ordinal);
                if (none && picked) {
                    return true;
                }
                picked |= !none;
            }
            return false;
        }

        /// <summary>The stand-in mind with the doors and the seed of the log.</summary>
        static StubMind mindOf(RunMarks marks) {
            var mind = new StubMind { Seed = marks.Seed!.Value };
            float[] doors = marks.Mind!;
            mind.Affect(need: "fear", delta: doors[0] - mind.Fear);
            mind.Affect(need: "fatigue", delta: doors[1] - mind.Fatigue);
            mind.Affect(need: "curiosity", delta: doors[2] - mind.Curiosity);
            return mind;
        }

        /// <summary>True when the wish of the log is the one of the guide.</summary>
        static bool same(string wish, MoveRecord given) {
            string[] parts = wish.Split(',');
            return parts.Length == 3 && int.Parse(parts[0], CultureInfo.InvariantCulture) == given.Wish
                && Math.Abs(float.Parse(parts[1], CultureInfo.InvariantCulture) - given.WishFirst) <= SAME && Math.Abs(float.Parse(parts[2], CultureInfo.InvariantCulture) - given.WishSecond) <= SAME;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Gives the guide each record, as CellWalkEdge.Update does, and reads its wish.</summary>
        void check(float[,] boxes, RunMarks marks, List<TraceRecord> records) {
            var world = new LeafWorld(boxes: boxes);
            Guide guide = world.Guide;
            guide.Mind = mindOf(marks: marks);
            var goal = new HomeGoal(x: marks.Home![0], y: marks.Home[1], z: marks.Home[2]);
            var eye = new RouteEye(know: world.Know, goal: goal);
            double time = 0.0;
            string before = "";
            for (int at = 0; at < records.Count; at++) {
                TraceRecord record = records[at];
                time += record.Time;
                if (eye.Look(x: record.X, feet: record.Y - Guide.FEET, z: record.Z, heading: record.Heading, fear: guide.Mind.Doors.Fear, grounded: record.Grounded)) {
                    guide.SeeHome(home_x: goal.X, home_z: goal.Z, home_y: goal.Y);
                }
                guide.Next(x: record.X, y: record.Y, z: record.Z, heading: record.Heading, speed: record.Speed, speed_up: record.SpeedUp, grounded: record.Grounded, time: time);
                var given = new MoveRecord();
                guide.Fill(record: ref given);
                if (!same(wish: record.Wish, given: given)) {
                    FirstOther = at;
                    Words = "log " + record.Wish + " guide " + given.Wish + "," + given.WishFirst.ToString(CultureInfo.InvariantCulture) + "," + given.WishSecond.ToString(CultureInfo.InvariantCulture);
                    return;
                }
                if (record.Wish != before) {
                    before = record.Wish;
                    Picks += given.Wish != 0 ? 1 : 0;
                }
            }
        }
    }
}
