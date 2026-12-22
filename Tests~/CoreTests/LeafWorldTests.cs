// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The class that Runtime uses over the leaves (docs/modio_spec.md 13.12; TASK-113a).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafWorldTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A floor, 6 m across, 1 m high and 40 m ahead.</summary>
        static readonly float[,] FLOOR = { { 0f, 0f, 20f, 6f, 1f, 40f } };

        /// <summary>A short floor, 6 m across, 1 m high and 10 m ahead, for the test that makes many calls.</summary>
        static readonly float[,] SHORT = { { 0f, 0f, 5f, 6f, 1f, 10f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The making

        [Test]
        public void New_MakesTheThreePartsAndKnowsNothing() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.Know.Seen.Count, Is.EqualTo(0));
            Assert.That(world.Panels.Count, Is.EqualTo(0));
            Assert.That(world.Guide.HomeKnown, Is.False);
            Assert.That(world.Guide.Ended, Is.False);
        }

        [Test]
        public void New_MakesTheRangeFromTheBoxes() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.Know.Truth.Solid(leaf: world.Know.Truth.Find(x: 0.5f, y: 0.5f, z: 39.5f)), Is.True);
            Assert.That(world.Know.Truth.Find(x: 0.5f, y: 3.5f, z: 5.5f), Is.Not.EqualTo(Tree.NO_LEAF));
            Assert.That(world.Know.Truth.Find(x: 0.5f, y: 0.5f, z: 41.5f), Is.Not.EqualTo(Tree.NO_LEAF));
            Assert.That(world.Know.Truth.Find(x: 20f, y: 0.5f, z: 5.5f), Is.EqualTo(Tree.NO_LEAF));
            Assert.That(world.Know.Truth.Find(x: 0.5f, y: 9.5f, z: 5.5f), Is.EqualTo(Tree.NO_LEAF));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The feet

        [Test]
        public void FeetNeeded_OnAFloorWhereNothingIsSeen_IsTrue() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.FeetNeeded(x: 0.5f, feet: 1f, z: 5.5f, grounded: true), Is.True);
        }

        [Test]
        public void FeetNeeded_InTheAir_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.FeetNeeded(x: 0.5f, feet: 1f, z: 5.5f, grounded: false), Is.False);
        }

        [Test]
        public void FeetNeeded_AfterTheFloorUnderTheFeetWasLookedAt_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.FeetNeeded(x: 0.5f, feet: 1f, z: 5.5f, grounded: true), Is.False);
        }

        [Test]
        public void FeetNeeded_InTheSameRootCell_IsTrueOnlyOneTime() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.FeetNeeded(x: 0.5f, feet: 1f, z: 5.5f, grounded: true), Is.True);
            Assert.That(world.FeetNeeded(x: 0.6f, feet: 1f, z: 5.6f, grounded: true), Is.False);
            Assert.That(world.FeetNeeded(x: 0.5f, feet: 1f, z: 9.5f, grounded: true), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The view, and the note

        [Test]
        public void View_MakesTheSquaresOfWhatIsSeen() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            world.View(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.Panels.Count, Is.GreaterThan(0));
            Assert.That(world.Panels.Full, Is.False);
        }

        [Test]
        public void FullToTell_WhenTheRoomIsUsed_IsTrueOnlyOneTime() {
            var world = new LeafWorld(boxes: FLOOR, panel_room: 1);
            Assert.That(world.FullToTell(), Is.False);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            world.View(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.Panels.Full, Is.True);
            Assert.That(world.FullToTell(), Is.True);
            Assert.That(world.FullToTell(), Is.False);
        }

        [Test]
        public void FullToTell_WhenTheRoomIsNotUsed_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            world.View(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.FullToTell(), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What is seen in a box

        [Test]
        public void SeesBounds_BeforeAnyLook_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            Assert.That(world.SeesBounds(min_x: -3f, min_y: 0f, min_z: 0f, max_x: 3f, max_y: 1f, max_z: 40f), Is.False);
        }

        [Test]
        public void SeesBounds_OfTheFloorThatWasLookedAt_IsTrue() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.SeesBounds(min_x: -3f, min_y: 0f, min_z: 0f, max_x: 3f, max_y: 1f, max_z: 40f), Is.True);
        }

        [Test]
        public void SeesBounds_OfAPlaceFarFromWhatWasSeen_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.SeesBounds(min_x: -3f, min_y: 0f, min_z: 30f, max_x: 3f, max_y: 1f, max_z: 31f), Is.False);
        }

        [Test]
        public void SeesBounds_OutsideTheRange_IsFalse() {
            var world = new LeafWorld(boxes: FLOOR);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(world.SeesBounds(min_x: 30f, min_y: 0f, min_z: 0f, max_x: 31f, max_y: 1f, max_z: 5f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void FeetNeededAndViewAndFullToTell_ManyCalls_MakeNoGarbage() {
            var world = new LeafWorld(boxes: SHORT);
            world.Know.Look(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            for (int warm = 0; warm < 3; warm++) {
                call(world: world, at: warm);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int at = 0; at < 10; at++) {
                call(world: world, at: at);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static void call(LeafWorld world, int at) {
            world.FeetNeeded(x: 0.5f + (at % 3), feet: 1f, z: 5.5f, grounded: true);
            world.View(eye_x: 0.5f, eye_y: 2.6f, eye_z: 5.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            world.FullToTell();
            world.SeesBounds(min_x: -3f, min_y: 0f, min_z: 0f, max_x: 3f, max_y: 1f, max_z: 10f);
        }
    }
}
