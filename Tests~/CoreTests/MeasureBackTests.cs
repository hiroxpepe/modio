// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Globalization;

using NUnit.Framework;

using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The count of the goes back in a run (docs/modio_spec.md 13.40.7): how far the body was behind the highest ahead place it had
    /// been at, in the first 25 seconds, and how many runs of a level went back more than 1 m.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MeasureBackTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The facts of a run

        [Test]
        public void BackMost_IsTheDropFromTheHighestAheadPlace() {
            var facts = new RunFacts(records: new List<TraceRecord> { at(1f, 0f), at(1f, 3f), at(1f, 5f), at(1f, 3.5f), at(1f, 4f) });
            Assert.That(facts.BackMost, Is.EqualTo(1.5f).Within(1e-5f));
        }

        [Test]
        public void BackMost_OfARunThatOnlyGoesAhead_IsZero() {
            var facts = new RunFacts(records: new List<TraceRecord> { at(1f, 0f), at(1f, 2f), at(1f, 2f), at(1f, 6f) });
            Assert.That(facts.BackMost, Is.EqualTo(0f));
        }

        [Test]
        public void BackMost_LooksOnlyAtTheFirst25Seconds() {
            var records = new List<TraceRecord> { at(5f, 0f), at(5f, 2f), at(5f, 4f), at(5f, 6f), at(5f, 8f), at(5f, 10f), at(5f, 4f) };
            Assert.That(new RunFacts(records: records).BackMost, Is.EqualTo(0f), "a drop at 35 s is outside the first 25 s");
            var inside = new List<TraceRecord> { at(5f, 0f), at(5f, 4f), at(5f, 8f), at(5f, 12f), at(5f, 7f) };
            Assert.That(new RunFacts(records: inside).BackMost, Is.EqualTo(5f).Within(1e-5f), "a drop at 25 s is inside");
        }

        [Test]
        public void BackMost_DoesNotLookAtAFrameThatEndsJustAfter25Seconds() {
            var records = new List<TraceRecord> { at(10f, 0f), at(10f, 6f), at(5.5f, 2f) };
            Assert.That(new RunFacts(records: records).BackMost, Is.EqualTo(0f));
        }

        [Test]
        public void BackMost_LeavesOutFramesInTheAir() {
            var facts = new RunFacts(records: new List<TraceRecord> { at(1f, 0f), at(1f, 5f), new TraceRecord(time: 1f, x: 0f, y: 0f, z: 1f, grounded: false, speed: 0f, code: "G03"), at(1f, 5f) });
            Assert.That(facts.BackMost, Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The runs of a level

        [Test]
        public void Level_Report_HasTheBackMostOfEachRun_AndHowManyRunsWentBackMoreThanOneMetre() {
            var level = new LevelRuns(name: "Level_9");
            level.Add(lines: oneRun(places: new[] { 0f, 4f, 2f }));
            level.Add(lines: oneRun(places: new[] { 0f, 4f, 3.5f }));
            level.Add(lines: oneRun(places: new[] { 0f, 4f, 6f }));
            level.Add(lines: oneRun(places: new[] { 0f, 4f, 3f }));
            Assert.That(level.BackRuns, Is.EqualTo(1), "exactly 1 m back is not more than 1 m");
            string report = level.Report();
            Assert.That(report, Does.Contain("run1 | log sec").And.Contain("back most 2.0"));
            Assert.That(report, Does.Contain("back most 0.5").And.Contain("back most 0.0"));
            Assert.That(report, Does.Contain("went back more than 1 m: 1 of 4"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A record of a body on the ground at the ahead place z, with the time of the frame.</summary>
        static TraceRecord at(float time, float z) {
            return new TraceRecord(time: time, x: 0f, y: 1.055f, z: z, grounded: true, speed: 0f, code: "G03");
        }

        /// <summary>The lines of a log of a run of 1 s a record, at the ahead places.</summary>
        static string[] oneRun(float[] places) {
            var parts = new List<string>();
            foreach (float place in places) {
                parts.Add("n1 f1 r1 dt1.0000 p0.000,1.055," + place.ToString("0.000", CultureInfo.InvariantCulture) + " h0.000 v0.000 u0.000 g1 bnone/none G03 s0");
            }
            return new[] { "head records=" + places.Length, string.Join(" ; ", parts), "end records " + places.Length + " lines 1" };
        }
    }
}
