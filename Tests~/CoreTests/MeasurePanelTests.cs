// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core.World;
using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The panels that a run went over, and how much two runs are different by them (docs/modio_spec.md 13.61).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MeasurePanelTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The height of the body on a floor whose top is at 0.5 m.</summary>
        const float ON_FLOOR = 0.555f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>A floor of 4 m by 4 m with its top at 0.5 m: 16 panels of 1 m.</summary>
        static readonly float[,] FLOOR = { { 2f, 0f, 2f, 4f, 0.5f, 4f } };

        /// <summary>A floor of 2.5 m by 2.5 m: 4 panels of 1 m and a ring of panels of 0.25 m.</summary>
        static readonly float[,] SMALL = { { 1.25f, 0f, 1.25f, 2.5f, 0.5f, 2.5f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The panels of a run

        [Test]
        public void Of_ARunOverThreePanels_HasEachOnce_AlsoWhenItComesBack() {
            var cells = new PlaneCells(boxes: FLOOR);
            HashSet<int> path = PanelPath.Of(cells: cells, records: run((0.5f, 0.5f), (0.5f, 1.5f), (0.5f, 2.5f), (0.5f, 1.5f), (0.5f, 0.5f)));
            Assert.That(path.Count, Is.EqualTo(3));
        }

        [Test]
        public void Of_ABodyInTheAir_OrOverAnotherHeight_OrOutOfTheFloor_HasNoPanel() {
            var cells = new PlaneCells(boxes: FLOOR);
            var records = new List<TraceRecord> { at(x: 0.5f, y: ON_FLOOR, z: 0.5f, grounded: false), at(x: 1.5f, y: ON_FLOOR + 0.2f, z: 0.5f), at(x: -0.1f, y: ON_FLOOR, z: 0.5f) };
            Assert.That(PanelPath.Of(cells: cells, records: records), Is.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // How much two runs are different

        [Test]
        public void Difference_OfTheSameRun_IsZero_AndOfTwoWithNoPanelInBoth_IsOne() {
            Assert.That(difference(FLOOR, run((0.5f, 0.5f), (0.5f, 1.5f)), run((0.5f, 0.5f), (0.5f, 1.5f))), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(difference(FLOOR, run((0.5f, 0.5f), (0.5f, 1.5f)), run((2.5f, 0.5f), (2.5f, 1.5f))), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Difference_WithOnePanelOfFourInBoth_IsTheLimit() {
            float found = difference(FLOOR, run((0.5f, 0.5f), (0.5f, 1.5f), (0.5f, 2.5f), (0.5f, 3.5f)), run((0.5f, 0.5f), (1.5f, 0.5f), (2.5f, 0.5f), (3.5f, 0.5f)));
            Assert.That(found, Is.EqualTo(PanelPath.DIFFERENT).Within(1e-5f));
        }

        [Test]
        public void Difference_OfARunThatOnlyGoesAboutMore_IsZero() {
            float found = difference(FLOOR, run((0.5f, 0.5f)), run((0.5f, 0.5f), (1.5f, 0.5f), (2.5f, 0.5f), (3.5f, 0.5f)));
            Assert.That(found, Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void Difference_IsByTheArea_AndNotByTheNumberOfPanels() {
            float found = difference(SMALL, run((0.75f, 0.75f), (0.75f, 0.1f)), run((0.75f, 0.75f), (0.1f, 0.75f)));
            Assert.That(found, Is.EqualTo(1f - (1f / 1.0625f)).Within(1e-5f), "a panel of 1 m in both, and one of 0.25 m that is not");
        }

        [Test]
        public void Difference_WithARunOfNoPanel_IsZero() {
            Assert.That(difference(FLOOR, run(), run((0.5f, 0.5f))), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The report of a level

        [Test]
        public void Report_HasTheDifferenceOfEachPair_AndHowManyPairsAreDifferentWays() {
            var level = new LevelRuns(name: "Level_9");
            level.Add(lines: log("0.500,0.555,0.500"));
            level.Add(lines: log("0.500,0.555,0.500"));
            level.Add(lines: log("2.500,0.555,2.500"));
            Assert.That(level.Report(), Does.Contain("Level_9 panels different mean 0.667 pairs 1-2 0.00, 1-3 1.00, 2-3 1.00 | median 1.00 | different ways: 2 of 3 pairs"));
        }

        [Test, Description("13.61.3: the median of the pairs is the number that the aim is set on")]
        public void MiddleOf_ThreeOfTwoAndOfNone() {
            Assert.That(LevelRuns.MiddleOf(numbers: new List<float> { 0.9f, 0.1f, 0.75f }), Is.EqualTo(0.75f));
            Assert.That(LevelRuns.MiddleOf(numbers: new List<float> { 0.2f, 0.8f }), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(LevelRuns.MiddleOf(numbers: new List<float>()), Is.EqualTo(0f));
        }

        [Test, Description("13.4.10 row 3: the rows that the moves were picked from are in the report, one for each pick")]
        public void Report_HasTheRowOfEachPick() {
            var level = new LevelRuns(name: "Level_9");
            level.Add(lines: new[] { "head records=5", "boxes 1 ; 1:2.000,0.000,2.000,4.000,0.500,4.000", frame(wish: "x0,0.000,0.000") + " ; " + frame(wish: "x3,1.000,12.000") + " ; " + frame(wish: "x3,1.000,12.000") + " ; " + frame(wish: "x3,1.000,14.000") + " ; " + frame(wish: "x10,2.000,14.000"), "end records 5 lines 1" });
            Assert.That(level.Report(), Does.Contain("picks 3 rows 3 3 10"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>How much two runs over the boxes are different.</summary>
        static float difference(float[,] boxes, List<TraceRecord> first, List<TraceRecord> second) {
            var cells = new PlaneCells(boxes: boxes);
            return PanelPath.Difference(cells: cells, first: PanelPath.Of(cells: cells, records: first), second: PanelPath.Of(cells: cells, records: second));
        }

        /// <summary>The records of a body on the floor at each place.</summary>
        static List<TraceRecord> run(params (float x, float z)[] places) {
            var records = new List<TraceRecord>();
            foreach ((float x, float z) in places) {
                records.Add(at(x: x, y: ON_FLOOR, z: z));
            }
            return records;
        }

        /// <summary>A record of a body at a place.</summary>
        static TraceRecord at(float x, float y, float z, bool grounded = true) {
            return new TraceRecord(time: 0.02f, x: x, y: y, z: z, grounded: grounded, speed: 0f, code: "G03");
        }

        /// <summary>A record of a frame with a wish.</summary>
        static string frame(string wish) {
            return "n1 f1 r1 dt0.0200 p0.500,0.555,0.500 h0.000 v0.000 u0.000 g1 bnone/none G03 s0 " + wish;
        }

        /// <summary>The lines of a log of one record on the floor of 4 m.</summary>
        static string[] log(string place) {
            return new[] { "head records=1", "boxes 1 ; 1:2.000,0.000,2.000,4.000,0.500,4.000", "n1 f1 r1 dt0.0200 p" + place + " h0.000 v0.000 u0.000 g1 bnone/none G03 s0", "end records 1 lines 1" };
        }
    }
}
