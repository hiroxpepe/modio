// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The log of the NPCs: a ring of records of the watched NPCs, and the text of the file (docs/npc_log_spec.md 9; TASK-124).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MoveLogTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The secret words of Webio: a line that holds one is taken out of the answer (docs/webio_bridge.md 21.3).</summary>
        static readonly string[] SECRET_WORDS = { "ghp_", "gho_", "ghu_", "ghs_", "ghr_", "github_pat_", "Bearer", "token=" };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Record

        [Test, Description("A record comes out with every part of the spec in order, on the first line of the body")]
        public void ToText_OneRecord_HasEveryPartInOrder() {
            var log = new MoveLog();
            log.Watch(npc: 3, role: 2);
            log.Add(record: full());
            string[] lines = log.ToText(symbol: false).Split('\n');
            Assert.That(lines[1], Is.EqualTo("n3 f1204 r2 dt0.0080 p1.000,2.000,3.000 h90.000 v1.500 u-0.250 g1 bup+run/up W06 s1 a2.500 l10.000 k1 i2/5 c0.200 w1.200 t0,1.000,2.000 e7 d1.500 o-5.000 x4,0.500,0.250 y0.750,-1.250 z42,2 j1 q42,0.500 m3.000,1.000,2.000,2.000,1.500 K18 L7,1 P3.279 D0.4567"));
        }

        [Test, Description("13.60.5: the line of marks comes after the head, with the table, Home and the eye that found it")]
        public void ToText_WithMarks_HasTheirLineAfterTheHead() {
            var log = new MoveLog { Marks = new MoveMarks { Leaves = 650, Seconds = 0.512f, Home = new[] { 0f, 0.625f, 28.75f }, Found = new[] { 1f, 1.655f, 3.2f, 29.4f, 25.5f } } };
            log.Watch(npc: 3, role: 2);
            log.Add(record: full());
            string[] lines = log.ToText(symbol: false).Split('\n');
            Assert.That(lines[1], Is.EqualTo("marks leaves=650 seconds=0.512 home=0.000,0.625,28.750 found=1.000,1.655,3.200,29.400,25.500 seed=none mind=none"));
            Assert.That(lines[2], Does.StartWith("n3 "));
            log.Marks = new MoveMarks { Leaves = 1 };
            Assert.That(log.ToText(symbol: false).Split('\n')[1], Is.EqualTo("marks leaves=1 seconds=0.000 home=none found=none seed=none mind=none"));
        }

        [Test, Description("docs/route_sim_spec.md 6.1: the marks have the seed as a whole number and the three doors of the mind at the start, with no part lost")]
        public void ToText_WithAMind_HasTheSeedAndTheDoors() {
            var log = new MoveLog { Marks = new MoveMarks { Leaves = 1, Seed = 4294967295u, Mind = new RouteDoors(fear: 0.30000001f, fatigue: 0.6f, curiosity: 0.123456789f) } };
            string line = log.ToText(symbol: false).Split('\n')[1];
            Assert.That(line, Does.Contain(" seed=4294967295 mind="));
            string[] doors = line.Substring(line.IndexOf("mind=", System.StringComparison.Ordinal) + 5).Split(',');
            Assert.That(float.Parse(doors[0], System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(0.30000001f));
            Assert.That(float.Parse(doors[1], System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(0.6f));
            Assert.That(float.Parse(doors[2], System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(0.123456789f));
        }

        [Test, Description("13.60.5: with the boxes and the marks the file still has 380 lines at most")]
        public void ToText_AFullRingWithBoxesAndMarks_IsUnderTheLines() {
            var log = new MoveLog(size: 377) { Marks = new MoveMarks(), World = new MoveWorld(boxes: new float[,] { { 0f, 0f, 0f, 1f, 1f, 1f } }, ids: new[] { 1 }) };
            log.Watch(npc: 3, role: 2);
            for (int n = 0; n < log.Size; n++) {
                log.Add(record: full());
            }
            string[] lines = log.ToText(symbol: false).TrimEnd('\n').Split('\n');
            Assert.That(lines.Length, Is.LessThanOrEqualTo(380));
            Assert.That(lines[1], Does.StartWith("marks "));
            Assert.That(lines[2], Does.StartWith("boxes "));
        }

        [Test, Description("The head says how many records, the ring, the NPCs watched and their roles; the end says the records and the lines")]
        public void ToText_HeadAndEnd_SayTheNumbers() {
            var log = new MoveLog();
            log.Watch(npc: 3, role: 2);
            log.Watch(npc: 5, role: 9);
            log.Add(record: at(npc: 3, frame: 1));
            log.Add(record: at(npc: 5, frame: 2));
            string[] lines = log.ToText(symbol: false).Split('\n');
            Assert.That(lines[0], Is.EqualTo("head records=2 total=2 ring=12000 npcs=2 roles=2,9 symbol=off"));
            Assert.That(lines[lines.Length - 2], Is.EqualTo("end records 2 lines 2"));
            Assert.That(lines[lines.Length - 1], Is.EqualTo(""));
        }

        [Test, Description("With the end words set, the head has them after the symbol, and the end line does not change (13.39.11)")]
        public void ToText_WithTheEndWords_HasThemInTheHead() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 2);
            log.Add(record: at(npc: 1, frame: 1));
            log.Level = "Level_1";
            log.Result = "clear";
            log.Seconds = 57.34f;
            log.Falls = 0;
            string[] lines = log.ToText(symbol: true).Split('\n');
            Assert.That(lines[0], Is.EqualTo("head records=1 total=1 ring=12000 npcs=1 roles=2 symbol=on level=Level_1 result=clear seconds=57.3 falls=0"));
            Assert.That(lines[lines.Length - 2], Is.EqualTo("end records 1 lines 1"));
        }

        [TestCase(0f, "0.0")]
        [TestCase(12.96f, "13.0")]
        [TestCase(50.04f, "50.0")]
        public void ToText_TheSecondsOfTheHead_HaveOnePlace(float seconds, string text) {
            var log = new MoveLog { Level = "Level_2", Result = "over", Seconds = seconds, Falls = 3 };
            Assert.That(log.ToText(symbol: false).Split('\n')[0], Does.EndWith("level=Level_2 result=over seconds=" + text + " falls=3"));
        }

        [Test, Description("A level that is not set is told as none, so the head always has the four words")]
        public void ToText_WithNoLevel_SaysNone() {
            var log = new MoveLog { Result = "stopped" };
            Assert.That(log.ToText(symbol: false).Split('\n')[0], Does.EndWith("level=none result=stopped seconds=0.0 falls=0"));
        }

        [Test, Description("The head says the symbol is on when the caller says so")]
        public void ToText_WithTheSymbol_SaysOn() {
            Assert.That(new MoveLog().ToText(symbol: true), Does.StartWith("head records=0 total=0 ring=12000 npcs=0 roles= symbol=on\n"));
        }

        [Test, Description("A default record has no part, code 0 and no number in the target")]
        public void ToText_NoReason_HasCodeZeroAndNoTarget() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Add(record: new MoveRecord { Npc = 1, Role = 1, NoTarget = 1 });
            string line = log.ToText(symbol: false).Split('\n')[1];
            Assert.That(line, Does.Contain(" b" + "none/none -00 s0 "));
            Assert.That(line, Does.Contain(" t1,0.000,0.000 e0 d0.000 o0.000 x0,0.000,0.000"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Watched

        [Test, Description("An NPC that is not watched makes no record")]
        public void Add_NotWatched_MakesNoRecord() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Add(record: at(npc: 2, frame: 1));
            Assert.That(log.Count, Is.EqualTo(0));
            Assert.That(log.Total, Is.EqualTo(0));
        }

        [Test, Description("An NPC set twice stays once, and the most that is watched is 16")]
        public void Watch_Twice_AndTooMany_AreKept() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Watch(npc: 1, role: 4);
            Assert.That(log.Watching, Is.EqualTo(1));
            for (int npc = 2; npc <= 20; npc++) {
                log.Watch(npc: npc, role: 1);
            }
            Assert.That(log.Watching, Is.EqualTo(MoveLog.WATCHED));
            Assert.That(log.Watched(npc: 16), Is.True);
            Assert.That(log.Watched(npc: 17), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Ring

        [Test, Description("The ring keeps the last 12000 records of more than one watched NPC, each with its own number and role")]
        public void Add_MoreThanTheRing_KeepsTheLastOnes() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Watch(npc: 2, role: 7);
            for (int frame = 0; frame < 12500; frame++) {
                MoveRecord record = at(npc: frame % 2 + 1, frame: frame);
                record.Role = frame % 2 == 0 ? 1 : 7;
                log.Add(record: record);
            }
            Assert.That(log.Count, Is.EqualTo(12000));
            Assert.That(log.Total, Is.EqualTo(12500));
            Assert.That(log.At(index: 0).Frame, Is.EqualTo(500));
            Assert.That(log.At(index: 11999).Frame, Is.EqualTo(12499));
            Assert.That(log.At(index: 1).Npc, Is.EqualTo(2));
            Assert.That(log.At(index: 1).Role, Is.EqualTo(7));
        }

        [Test, Description("Clear forgets the records and keeps the watched NPCs")]
        public void Clear_ForgetsTheRecords() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Add(record: at(npc: 1, frame: 1));
            log.Clear();
            Assert.That(log.Count, Is.EqualTo(0));
            Assert.That(log.Total, Is.EqualTo(0));
            Assert.That(log.Watched(npc: 1), Is.True);
        }

        [Test, Description("The recording of 10000 frames takes no memory")]
        public void Add_TenThousandFrames_MakeNoGarbage() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            MoveRecord record = full();
            record.Npc = 1;
            log.Add(record: record);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int frame = 0; frame < 10000; frame++) {
                record.Frame = frame;
                log.Add(record: record);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The file

        [Test, Description("A full ring comes out in 380 lines at most: the head first, the end last, no empty line and no secret word")]
        public void ToText_FullRing_FitsTheLimitsOfWebio() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            for (int frame = 0; frame < 12500; frame++) {
                log.Add(record: at(npc: 1, frame: frame));
            }
            string text = log.ToText(symbol: false);
            string[] lines = text.TrimEnd('\n').Split('\n');
            Assert.That(lines.Length, Is.LessThanOrEqualTo(380));
            Assert.That(lines[0], Does.StartWith("head records=12000 "));
            Assert.That(lines[lines.Length - 1], Does.StartWith("end records 12000 lines "));
            Assert.That(lines.Any(line => line.Length == 0), Is.False);
            Assert.That(SECRET_WORDS.Any(word => text.Contains(word)), Is.False);
            Assert.That(text.Length, Is.LessThan(4194304));
        }

        [Test, Description("With the boxes of the level, the second line of the file lists them all with their ids, and the file still fits in 380 lines")]
        public void ToText_WithTheBoxes_HasTheBoxLineAndFits() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.World = new MoveWorld(boxes: new float[,] { { 1f, 2f, 3f, 4f, 0.5f, 6f }, { -1.5f, 0f, 0f, 1f, 1f, 1f } }, ids: new[] { -19138, 77 });
            for (int frame = 0; frame < 12500; frame++) {
                log.Add(record: at(npc: 1, frame: frame));
            }
            string[] lines = log.ToText(symbol: false).TrimEnd('\n').Split('\n');
            Assert.That(lines[1], Is.EqualTo("boxes 2 ; -19138:1.000,2.000,3.000,4.000,0.500,6.000 ; 77:-1.500,0.000,0.000,1.000,1.000,1.000"));
            Assert.That(lines[2], Does.StartWith("n1 f"));
            Assert.That(lines.Length, Is.LessThanOrEqualTo(380));
            Assert.That(lines[lines.Length - 1], Is.EqualTo("end records 12000 lines " + (lines.Length - 3)));
        }

        [Test, Description("The records are packed 26 to a line for 9500 (378 lines of body at most), and the number on the end line is the number of lines of the body")]
        public void ToText_Records_ArePackedByTheLimit() {
            var small = new MoveLog();
            small.Watch(npc: 1, role: 1);
            for (int frame = 0; frame < 9500; frame++) {
                small.Add(record: at(npc: 1, frame: frame));
            }
            string[] lines = small.ToText(symbol: false).TrimEnd('\n').Split('\n');
            Assert.That(lines[1].Split(new[] { " ; " }, StringSplitOptions.None).Length, Is.EqualTo(26));
            Assert.That(lines[lines.Length - 1], Is.EqualTo("end records 9500 lines " + (lines.Length - 2)));
            var tiny = new MoveLog();
            tiny.Watch(npc: 1, role: 1);
            for (int frame = 0; frame < 3; frame++) {
                tiny.Add(record: at(npc: 1, frame: frame));
            }
            Assert.That(tiny.ToText(symbol: false).TrimEnd('\n').Split('\n').Length, Is.EqualTo(3 + 2));
        }

        [Test, Description("A log with no record has a head and an end")]
        public void ToText_Empty_HasHeadAndEnd() {
            string[] lines = new MoveLog().ToText(symbol: false).TrimEnd('\n').Split('\n');
            Assert.That(lines.Length, Is.EqualTo(2));
            Assert.That(lines[1], Is.EqualTo("end records 0 lines 0"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Take off

        [Test, Description("The call of the run is in the build only with the symbol: with no symbol it makes no record")]
        public void Put_WithNoSymbol_MakesNoRecord() {
            var log = new MoveLog();
            log.Watch(npc: 1, role: 1);
            log.Put(record: at(npc: 1, frame: 1));
            Assert.That(log.Count, Is.EqualTo(0));
        }

        [Test, Description("The call of the run is marked to be left out of the build with no symbol")]
        public void Put_IsConditionalOnTheSymbol() {
            MethodInfo method = typeof(MoveLog).GetMethod(name: "Put")!;
            var marks = method.GetCustomAttributes<System.Diagnostics.ConditionalAttribute>().ToArray();
            Assert.That(marks.Length, Is.EqualTo(1));
            Assert.That(marks[0].ConditionString, Is.EqualTo("MODIO_MOVE_LOG"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A record with a value in every part.
        static MoveRecord full() {
            return new MoveRecord {
                Npc = 3, Role = 2, Frame = 1204, Seconds = 0.008f, X = 1f, Y = 2f, Z = 3f, Heading = 90f, Speed = 1.5f, SpeedUp = -0.25f, Ground = 1,
                Given = WalkButtons.Up | WalkButtons.Run, Taken = WalkButtons.Up, Part = 'W', State = 1, Code = 6, Value = 2.5f, Limit = 10f,
                Kind = 1, StepAt = 2, StepCount = 5, Stopped = 0.2f, Gone = 1.2f, NoTarget = 0, TargetX = 1f, TargetZ = 2f, Leaf = 7, Far = 1.5f, Turn = -5f,
                Wish = 4, WishFirst = 0.5f, WishSecond = 0.25f, SpeedAcross = 0.75f, SpeedAhead = -1.25f, Standing = 42, Against = 2, Event = MoveRecord.EVENT_FELL,
                UnderID = 42, UnderGap = 0.5f, EdgeLowAcross = 3f, EdgeHighAcross = 1f, EdgeLowAhead = 2f, EdgeHighAhead = 2f, EdgeAlong = 1.5f, SeenLeaves = 18, FeetLeaf = 7, FeetSeen = 1, Cap = 3.279f, RealSeconds = 0.4567f
            };
        }

        // A record of an NPC at a frame, with no more.
        static MoveRecord at(int npc, int frame) {
            return new MoveRecord { Npc = npc, Frame = frame, Part = 'W', Code = 13, Given = WalkButtons.Up | WalkButtons.Run, Taken = WalkButtons.Up | WalkButtons.Run };
        }
    }
}
