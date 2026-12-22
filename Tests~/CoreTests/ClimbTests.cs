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
    public class ClimbTests {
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
        // Climb

        [Test]
        public void Next_ABlockAhead_OnTheGround_GivesRunAndUp_AndIsOn() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(rig.Climb.On, Is.True);
            Assert.That(rig.Climb.Top, Is.EqualTo(FLOOR + 1f).Within(0.01f));
        }

        [Test]
        public void Next_NoBlockAhead_OrInTheAir_DoesNotBegin() {
            using var floor = new Rig(rise: 0f);
            Assert.That(floor.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _), Is.False);
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: false, time: 0.0, seek: false, held: out _), Is.False);
            Assert.That(rig.Climb.On, Is.False);
        }

        [Test]
        public void Next_WhenTheHeadingIs20DegreesOff_GivesATurnButtonAlone() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 20f, grounded: true, time: 0.1, seek: false, held: out WalkButtons left), Is.True);
            Assert.That(left, Is.EqualTo(WalkButtons.Left));
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: -20f, grounded: true, time: 0.2, seek: false, held: out WalkButtons right), Is.True);
            Assert.That(right, Is.EqualTo(WalkButtons.Right));
        }

        [Test]
        public void Next_WhenTheFeetAreAtTheTop_Ends_AndCountsTheClimb() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 0.5f, z: 3.9f, heading: 0f, grounded: false, time: 0.4, seek: false, held: out _), Is.True, "still on the way up");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 1f, z: 4.3f, heading: 0f, grounded: true, time: 0.9, seek: false, held: out _), Is.False);
            Assert.That(rig.Climb.On, Is.False);
            Assert.That(rig.Climb.Climbs, Is.EqualTo(1));
            Assert.That(rig.Climb.Failures, Is.EqualTo(0));
        }

        [Test]
        public void Next_After8Seconds_Ends_CountsAFailure_AndWaits2Seconds() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 3.9f, heading: 0f, grounded: true, time: 8.5, seek: false, held: out _), Is.False);
            Assert.That(rig.Climb.Failures, Is.EqualTo(1));
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 9.0, seek: false, held: out _), Is.False, "in the pause");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 10.6, seek: false, held: out _), Is.True, "after the pause");
        }

        [Test]
        public void Next_TakesNoMemory() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 1; n <= 100; n++) {
                rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: n % 2 == 0 ? 0f : 20f, grounded: true, time: n * 0.01, seek: false, held: out _);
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
        // Climb with seek (13.49)

        [Test]
        public void Seek_ABlockStraightAhead_GivesRunAndUp() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
        }

        [Test]
        public void Seek_TheBodyIs40DegreesFromTheFace_GivesTheTurnButtonAlone() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 40f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left));
            using var line = new Rig(rise: 1f);
            Assert.That(line.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 40f, grounded: true, time: 0.0, seek: false, held: out _), Is.False, "the line of 13.48 does not see it");
        }

        [Test]
        public void Seek_ABlock1mAside_GoesToTheShiftThenFacesThenClimbs() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left), "turns to the place of the shift");
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 0.1, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "goes to the place, B and up: B alone does not move the body");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 1.0, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Right), "turns to the face");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 1.2, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "goes at the face");
        }

        [Test]
        public void Seek_ABlockBehind_AndABlockOf15m_DoNotBegin() {
            using var behind = new Rig(rise: 1f);
            Assert.That(behind.Climb.Next(x: 0f, y: Stand(), z: 6.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out _), Is.False, "behind");
            using var high = new Rig(rise: 1.5f);
            Assert.That(high.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out _), Is.False, "1.5 m");
        }

        [Test]
        public void Seek_False_ABlock1mAside_DoesNotBegin() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _), Is.False);
        }

        [Test]
        public void Seek_TakesNoMemory() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 1; n <= 100; n++) {
                rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: n % 2 == 0 ? 0f : -90f, grounded: true, time: n * 0.01, seek: true, held: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test]
        public void Seek_AGuideWithHomeNotKnown_AndABlock1mAside_Climbs_AndWithHomeKnown_DoesNot() {
            float[,] boxes = { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 1f, 1f, 1f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            know.Look(eye_x: 1.25f, eye_y: 6f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            know.Look(eye_x: 1.25f, eye_y: 6f, eye_z: 8f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            var unknown = new Guide(known: know);
            unknown.Plan(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(unknown.Climbing, Is.True, "Home not known");
            var known = new Guide(known: know);
            known.SeeHome(home_x: 10f, home_z: 2.5f);
            known.Plan(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(known.Climbing, Is.False, "Home known");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The middle of a block, the try again, the fall (13.50)

        [Test]
        public void BlockSide_AOneMBlock_GivesItsMiddle_AHalfMBlock_Too() {
            using var one = new Rig(rise: 1f);
            Assert.That(one.Ways.BlockSide(x: 0.25f, z: 2.5f, heading: 0f, at: 1.6f, feet: FLOOR, middle: out float middle), Is.True);
            Assert.That(middle, Is.EqualTo(-0.25f).Within(0.07f), "1 m block, middle at x 0");
            using var half = new Rig(rise: 1f, width: 0.5f, across: 1f);
            Assert.That(half.Ways.BlockSide(x: 0.9f, z: 2.5f, heading: 0f, at: 1.6f, feet: FLOOR, middle: out middle), Is.True);
            Assert.That(middle, Is.EqualTo(0.1f).Within(0.07f), "0.5 m block, middle at x 1");
        }

        [Test]
        public void BlockSide_AWideFace_IsNotABlock() {
            using var wide = new Rig(rise: 1f, width: 3f);
            Assert.That(wide.Ways.BlockSide(x: 0f, z: 2.5f, heading: 0f, at: 1.6f, feet: FLOOR, middle: out _), Is.False);
        }

        [Test]
        public void Seek_AWideFace_IsFacedWhereTheBodyIs_WithNoShift() {
            using var rig = new Rig(rise: 1f, width: 3f);
            Assert.That(rig.Climb.Next(x: 0.8f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
        }

        [Test]
        public void Seek_ABlockBodyIsOffTheMiddleOf_GoesToTheMiddleFirst() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: 0.3f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left), "to the middle at x 0");
        }

        [Test]
        public void Seek_AHalfMBlockAside_GoesToItsMiddle() {
            using var rig = new Rig(rise: 1f, width: 0.5f, across: 2.25f);
            Assert.That(rig.Climb.Next(x: 3.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left));
            Assert.That(rig.Climb.Next(x: 2.65f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 0.5, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "not at the middle yet");
            Assert.That(rig.Climb.Next(x: 2.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 1.0, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Right), "at the middle: turns to the face");
        }

        [Test]
        public void Next_ATryThatStandsStillWithNoRise_For1Second_GoesBackWithDownAlone_AndGoesAtTheFaceAgain() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 20f, grounded: true, time: 0.9, seek: false, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.Not.EqualTo(WalkButtons.Down), "not yet 1 second");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 20f, grounded: true, time: 1.2, seek: false, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Down), "back, with no turn");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 3.3f, heading: 20f, grounded: true, time: 1.3, seek: false, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Down), "not 0.5 m back yet");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 3.0f, heading: 20f, grounded: true, time: 1.5, seek: false, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left), "0.5 m back: turns to the face again");
            Assert.That(rig.Climb.Failures, Is.EqualTo(0));
        }

        [Test]
        public void Next_AGoThatIsHeldAtAWall_For1Second_BecomesATry_AndIsSentBackAfter1SecondMore() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 10.0, seek: true, held: out _);
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 10.9, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "not yet 1 second: still going to the place");
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 11.2, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Right), "held for 1 second: the try begins and turns to the face");
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 12.5, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Down), "then the try is held for 1 second: back");
            Assert.That(rig.Climb.Failures, Is.EqualTo(0));
        }

        [Test]
        public void Next_ASecondGoFromTheSamePlace_ThatFacesItAtItsFirstCall_IsGiven1SecondAgain() {
            using var rig = new Rig(rise: 1f);
            // 2.2 ahead: the side of the block is out of reach, so its face at the place of the shift is taken.
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.2f, heading: -90f, grounded: true, time: 10.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "it faces the place: it goes");
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand() - 1f, z: 2.2f, heading: -90f, grounded: true, time: 10.1, seek: true, held: out _), Is.False, "it fell: the climb ends");
            double time = 13.0;
            for (int n = 0; n < Climb.LOOK_EVERY && !rig.Climb.On; n++) {
                time += 0.01;
                rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.2f, heading: -90f, grounded: true, time: time, seek: true, held: out held);
            }
            Assert.That(rig.Climb.On, Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "the time of the first go does not count");
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.2f, heading: -90f, grounded: true, time: time + 0.9, seek: true, held: out held);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "not yet 1 second");
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.2f, heading: -90f, grounded: true, time: time + 1.2, seek: true, held: out held);
            Assert.That(held, Is.EqualTo(WalkButtons.Right), "held for 1 second: the try begins and turns to the face");
        }

        [Test]
        public void Next_AGoThatTurnsFor3Seconds_IsNotHeld() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out _);
            for (int n = 1; n <= 3; n++) {
                Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: n * 1.0, seek: true, held: out WalkButtons held), Is.True);
                Assert.That(held, Is.EqualTo(WalkButtons.Left), "turn " + n);
            }
            Assert.That(rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: 3.5, seek: true, held: out WalkButtons going), Is.True);
            Assert.That(going, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "the turn put the mark: 0.5 s after it is not held");
        }

        [Test]
        public void Next_AGoThatMovesToThePlace_IsNotHeld() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 1.25f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: true, held: out _);
            for (int n = 1; n <= 6; n++) {
                Assert.That(rig.Climb.Next(x: 1.25f - (0.15f * n), y: Stand(), z: 2.5f, heading: -90f, grounded: true, time: n * 0.5, seek: true, held: out WalkButtons held), Is.True);
                Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "call " + n);
            }
        }

        [Test]
        public void Next_ABodyThatMovesToTheFace_IsNotSentBack() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            for (int n = 1; n <= 6; n++) {
                Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f + (0.25f * n), heading: 0f, grounded: true, time: n * 0.5, seek: false, held: out WalkButtons held), Is.True);
                Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "call " + n);
            }
        }

        [Test]
        public void Next_ABodyThatKeepsRising_IsNotSentBack() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.9f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            for (int n = 1; n <= 6; n++) {
                Assert.That(rig.Climb.Next(x: 0f, y: Stand() + (0.12f * n), z: 3.9f, heading: 0f, grounded: false, time: n * 0.5, seek: false, held: out WalkButtons held), Is.True);
                Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "call " + n);
            }
        }

        [Test]
        public void Next_TheFeetAtTheTopInTheAir_IsNotTheEnd_OnTheTopItIs() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 1f, z: 3.9f, heading: 0f, grounded: false, time: 0.5, seek: false, held: out WalkButtons held), Is.True, "in the air");
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(rig.Climb.Climbs, Is.EqualTo(0));
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 1f, z: 4.3f, heading: 0f, grounded: true, time: 0.8, seek: false, held: out _), Is.False, "on the top");
            Assert.That(rig.Climb.Climbs, Is.EqualTo(1));
        }

        [Test]
        public void Next_AfterTwoTimesBack_AThirdFailedTry_GivesUp_WithAPause() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 0f, grounded: true, time: 1.2, seek: false, held: out _);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.0f, heading: 0f, grounded: true, time: 1.3, seek: false, held: out WalkButtons held);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "second try");
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.0f, heading: 0f, grounded: true, time: 2.5, seek: false, held: out held);
            Assert.That(held, Is.EqualTo(WalkButtons.Down), "second back");
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 2.6, seek: false, held: out held);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "third try");
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 3.8, seek: false, held: out _), Is.False, "given up");
            Assert.That(rig.Climb.Failures, Is.EqualTo(1));
            Assert.That(rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 4.0, seek: false, held: out _), Is.False, "in the pause");
        }

        [Test]
        public void Next_WhenTheBodyHasFalled05mUnderTheStart_Ends_AsAFailure() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() - 0.6f, z: 3.0f, heading: 0f, grounded: false, time: 0.3, seek: false, held: out _), Is.False);
            Assert.That(rig.Climb.On, Is.False);
            Assert.That(rig.Climb.Failures, Is.EqualTo(1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The top is under the body, and the run that goes too far (13.52)

        [Test]
        public void Next_TheFeetAtTheTop_OnTheGround_ButAgainstTheWall_IsNotTheEnd() {
            using var rig = new Rig(rise: 1f);
            rig.Climb.Next(x: 0f, y: Stand(), z: 3.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 1f, z: 3.9f, heading: 0f, grounded: true, time: 0.5, seek: false, held: out WalkButtons held), Is.True, "against the wall");
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(rig.Climb.Climbs, Is.EqualTo(0));
            Assert.That(rig.Climb.Next(x: 0f, y: Stand() + 1f, z: 4.3f, heading: 0f, grounded: true, time: 0.8, seek: false, held: out _), Is.False, "over the top");
            Assert.That(rig.Climb.Climbs, Is.EqualTo(1));
        }

        [Test]
        public void Next_ARunOf4mFromTheStartOfTheTry_GivesUp_AndOf35m_DoesNot() {
            using var near = new Rig(rise: 1f);
            near.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(near.Climb.Next(x: 0f, y: Stand(), z: 6.0f, heading: 0f, grounded: true, time: 0.5, seek: false, held: out _), Is.True, "3.5 m");
            using var far = new Rig(rise: 1f);
            far.Climb.Next(x: 0f, y: Stand(), z: 2.5f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            Assert.That(far.Climb.Next(x: 0f, y: Stand(), z: 7.0f, heading: 0f, grounded: true, time: 0.5, seek: false, held: out _), Is.False, "4.5 m");
            Assert.That(far.Climb.Failures, Is.EqualTo(1));
            Assert.That(far.Climb.On, Is.False);
        }
        [Test, Description("13.57: a block to the right is met along 90 degrees, and not along -90")]
        public void BlockAhead_ABlockToTheRight_IsMetAlong90_AndNotAlongMinus90() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Ways.BlockAhead(x: -2f, z: 4.5f, heading: 90f, length: 3f, feet: FLOOR, top: out float top, face: out float face), Is.True);
            Assert.That(top, Is.EqualTo(FLOOR + 1f).Within(0.01f));
            Assert.That(face, Is.EqualTo(1.5f).Within(0.3f));
            Assert.That(rig.Ways.BlockAhead(x: -2f, z: 4.5f, heading: -90f, length: 3f, feet: FLOOR, top: out _, face: out _), Is.False);
        }

        [Test, Description("13.57: along 90 degrees the right is back, so the middle of a block that is more ahead is under 0")]
        public void BlockSide_Along90_WithTheMiddleOfTheBlockAheadOfTheLine_IsToTheLeft() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Ways.BlockSide(x: -2f, z: 4.2f, heading: 90f, at: 1.6f, feet: FLOOR, middle: out float middle), Is.True);
            Assert.That(middle, Is.EqualTo(-0.3f).Within(0.07f));
        }

        [Test, Description("13.57: a block to the right that is a little ahead: the part goes ahead to the middle of its side, then at it")]
        public void Seek_ABlockToTheRightALittleAhead_GoesToTheMiddleOfItsSide() {
            using var rig = new Rig(rise: 1f);
            Assert.That(rig.Climb.Next(x: -2f, y: Stand(), z: 3.2f, heading: 90f, grounded: true, time: 0.0, seek: true, held: out WalkButtons held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Left), "the place is ahead, and the body looks to the right");
            Assert.That(rig.Climb.Next(x: -2f, y: Stand(), z: 4.5f, heading: 90f, grounded: true, time: 0.5, seek: true, held: out held), Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up), "it is at the place, and faces the side");
        }

        [Test, Description("13.57: the point ahead of the body on the top is taken along the aim: just over the near edge the climb is done")]
        public void Next_JustOverTheNearEdgeOfTheTop_IsDone_AlongEachAim() {
            using var ahead = new Rig(rise: 1f);
            ahead.Climb.Next(x: 0f, y: Stand(), z: 3f, heading: 0f, grounded: true, time: 0.0, seek: false, held: out _);
            ahead.Climb.Next(x: 0f, y: Stand() + 1f, z: 4.05f, heading: 0f, grounded: true, time: 0.5, seek: false, held: out _);
            Assert.That(ahead.Climb.Climbs, Is.EqualTo(1), "along 0 degrees");
            using var right = new Rig(rise: 1f);
            right.Climb.Next(x: -1.5f, y: Stand(), z: 4.5f, heading: 90f, grounded: true, time: 0.0, seek: false, held: out _);
            right.Climb.Next(x: -0.45f, y: Stand() + 1f, z: 4.5f, heading: 90f, grounded: true, time: 0.5, seek: false, held: out _);
            Assert.That(right.Climb.Climbs, Is.EqualTo(1), "along 90 degrees");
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
            public Climb Climb { get; }

            public Rig(float rise, float width = 1f, float across = 0f) {
                float[,] boxes = rise > 0f ? new float[,] { { 0f, 1f, 5f, 24f, 0.5f, 10f }, { across, 1.5f, 4.5f, width, rise, 1f } } : new float[,] { { 0f, 1f, 5f, 24f, 0.5f, 10f } };
                Known know = GuideMindTests.Make(boxes: boxes);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 2f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 8f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                Tree tree = know.Map;
                var joins = new Joins(tree: tree);
                Ways = new Ways(tree: tree, joins: joins);
                Climb = new Climb(ways: Ways);
            }

            public void Dispose() {
            }
        }
    }
}
