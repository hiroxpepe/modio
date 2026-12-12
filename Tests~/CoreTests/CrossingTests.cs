// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Unit tests for <see cref="Crossing"/> and <see cref="CrossingDeed"/>
    /// (modio TASK-042). See docs/modio_spec.md 5.7.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CrossingTests {

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The ground ahead, with nothing found where not given.</summary>
        static Ahead ahead(float edge = -1f, float gap = -1f, float next = 0f, float rise = -1f, float rise_height = 0f, float drop = -1f, float length = -1f, float room = -1f) {
            return new Ahead(edge_distance: edge, gap_length: gap, next_height: next, rise_distance: rise, rise_height: rise_height, drop_height: drop, next_length: length, head_room: room);
        }

        /// <summary>A way shut by an edge with nothing under it (row 10).</summary>
        static Ahead shut() => ahead(edge: 0.2f);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // CanJump

        [Test]
        public void CanJump_GivesTheReachOfARunningJump() {
            Assert.That(Crossing.CanJump(length: 2.75f, rise: 1.5f), Is.True);
            Assert.That(Crossing.CanJump(length: 2.9f, rise: 1.5f), Is.False);
            Assert.That(Crossing.CanJump(length: 0f, rise: 1.83f), Is.True);
            Assert.That(Crossing.CanJump(length: 0f, rise: 1.9f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Pick

        [Test]
        public void Pick_FollowsTheTenRows() {
            void row(int no, bool on_ground, Ahead seen, CrossingMotion motion, float blocked) {
                CrossingPick pick = Crossing.Pick(on_ground: on_ground, ahead: seen);
                Assert.That(pick.Motion, Is.EqualTo(motion), "row " + no);
                Assert.That(pick.Blocked, Is.EqualTo(blocked >= 0f), "row " + no);
                Assert.That(pick.BlockedDistance, Is.EqualTo(blocked).Within(0.0001f), "row " + no);
            }
            row(1, false, shut(), CrossingMotion.Keep, -1f);
            row(2, true, ahead(), CrossingMotion.Run, -1f);
            row(3, true, ahead(rise: 0.2f, rise_height: 0.25f), CrossingMotion.Run, -1f);
            row(4, true, ahead(rise: 2f, rise_height: 1f), CrossingMotion.Run, -1f);
            row(5, true, ahead(rise: 0.2f, rise_height: 1f), CrossingMotion.Jump, -1f);
            row(6, true, ahead(rise: 0.2f, rise_height: 2f), CrossingMotion.Stop, 0.2f);
            row(7, true, ahead(edge: 2f), CrossingMotion.Run, -1f);
            row(8, true, ahead(edge: 0.2f, gap: 1f, next: 0f), CrossingMotion.Jump, -1f);
            row(9, true, ahead(edge: 0.2f, drop: 2.25f), CrossingMotion.Walk, -1f);
            row(10, true, shut(), CrossingMotion.Stop, 0.2f);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // CrossingDeed

        [Test]
        public void Step_FacingHomeOnOpenGround_Runs() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step.Turn, Is.EqualTo(0f).Within(0.001f));
            Assert.That(step.Done, Is.False);
        }

        [Test]
        public void Step_FacingAway_TurnsFirst() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 0f, heading: 90f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(step.Turn, Is.EqualTo(-90f).Within(0.001f));
        }

        [Test]
        public void Step_AShutWay_StopsAndTriesTheNextWay() {
            var deed = new CrossingDeed();
            CrossingStep first = deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: shut(), to_home: shut());
            Assert.That(first.Motion, Is.EqualTo(CrossingMotion.Stop));
            CrossingStep next = deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: shut());
            Assert.That(next.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(next.Turn, Is.EqualTo(30f).Within(0.001f));
        }

        [Test]
        public void Step_TheLineToHomeOpenAgain_GoesBackToHome() {
            var deed = new CrossingDeed();
            deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: shut(), to_home: shut());
            CrossingStep step = deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step.Turn, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Step_HomeMet_IsDone() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 9.9f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: true, facing: ahead(), to_home: ahead());
            Assert.That(step.Done, Is.True);
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Idle));
        }

        [Test]
        public void Step_MakesNoBytes() {
            var deed = new CrossingDeed();
            deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                deed.Step(x: 0f, z: i * 0.01f, heading: 0f, y: 0f, ahead_speed: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The length of a jump (modio TASK-044)

        [Test]
        public void Flight_GivesWhereEachWayComesDown() {
            Assert.That(Crossing.Flight(way: CrossingJump.Run, aim: 0f, rise: 0f), Is.EqualTo(3.954f).Within(0.01f));
            Assert.That(Crossing.Flight(way: CrossingJump.Walk, aim: 0f, rise: 0f), Is.EqualTo(1.4625f).Within(0.01f));
            Assert.That(Crossing.Flight(way: CrossingJump.ShortRun, aim: 0f, rise: 0f), Is.EqualTo(1.3542f).Within(0.01f));
            Assert.That(Crossing.Flight(way: CrossingJump.ShortWalk, aim: 0f, rise: 0f), Is.EqualTo(0.5625f).Within(0.01f));
            Assert.That(Crossing.Flight(way: CrossingJump.Still, aim: 1.5f, rise: 1.25f), Is.EqualTo(0.9562f).Within(0.01f));
            Assert.That(Crossing.Flight(way: CrossingJump.Walk, aim: 0f, rise: 1.25f), Is.EqualTo(-1f));
        }

        [Test]
        public void Plan_PicksTheWayThatComesDownNearestTheMiddle() {
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.2f, gap: 0.5f, next: 0f, length: 1.5f)).Way, Is.EqualTo(CrossingJump.Walk));
            CrossingPlan box = Crossing.Plan(ahead: ahead(edge: 0.3f, gap: 0.25f, next: 1.25f, length: 1f));
            Assert.That(box.Way, Is.EqualTo(CrossingJump.Still));
            Assert.That(box.Aim, Is.EqualTo(1.5f));
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.2f, gap: 3f, next: 0f, length: 3f)).Way, Is.EqualTo(CrossingJump.Run));
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.2f, gap: 5f, next: 0f, length: 1f)).Way, Is.EqualTo(CrossingJump.None));
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.2f, drop: 2.25f, length: 2.5f)).Way, Is.EqualTo(CrossingJump.Walk));
        }

        [Test]
        public void Pick_WalksUpToAWalkJump_ThenJumps() {
            Assert.That(Crossing.Pick(on_ground: true, ahead: ahead(edge: 0.8f, gap: 0.5f, next: 0f, length: 1.5f)).Motion, Is.EqualTo(CrossingMotion.Walk));
            Assert.That(Crossing.Pick(on_ground: true, ahead: ahead(edge: 0.2f, gap: 0.5f, next: 0f, length: 1.5f)).Motion, Is.EqualTo(CrossingMotion.Jump));
        }

        [Test]
        public void Step_AShortJump_IsCutInTheAir() {
            var deed = new CrossingDeed();
            Ahead short_gap = ahead(edge: 0.2f, gap: 1.2f, next: -0.5f, length: 1f);
            CrossingStep jump = deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: 3.25f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: short_gap, to_home: short_gap);
            Assert.That(jump.Motion, Is.EqualTo(CrossingMotion.Jump));
            CrossingStep air = deed.Step(x: 0f, z: 0.1f, heading: 0f, y: 0.2f, ahead_speed: 3.25f, home_x: 0f, home_z: 10f, on_ground: false, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(air.Motion, Is.EqualTo(CrossingMotion.CutJump));
        }

        [Test]
        public void Step_AStillJump_StopsJumpsAndPushesOverTheGround() {
            var deed = new CrossingDeed();
            Ahead box = ahead(edge: 0.3f, gap: 0.25f, next: 1.25f, length: 1f);
            CrossingStep step(float y, float speed, bool on_ground) => deed.Step(x: 0f, z: 0f, heading: 0f, y: y, ahead_speed: speed, home_x: 0f, home_z: 10f, on_ground: on_ground, home_met: false, facing: box, to_home: box);
            Assert.That(step(y: 0f, speed: 1f, on_ground: true).Motion, Is.EqualTo(CrossingMotion.Stop));
            Assert.That(step(y: 0f, speed: 0f, on_ground: true).Motion, Is.EqualTo(CrossingMotion.Jump));
            Assert.That(step(y: 0.5f, speed: 0f, on_ground: false).Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(step(y: 1.5f, speed: 0f, on_ground: false).Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step(y: 1.5f, speed: 1.6f, on_ground: false).Motion, Is.EqualTo(CrossingMotion.Idle));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The room over the head (modio TASK-045)

        [Test]
        public void Flight_UnderTooLittleRoom_DoesNotComeDown() {
            Assert.That(Crossing.Flight(way: CrossingJump.Run, aim: 0f, rise: 0f, head_room: 2.25f), Is.EqualTo(-1f));
            Assert.That(Crossing.Flight(way: CrossingJump.Walk, aim: 0f, rise: 0f, head_room: 2.25f), Is.EqualTo(1.4625f).Within(0.01f));
        }

        [Test]
        public void Plan_UnderTooLittleRoom_HasNoWay() {
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.25f, gap: 1f, next: 1.25f, length: 3f)).Way, Is.EqualTo(CrossingJump.Run));
            Assert.That(Crossing.Plan(ahead: ahead(edge: 0.25f, gap: 1f, next: 1.25f, length: 3f, room: 2.25f)).Way, Is.EqualTo(CrossingJump.None));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The name in germio of each motion (modio TASK-046)

        [Test]
        public void MotionName_GivesTheNameOfEachMotion() {
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Idle, last: "run"), Is.EqualTo("idle"));
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Run, last: "run"), Is.EqualTo("run"));
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Walk, last: "run"), Is.EqualTo("walk"));
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Jump, last: "run"), Is.EqualTo("jump"));
            Assert.That(Crossing.MotionName(motion: CrossingMotion.CutJump, last: "run"), Is.EqualTo("abort_jump"));
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Stop, last: "run"), Is.EqualTo("stop"));
        }

        [Test]
        public void MotionName_Back_GivesBackward() {
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Back, last: "run"), Is.EqualTo("backward"));
        }

        [Test]
        public void Step_AStepToClimb_GoesBackThenRuns() {
            var deed = new CrossingDeed();
            CrossingStep step(float rise, float speed) {
                Ahead step_ahead = ahead(rise: rise, rise_height: 1f);
                return deed.Step(x: 0f, z: 0f, heading: 0f, y: 0f, ahead_speed: speed, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: step_ahead, to_home: step_ahead);
            }
            Assert.That(step(rise: 0.1f, speed: 0f).Motion, Is.EqualTo(CrossingMotion.Back));
            Assert.That(step(rise: 0.6f, speed: 1f).Motion, Is.EqualTo(CrossingMotion.Back));
            Assert.That(step(rise: 1.15f, speed: 1f).Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step(rise: 0.5f, speed: 3f).Motion, Is.EqualTo(CrossingMotion.Run));
        }

        [Test]
        public void MotionName_Keep_GivesTheLastName() {
            Assert.That(Crossing.MotionName(motion: CrossingMotion.Keep, last: "walk"), Is.EqualTo("walk"));
        }

        [Test]
        public void MotionName_MakesNoBytes() {
            Crossing.MotionName(motion: CrossingMotion.Run, last: "run");
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                Crossing.MotionName(motion: (CrossingMotion) (i % 7), last: "run");
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
