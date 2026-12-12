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
        static Ahead ahead(float edge = -1f, float gap = -1f, float next = 0f, float rise = -1f, float rise_height = 0f, float drop = -1f) {
            return new Ahead(edge_distance: edge, gap_length: gap, next_height: next, rise_distance: rise, rise_height: rise_height, drop_height: drop);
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
            row(9, true, ahead(edge: 0.2f, drop: 2.25f), CrossingMotion.Run, -1f);
            row(10, true, shut(), CrossingMotion.Stop, 0.2f);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // CrossingDeed

        [Test]
        public void Step_FacingHomeOnOpenGround_Runs() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step.Turn, Is.EqualTo(0f).Within(0.001f));
            Assert.That(step.Done, Is.False);
        }

        [Test]
        public void Step_FacingAway_TurnsFirst() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 0f, heading: 90f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(step.Turn, Is.EqualTo(-90f).Within(0.001f));
        }

        [Test]
        public void Step_AShutWay_StopsAndTriesTheNextWay() {
            var deed = new CrossingDeed();
            CrossingStep first = deed.Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: shut(), to_home: shut());
            Assert.That(first.Motion, Is.EqualTo(CrossingMotion.Stop));
            CrossingStep next = deed.Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: shut());
            Assert.That(next.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(next.Turn, Is.EqualTo(30f).Within(0.001f));
        }

        [Test]
        public void Step_TheLineToHomeOpenAgain_GoesBackToHome() {
            var deed = new CrossingDeed();
            deed.Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: shut(), to_home: shut());
            CrossingStep step = deed.Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Run));
            Assert.That(step.Turn, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Step_HomeMet_IsDone() {
            CrossingStep step = new CrossingDeed().Step(x: 0f, z: 9.9f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: true, facing: ahead(), to_home: ahead());
            Assert.That(step.Done, Is.True);
            Assert.That(step.Motion, Is.EqualTo(CrossingMotion.Idle));
        }

        [Test]
        public void Step_MakesNoBytes() {
            var deed = new CrossingDeed();
            deed.Step(x: 0f, z: 0f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                deed.Step(x: 0f, z: i * 0.01f, heading: 0f, home_x: 0f, home_z: 10f, on_ground: true, home_met: false, facing: ahead(), to_home: ahead());
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
