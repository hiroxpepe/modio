// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The climb of a block by a part of its own, with no search (docs/modio_spec.md 13.48; TASK-148).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ClimberTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 20f;

        /// <summary>The height of the floor, and so of the feet of a body that stands on it (plus the height of the feet over the floor).</summary>
        const float FLOOR = 1.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Ways.BlockAhead

        [Test]
        public void BlockAhead_ABlockOf1m15mAhead_GivesTheTopAndTheFace() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 2.5f, heading: 0f, length: 3f, feet: FLOOR, top: out float top, face: out float face), Is.True);
            Assert.That(top, Is.EqualTo(FLOOR + 1f).Within(0.01f));
            Assert.That(face, Is.EqualTo(1.5f).Within(0.3f));
        }

        [Test]
        public void BlockAhead_ABlockOf15m_IsNone() {
            using var rig = new Rig(rise: 1.5f);
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 2.5f, heading: 0f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False);
        }

        [Test]
        public void BlockAhead_ABlock4mAhead_BehindAndToTheSide_AreNone() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 0.2f, heading: 0f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False, "4 m ahead");
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 2.5f, heading: 180f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False, "behind");
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 2.5f, heading: 90f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False, "to the side");
        }

        [Test]
        public void BlockAhead_AGapOfNoFloorBeforeTheBlock_IsNone_AndWithTheFloorAllTheWay_IsTrue() {
            float[,] gap = { { 0f, 1f, 1f, 24f, 0.5f, 2f }, { 0f, 1f, 6.5f, 24f, 0.5f, 7f }, { 0f, 1.5f, 4.5f, 1f, 1f, 1f } };
            float[,] whole = { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 1f, 1f, 1f } };
            Assert.That(Ahead(boxes: whole), Is.True, "the floor all the way");
            Assert.That(Ahead(boxes: gap), Is.False, "a gap of 1 m before the block");
        }

        [Test]
        public void BlockAhead_AFloorOnly_IsNone() {
            using var rig = new Rig(rise: 0f);
            Assert.That(rig.Ways.BlockAhead(x: 0f, z: 2.5f, heading: 0f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Climber

        [Test]
        public void Next_ABlockAhead_OnTheGround_GivesRunAndUp_AndIsOn() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(rig.Climber.On, Is.True);
            Assert.That(rig.Climber.Top, Is.EqualTo(FLOOR + 1f).Within(0.01f));
        }

        [Test]
        public void Next_NoBlockAhead_OrInTheAir_DoesNotBegin() {
            using var floor = new Rig(rise: 0f);
            Assert.That(floor.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out _), Is.False);
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: false, time: 0.0, held: out _), Is.False);
            Assert.That(rig.Climber.On, Is.False);
        }

        [Test]
        public void Next_WhenTheHeadingIs20DegreesOff_GivesATurnButtonAlone() {
            using var rig = new Rig(rise: 1f);
            rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out _);
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 20f, grounded: true, time: 0.1, held: out WalkButtons left), Is.True);
            Assert.That(left, Is.EqualTo(WalkButtons.Left));
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: -20f, grounded: true, time: 0.2, held: out WalkButtons right), Is.True);
            Assert.That(right, Is.EqualTo(WalkButtons.Right));
        }

        [Test]
        public void Next_WhenTheFeetAreAtTheTop_Ends_AndCountsTheClimb() {
            using var rig = new Rig(rise: 1f);
            rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out _);
            Assert.That(rig.Climber.Next(x: 0f, y: Stand() + 0.5f, z: 3.9f, heading: 0f, grounded: false, time: 0.4, held: out _), Is.True, "still on the way up");
            Assert.That(rig.Climber.Next(x: 0f, y: Stand() + 1f, z: 4.3f, heading: 0f, grounded: true, time: 0.9, held: out _), Is.False);
            Assert.That(rig.Climber.On, Is.False);
            Assert.That(rig.Climber.Climbs, Is.EqualTo(1));
            Assert.That(rig.Climber.Failures, Is.EqualTo(0));
        }

        [Test]
        public void Next_After4Seconds_Ends_CountsAFailure_AndWaits2Seconds() {
            using var rig = new Rig(rise: 1f);
            rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out _);
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 3.9f, heading: 0f, grounded: true, time: 4.5, held: out _), Is.False);
            Assert.That(rig.Climber.Failures, Is.EqualTo(1));
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 5.0, held: out _), Is.False, "in the pause");
            Assert.That(rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 6.6, held: out _), Is.True, "after the pause");
        }

        [Test]
        public void Next_TakesNoMemory() {
            using var rig = new Rig(rise: 1f);
            rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, held: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 1; n <= 100; n++) {
                rig.Climber.Next(x: 0f, y: Stand(), z: 2.5f, heading: n % 2 == 0 ? 0f : 20f, grounded: true, time: n * 0.01, held: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Guide

        [Test]
        public void Next_AGuideWithABlockAhead_AndHomeToTheSide_GivesRunAndUp_AndClimbs() {
            float[,] boxes = { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 1f, 1f, 1f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0f, eye_y: 4.155f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.SeeHome(home_x: 10f, home_z: 2.5f);
            WalkButtons held = guide.Plan(x: 0f, y: Stand(), z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Climbing, Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
        }

        [Test]
        public void Next_AGuideWithTheBlockClimbPutOff_DoesNotClimb() {
            float[,] boxes = { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 1f, 1f, 1f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know) { BlockClimb = false };
            know.Look(eye_x: 0f, eye_y: 4.155f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.SeeHome(home_x: 10f, home_z: 2.5f);
            guide.Plan(x: 0f, y: Stand(), z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Climbing, Is.False);
        }

        [Test]
        public void Next_AGuideWithNoBlockAhead_DoesNotClimb() {
            float[,] boxes = { { 0f, 1f, 5f, 24f, 0.5f, 10f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0f, eye_y: 4.155f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.SeeHome(home_x: 10f, home_z: 2.5f);
            guide.Plan(x: 0f, y: Stand(), z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Climbing, Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when a block is ahead of a body at 1.5 ahead, on the boxes given (all seen).</summary>
        static bool Ahead(float[,] boxes) {
            Known know = GuideMindTests.Make(boxes: boxes);
            know.Look(eye_x: 0f, eye_y: 6f, eye_z: 2f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            know.Look(eye_x: 0f, eye_y: 6f, eye_z: 8f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            know.Look(eye_x: 0f, eye_y: 6f, eye_z: 5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            var ways = new Ways(tree: know.Map, joins: new Joins(tree: know.Map));
            return ways.BlockAhead(x: 0f, z: 1.5f, heading: 0f, length: 4f, feet: FLOOR, top: out _, face: out _);
        }

        /// <summary>The height of a body that stands on the floor.</summary>
        static float Stand() {
            return FLOOR + Guide.FEET;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A floor 24 m across and 10 m ahead, with a block of the rise given at 4 to 5 ahead, 1 m across; all seen.</summary>
        sealed class Rig : IDisposable {
            public Ways Ways { get; }
            public Climber Climber { get; }

            public Rig(float rise) {
                float[,] boxes = rise > 0f ? new float[,] { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 1f, rise, 1f } } : new float[,] { { 0f, 1f, 5f, 24f, 0.5f, 10f } };
                Known know = GuideMindTests.Make(boxes: boxes);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 2f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 8f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                Tree tree = know.Map;
                var joins = new Joins(tree: tree);
                Ways = new Ways(tree: tree, joins: joins);
                Climber = new Climber(ways: Ways);
            }

            public void Dispose() {
            }
        }
    }
}
