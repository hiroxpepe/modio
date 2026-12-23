// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

using NUnit.Framework;

using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The tool that measures the runs of the NPC from the move logs (Tools~/Measure): the reading of a log, the order of the boxes
    /// stood on, how much runs are the same, the facts of a run, and the report of a level (docs/modio_spec.md 13.35).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MeasureRunTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Two boxes: the first has its top at 1 m, at ahead 0; the second has its top at 2 m, at ahead 5 (listed first, as the game may list them).</summary>
        const string BOXES = "boxes 2 ; 2:0.000,0.000,5.000,2.000,2.000,2.000 ; 1:0.000,0.000,0.000,2.000,1.000,2.000";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Reading a log

        [Test]
        public void Boxes_OfALog_AreInTheOrderAheadThenAcrossThenUp() {
            float[,] boxes = RunLog.Boxes(lines: new[] { "head records=0", BOXES });
            Assert.That(boxes.GetLength(0), Is.EqualTo(2));
            Assert.That(boxes[0, 2], Is.EqualTo(0f));
            Assert.That(boxes[1, 2], Is.EqualTo(5f));
            Assert.That(boxes[1, 4], Is.EqualTo(2f), "the size up of the second box");
        }

        [Test]
        public void Records_OfALog_GiveTimePlaceGroundSpeedAndCode_AndLeaveOutTheHeadTheBoxesAndTheEnd() {
            List<TraceRecord> records = RunLog.Records(lines: new[] {
                "head records=2", BOXES,
                record(dt: "0.0200", y: "1.055", ground: 1, code: "G03", speed: "0.000") + " ; " + record(dt: "0.5000", y: "1.555", ground: 0, code: "W27", speed: "4.930"),
                "end records 2 lines 1" });
            Assert.That(records.Count, Is.EqualTo(2));
            Assert.That(records[0].Time, Is.EqualTo(0.02f).Within(1e-6f));
            Assert.That(records[0].Y, Is.EqualTo(1.055f).Within(1e-6f));
            Assert.That(records[0].Grounded, Is.True);
            Assert.That(records[0].Code, Is.EqualTo("G03"));
            Assert.That(records[1].Grounded, Is.False);
            Assert.That(records[1].Code, Is.EqualTo("W27"));
            Assert.That(records[1].Speed, Is.EqualTo(4.93f).Within(1e-6f));
        }

        [Test]
        public void Records_OfAHeadWithTheEndWords_LeaveOutTheHead() {
            Assert.That(RunLog.Records(lines: new[] { "head records=1 total=1 ring=12000 npcs=1 roles=2 symbol=on level=Level_1 result=clear seconds=57.3 falls=0", "end records 0 lines 0" }), Is.Empty);
        }

        [Test]
        public void Records_OfAPartWithNoPlace_AreLeftOut() {
            Assert.That(RunLog.Records(lines: new[] { "n1 f1 r1 dt0.0200" }), Is.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The boxes stood on

        [TestCase(0f, 1.055f, 0f, 1)]
        [TestCase(0f, 1.055f, 1.15f, 1)]
        [TestCase(0f, 1.055f, 1.25f, 0)]
        [TestCase(0f, 1.300f, 0f, 0)]
        [TestCase(0f, 2.055f, 5f, 2)]
        public void Under_TheFeetOnATop_GivesItsNumberFromOne_AndZeroWhenOnNone(float x, float y, float z, int expected) {
            float[,] boxes = RunLog.Boxes(lines: new[] { BOXES });
            Assert.That(BoxOrder.Under(boxes: boxes, x: x, y: y, z: z), Is.EqualTo(expected));
        }

        [Test]
        public void Of_ARunInTheAir_IsNotOnAnyBox() {
            float[,] boxes = RunLog.Boxes(lines: new[] { BOXES });
            var records = new List<TraceRecord> { new TraceRecord(time: 0.02f, x: 0f, y: 1.055f, z: 0f, grounded: false, speed: 0f, code: "G03") };
            Assert.That(BoxOrder.Of(boxes: boxes, records: records), Is.Empty);
        }

        [Test]
        public void Of_ABoxThatComesAgain_TakesAwayAllThatIsAfterItsFirstTime() {
            float[,] boxes = RunLog.Boxes(lines: new[] { BOXES });
            var records = new List<TraceRecord> { stand(z: 0f, top: 1f), stand(z: 0f, top: 1f), stand(z: 5f, top: 2f), stand(z: 0f, top: 1f), stand(z: 5f, top: 2f) };
            Assert.That(BoxOrder.Of(boxes: boxes, records: records), Is.EqualTo(new List<int> { 1, 2 }));
            records.RemoveAt(4);
            Assert.That(BoxOrder.Of(boxes: boxes, records: records), Is.EqualTo(new List<int> { 1 }));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // How much runs are the same

        [TestCase(new[] { 1, 2, 3 }, new[] { 1, 3 }, 2)]
        [TestCase(new[] { 1, 2, 3 }, new[] { 3, 2, 1 }, 1)]
        [TestCase(new int[0], new[] { 1 }, 0)]
        public void Longest_OfTwoOrders_IsTheLongestOrderInBoth(int[] first, int[] second, int expected) {
            Assert.That(SameOrder.Longest(first: first, second: second), Is.EqualTo(expected));
        }

        [Test]
        public void Of_TwoOrders_IsTheLongestOverTheLonger_AndTwoEmptyOnesAreTheSame() {
            Assert.That(SameOrder.Of(first: new[] { 1, 2, 3 }, second: new[] { 1, 3 }), Is.EqualTo(2f / 3f).Within(1e-6f));
            Assert.That(SameOrder.Of(first: new int[0], second: new int[0]), Is.EqualTo(1f));
        }

        [Test]
        public void Pairs_OfThreeRuns_AreOneWithTwo_OneWithThree_TwoWithThree_AndCountTheSameOrders() {
            var runs = new List<List<int>> { new List<int> { 1, 2 }, new List<int> { 1, 2 }, new List<int> { 1, 3 } };
            List<float> pairs = SameOrder.Pairs(runs: runs, same: out int same);
            Assert.That(pairs, Is.EqualTo(new List<float> { 1f, 0.5f, 0.5f }));
            Assert.That(same, Is.EqualTo(1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The facts of a run

        [Test]
        public void Facts_OfARun_SumTheSeconds_FindTheLowestPlace_AndRankTheReasonsByTheirSeconds() {
            var facts = new RunFacts(records: new List<TraceRecord> { call(dt: 1f, y: 2f, code: "G03"), call(dt: 2f, y: -1f, code: "W06"), call(dt: 4f, y: 0f, code: "W06"), call(dt: 0.5f, y: 0f, code: "G11") });
            Assert.That(facts.Seconds, Is.EqualTo(7.5f));
            Assert.That(facts.Least, Is.EqualTo(-1f));
            Assert.That(facts.Reasons[0].Code, Is.EqualTo("W06"));
            Assert.That(facts.Reasons[0].Seconds, Is.EqualTo(6f));
        }

        [Test]
        public void Facts_OfARun_CountALongJumpOnlyWhereItStarts_AndAShortJumpOnlyWhenNewNotAfterTheLanding() {
            var facts = new RunFacts(records: new List<TraceRecord> {
                call(dt: 1f, y: 0f, code: "G03"), call(dt: 1f, y: 0f, code: "W27", speed: 4.9f), call(dt: 1f, y: 0f, code: "W27", speed: 4.9f), call(dt: 1f, y: 0f, code: "G03"),
                call(dt: 1f, y: 0f, code: "W23"), call(dt: 1f, y: 0f, code: "W23"), call(dt: 1f, y: 0f, code: "W26"), call(dt: 1f, y: 0f, code: "W23") });
            Assert.That(facts.LongSpeeds, Is.EqualTo(new List<float> { 4.9f }));
            Assert.That(facts.ShortJumps, Is.EqualTo(1));
        }

        [Test, Description("13.60.4 row 1: the seconds on the ground at rest with no button, for any reason; a turn, a run, the air and a button at rest are not in them")]
        public void Facts_OfARun_SumTheSecondsAtRestWithNoButton() {
            List<TraceRecord> records = RunLog.Records(lines: new[] { string.Join(" ; ", new[] {
                still(dt: "1.0000", ground: 1, given: "none", speed: "0.000", code: "G11"), still(dt: "0.5000", ground: 1, given: "none", speed: "0.000", code: "W22"),
                still(dt: "2.0000", ground: 1, given: "left", speed: "0.000", code: "W06"), still(dt: "4.0000", ground: 0, given: "none", speed: "0.000", code: "G03"),
                still(dt: "8.0000", ground: 1, given: "none", speed: "1.500", code: "W05"), still(dt: "16.0000", ground: 1, given: "up+run", speed: "0.000", code: "W13") }) });
            Assert.That(new RunFacts(records: records).RestSeconds, Is.EqualTo(1.5f).Within(1e-5f));
        }

        [Test, Description("13.60.4 row 4: the longest frame is by the clock with no upper limit; an old log with no such number gives the seconds of the frame")]
        public void Facts_OfARun_FindTheLongestFrame() {
            string held = still(dt: "0.3333", ground: 1, given: "none", speed: "0.000", code: "G11");
            Assert.That(new RunFacts(records: RunLog.Records(lines: new[] { held + " D2.5000 ; " + held + " D0.0100" })).LongestFrame, Is.EqualTo(2.5f).Within(1e-5f));
            Assert.That(new RunFacts(records: RunLog.Records(lines: new[] { held })).LongestFrame, Is.EqualTo(0.3333f).Within(1e-5f));
        }

        [Test, Description("docs/route_sim_spec.md 6.1: the seed and the mind of the marks; a log with none, and one from before")]
        public void Marks_OfALogWithAMind_GiveTheSeedAndTheDoors() {
            RunMarks marks = RunLog.Marks(lines: new[] { "marks leaves=1 seconds=0.000 home=none found=none seed=4294967295 mind=0.3,0.6,0.7" })!;
            Assert.That(marks.Seed, Is.EqualTo(4294967295u));
            Assert.That(marks.Mind, Is.EqualTo(new[] { 0.3f, 0.6f, 0.7f }));
            foreach (string end in new[] { "", " seed=none mind=none" }) {
                RunMarks none = RunLog.Marks(lines: new[] { "marks leaves=1 seconds=0.000 home=none found=none" + end })!;
                Assert.That(none.Seed, Is.Null);
                Assert.That(none.Mind, Is.Null);
            }
        }

        [Test, Description("13.60.5 row 2: the marks of a log, and a log with none")]
        public void Marks_OfALog_GiveTheTableHomeAndTheEye() {
            RunMarks? marks = RunLog.Marks(lines: new[] { "head records=1", "marks leaves=650 seconds=0.512 home=0.000,0.625,28.750 found=1.000,1.655,3.200,29.400,25.500", BOXES });
            Assert.That(marks!.Leaves, Is.EqualTo(650));
            Assert.That(marks.Seconds, Is.EqualTo(0.512f).Within(1e-6f));
            Assert.That(marks.Home, Is.EqualTo(new[] { 0f, 0.625f, 28.75f }));
            Assert.That(marks.Found, Is.EqualTo(new[] { 1f, 1.655f, 3.2f, 29.4f, 25.5f }));
            RunMarks? none = RunLog.Marks(lines: new[] { "marks leaves=1 seconds=0.000 home=none found=none" });
            Assert.That(none!.Home, Is.Null);
            Assert.That(none.Found, Is.Null);
            Assert.That(RunLog.Marks(lines: new[] { BOXES }), Is.Null);
            Assert.That(RunLog.Records(lines: new[] { "marks leaves=1 seconds=0.000 home=none found=none" }).Count, Is.EqualTo(0));
        }

        [Test, Description("13.60.4 row 6: Home found from a place where a box is on the line, and in the open")]
        public void HiddenAt_ABoxOnTheLine_IsTrue_AndInTheOpen_IsFalse() {
            float[,] boxes = { { 0f, 0f, 5f, 2f, 2f, 2f } };
            Assert.That(RunMarks.Hidden(boxes: boxes, eye: new[] { 0f, 1.6f, 0f, 0f, 30f }, home: new[] { 0f, 0.6f, 10f }), Is.True);
            Assert.That(RunMarks.Hidden(boxes: boxes, eye: new[] { 3f, 1.6f, 0f, 0f, 30f }, home: new[] { 3f, 0.6f, 10f }), Is.False);
            var level = new LevelRuns(name: "Level_9");
            string[] run = oneRun(second: 2f, tops: new[] { 1, 2 });
            level.Add(lines: new[] { run[0], "marks leaves=650 seconds=0.512 home=0.000,0.625,10.000 found=0.000,1.600,-3.000,0.000,30.000", run[1], run[2], run[3] });
            level.Add(lines: run);
            Assert.That(level.Report(), Does.Contain("at rest with no button 2.0 s | longest frame 1.000 s | table 650 leaves 0.512 s | home found hidden").And.Contain("table none | home not found"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The runs of a level

        [Test]
        public void Level_OfThreeRuns_GivesTheMeanSameness_TheSameOrders_AndTheSecondsOverTheQuickest() {
            var level = new LevelRuns(name: "Level_9");
            level.Add(lines: oneRun(second: 2f, tops: new[] { 1, 2 }));
            level.Add(lines: oneRun(second: 2f, tops: new[] { 1, 2 }));
            level.Add(lines: oneRun(second: 4f, tops: new[] { 1 }));
            Assert.That(level.Count, Is.EqualTo(3));
            float mean = level.MeanSame(same_pairs: out int same);
            Assert.That(mean, Is.EqualTo((1f + 0.5f + 0.5f) / 3f).Within(1e-6f));
            Assert.That(same, Is.EqualTo(1));
            Assert.That(level.SecondsOverQuickest(), Is.EqualTo((8f / 3f) / 2f).Within(1e-5f));
            Assert.That(level.Report(), Does.Contain("Level_9 run1 | log sec 2.0 | order 1>2").And.Contain("mean same 0.667 pairs 1-2 1.00, 1-3 0.50, 2-3 0.50 | same pairs 1"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>One record with the button that was given.</summary>
        static string still(string dt, int ground, string given, string speed, string code) {
            return "n1 f1 r1 dt" + dt + " p0.000,0.055,0.000 h0.000 v" + speed + " u0.000 g" + ground + " b" + given + "/none " + code + " s0";
        }

        /// <summary>One record of a log as the game writes it.</summary>
        static string record(string dt, string y, int ground, string code, string speed) {
            return "n1 f1 r1 dt" + dt + " p0.000," + y + ",0.000 h0.000 v" + speed + " u0.000 g" + ground + " bnone/none " + code + " s0";
        }

        /// <summary>A record of a body that stands on the top of a box, at the ahead place z, with the feet at the top.</summary>
        static TraceRecord stand(float z, float top) {
            return new TraceRecord(time: 0.02f, x: 0f, y: top + BoxOrder.FEET, z: z, grounded: true, speed: 0f, code: "G03");
        }

        /// <summary>A record with a reason, for the facts.</summary>
        static TraceRecord call(float dt, float y, string code, float speed = 0f) {
            return new TraceRecord(time: dt, x: 0f, y: y, z: 0f, grounded: true, speed: speed, code: code);
        }

        /// <summary>The lines of a log of a run that lasts the seconds, on the boxes in order (1 is at ahead 0 and 2 at ahead 5).</summary>
        static string[] oneRun(float second, int[] tops) {
            var parts = new List<string>();
            foreach (int box in tops) {
                parts.Add("n1 f1 r1 dt" + (second / tops.Length).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture)
                    + " p0.000," + (box == 1 ? "1.055,0.000" : "2.055,5.000") + " h0.000 v0.000 u0.000 g1 bnone/none G03 s0");
            }
            return new[] { "head records=" + tops.Length, BOXES, string.Join(" ; ", parts), "end records " + tops.Length + " lines 1" };
        }
    }
}
