// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide gives its steps to the stub mind and takes the doors from it (TASK-081, docs/route_points_spec.md 5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideMindTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two-way map of CellSearchDoorsTests: a jump over a gap of 3 m (11 steps), or a way round (14 steps).
        // The body stands at the start (0, 0, 0) and Home is in the cell (0, 14).
        static CellGuide twoWayGuide() {
            var boxes = new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
            };
            return new CellGuide(boxes: boxes, home_x: 0.5f, home_z: 14.5f);
        }

        static WalkButtons callAt(CellGuide guide, double time) {
            return guide.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With no mind the guide does what it did: no doors in the note")]
        public void Next_WithNoMind_HasNoDoorsInTheNote() {
            var guide = twoWayGuide();
            Assert.That(guide.Mind, Is.Null);
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("way 11"));
            Assert.That(guide.Note, Does.Not.Contain("doors"));
        }

        [Test, Description("With a mind the first note gives the doors (rule D), and the next notes do not")]
        public void Next_WithAMind_GivesTheDoorsOnlyInTheFirstNote() {
            var guide = twoWayGuide();
            guide.Mind = new StubMind();
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("doors fear 50 fatigue 50;"));
            callAt(guide: guide, time: 0.02);
            Assert.That(guide.Note, Does.Not.Contain("doors"));
        }

        [Test, Description("With a seed the first note gives the seed after the doors")]
        public void Note_WithASeed_GivesTheSeedAfterTheDoors() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Start(entry: 0);
            mind.Seed = 12345u;
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("doors fear 30 fatigue 60; seed 12345;"));
        }

        [Test, Description("With no seed the first note has no seed")]
        public void Note_WithNoSeed_HasNoSeed() {
            var guide = twoWayGuide();
            guide.Mind = new StubMind();
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("doors fear 50 fatigue 50;"));
            Assert.That(guide.Note, Does.Not.Contain("seed"));
        }

        [Test, Description("The biggest seed is given with all its digits, and the next note has no seed")]
        public void Note_WithTheBiggestSeed_GivesAllTheDigitsOnce() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Seed = uint.MaxValue;
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("seed 4294967295;"));
            callAt(guide: guide, time: 0.02);
            Assert.That(guide.Note, Does.Not.Contain("seed"));
        }

        [Test, Description("With the doors at the middle the guide takes the jump: a way of 11 steps")]
        public void Next_WithTheMindAtTheMiddle_TakesTheJump() {
            var guide = twoWayGuide();
            guide.Mind = new StubMind();
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("way 11"));
        }

        [Test, Description("After two falls Fear is 0.9, so the guide goes round the gap: a way of 14 steps")]
        public void Next_WithTheMindAfterTwoFalls_TakesTheWayRound() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Fall();
            mind.Fall();
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("way 14"));
            Assert.That(guide.Note, Does.Contain("doors fear 90 fatigue 50;"));
        }

        [Test, Description("The time that passes between two calls goes to the mind")]
        public void Next_PassesTheTimeToTheMind() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.4f);
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            callAt(guide: guide, time: 100.0);
            Assert.That(mind.Fear, Is.EqualTo(0.7f).Within(NEAR));
        }

        [Test, Description("The guide with a mind makes no garbage")]
        public void Next_WithAMind_MakesNoGarbage() {
            var guide = twoWayGuide();
            guide.Mind = new StubMind();
            for (int n = 0; n < 50; n++) {
                callAt(guide: guide, time: n * 0.02);
                _ = guide.NoteLength;
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 50; n < 550; n++) {
                callAt(guide: guide, time: n * 0.02);
                _ = guide.NoteLength;
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
