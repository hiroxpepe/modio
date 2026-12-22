// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The turn of the body to look round, when no edge to go to is known (docs/modio_spec.md 13.7). The state of the body is put at
    /// each call; no test turns or moves a body.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LookRoundTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The time of one call, in seconds.</summary>
        const double FRAME = 0.02;

        /// <summary>The way of Look that turns first to the back.</summary>
        const int BACK_WAY = 2;

        /// <summary>How far the body may be off the heading that it was asked to face, in degrees.</summary>
        const float FACE_STEP = 5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>One small floor with nothing round it.</summary>
        static readonly float[,] FLOOR = { { 1f, 0f, 1f, 2f, 1f, 2f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WithNoEdgeToGoTo_GivesATurnButtonAlone_AndTheReason() {
            Guide guide = make(mind: null);
            WalkButtons held = call(guide: guide, heading: 0f, frame: 0);
            Assert.That(held, Is.EqualTo(WalkButtons.Right).Or.EqualTo(WalkButtons.Left));
            Assert.That(guide.Note, Does.Match("turn -?\\d+ (own_edge|no_edge_in_view) "));
            Assert.That(guide.Ended, Is.False);
        }

        [Test]
        public void Next_WhileTheBodyDoesNotFaceTheWay_KeepsTheButton_AndLetsGoWhenItDoes() {
            Guide guide = make(mind: null);
            WalkButtons first = call(guide: guide, heading: 0f, frame: 0);
            float turn = turnOf(note: guide.Note);
            for (int frame = 1; frame < 50; frame++) {
                Assert.That(call(guide: guide, heading: 0f, frame: frame), Is.EqualTo(first), "frame " + frame);
            }
            call(guide: guide, heading: turn, frame: 50);
            WalkButtons after = call(guide: guide, heading: turn, frame: 51);
            Assert.That(after == first && turnOf(note: guide.Note) == turn, Is.False, "it asks for the same turn again");
        }

        [Test]
        public void Next_WithHomeSeenAndNoWayToIt_EndsOnlyAfterTheTurns() {
            Guide guide = make(mind: null);
            guide.SeeHome(home_x: 1f, home_z: 28.75f);
            for (int frame = 0; frame < 100; frame++) {
                call(guide: guide, heading: 0f, frame: frame);
            }
            Assert.That(guide.Ended, Is.False, "it ended before it faced the way it asked for");
            float heading = 0f;
            for (int frame = 100; frame < 1000 && !guide.Ended; frame++) {
                WalkButtons held = call(guide: guide, heading: heading, frame: frame);
                heading += held == WalkButtons.Right ? FACE_STEP : held == WalkButtons.Left ? -FACE_STEP : 0f;
            }
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.ReachedHome, Is.False);
        }

        [Test]
        public void Next_WithTheWayOfLookToTheBack_TurnsFirstToTheBack_AndWithNoMindDoesNot() {
            Guide back = make(mind: new StubMind { Seed = seedOfLook(way: BACK_WAY) });
            Guide side = make(mind: null);
            call(guide: back, heading: 0f, frame: 0);
            call(guide: side, heading: 0f, frame: 0);
            Assert.That(Math.Abs(turnOf(note: back.Note)), Is.EqualTo(180f));
            Assert.That(Math.Abs(turnOf(note: side.Note)), Is.LessThan(180f));
        }

        [Test]
        public void Next_AtTheCallThatBeginsATurn_MakesNoGarbage() {
            call(guide: make(mind: null), heading: 0f, frame: 0);
            Guide guide = make(mind: null);
            long before = GC.GetAllocatedBytesForCurrentThread();
            call(guide: guide, heading: 0f, frame: 0);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(guide.Note, Does.Contain("turn "));
            Assert.That(bytes, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A guide that has looked over the small floor from its middle, to all the sides and down.</summary>
        static Guide make(StubMind? mind) {
            Known know = GuideMindTests.Make(boxes: FLOOR);
            for (int side = 0; side < 8; side++) {
                know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 0.5f, heading_degrees: side * 45f, reach: 20f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            }
            return new Guide(known: know) { Mind = mind };
        }

        /// <summary>One plan of the guide with the body at rest in the first leaf of the floor.</summary>
        static WalkButtons call(Guide guide, float heading, int frame) {
            return guide.Plan(x: 0.5f, y: 1f + Guide.FEET, z: 0.5f, heading: heading, speed: 0f, speed_up: 0f, grounded: true, time: frame * FRAME);
        }

        /// <summary>The degrees of the turn that a note tells, or 0 when it tells none.</summary>
        static float turnOf(string note) {
            int at = note.IndexOf(value: "turn ", comparisonType: StringComparison.Ordinal);
            return at < 0 ? 0f : float.Parse(s: note.Substring(startIndex: at + 5).Split(' ')[0], provider: System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>The first seed whose habit has the way of Look.</summary>
        static uint seedOfLook(int way) {
            for (uint seed = 1u; seed < 10000u; seed++) {
                if (Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS) == way) {
                    return seed;
                }
            }
            throw new InvalidOperationException("no seed gives the way " + way);
        }
    }
}
