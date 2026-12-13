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
    /// A step is done only at its target, else it has failed (TASK-092, §11.2.1).
    /// The body starts at (0.5, 0.055, 0.5): the middle of the cell (0, 0, 0), its feet at 0.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StepArrivalTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A walk begun from the middle of the cell (0, 0, 0), to the cell (0, k, j).
        static CellWalk begin(CellMove move, int k, int j, float stand, int cells) {
            var walk = new CellWalk();
            walk.Begin(step: new CellStep(move: move, i: 0, k: k, j: j, cells: cells), line_x: 0.5f, line_z: 0.5f, target_x: 0.5f, target_z: j + 0.5f, stand: stand, x: 0.5f, y: 0.055f, z: 0.5f, time: 0, go_on: false);
            return walk;
        }

        // A jump of 3 cells that comes down on the ground at the z, and then is at rest.
        static CellWalk jumpEndingAt(float z) {
            CellWalk walk = begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.1);
            walk.Next(x: 0.5f, y: 0.055f, z: z, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.5);
            walk.Next(x: 0.5f, y: 0.055f, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.6);
            return walk;
        }

        // A drop to the floor 1.0 down that ends at rest with the body at the y.
        static CellWalk dropEndingAt(float y) {
            CellWalk walk = begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
            walk.Next(x: 0.5f, y: 0f, z: 1.1f, heading: 0f, speed: 2f, speed_up: -0.5f, grounded: true, time: 0.5);
            walk.Next(x: 0.5f, y: y, z: 1.1f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 1.0);
            return walk;
        }

        // A run of one cell that is let go near the target and ends at rest at the z.
        static CellWalk runEndingAt(float z) {
            CellWalk walk = begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
            walk.Next(x: 0.5f, y: 0.055f, z: 1.4f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3);
            walk.Next(x: 0.5f, y: 0.055f, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.4);
            return walk;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A jump that comes down at the target is done")]
        public void Next_JumpAtRestAtTheTarget_IsDone() {
            CellWalk walk = jumpEndingAt(z: 3.45f);
            Assert.That(walk.Done, Is.True);
            Assert.That(walk.Failed, Is.False);
        }

        [Test, Description("A jump that comes down 1.6 short has failed")]
        public void Next_JumpAtRestShort_HasFailed() {
            CellWalk walk = jumpEndingAt(z: 1.9f);
            Assert.That(walk.Failed, Is.True);
            Assert.That(walk.Done, Is.False);
        }

        [Test, Description("A drop that ends at the height of the floor is done")]
        public void Next_DropAtTheFloor_IsDone() {
            CellWalk walk = dropEndingAt(y: -0.945f);
            Assert.That(walk.Done, Is.True);
            Assert.That(walk.Failed, Is.False);
        }

        [Test, Description("A drop that ends with the feet 0.5 over the floor has failed")]
        public void Next_DropHalfWayDown_HasFailed() {
            CellWalk walk = dropEndingAt(y: -0.445f);
            Assert.That(walk.Failed, Is.True);
            Assert.That(walk.Done, Is.False);
        }

        [Test, Description("A run that ends at rest at the target is done")]
        public void Next_RunAtRestAtTheTarget_IsDone() {
            CellWalk walk = runEndingAt(z: 1.45f);
            Assert.That(walk.Done, Is.True);
            Assert.That(walk.Failed, Is.False);
        }

        [Test, Description("A run that slides 0.8 past the target and ends at rest has failed")]
        public void Next_RunAtRestFarPast_HasFailed() {
            CellWalk walk = runEndingAt(z: 2.3f);
            Assert.That(walk.Failed, Is.True);
            Assert.That(walk.Done, Is.False);
        }

        [Test, Description("The check at rest makes no garbage")]
        public void Next_AtRest_MakesNoGarbage() {
            CellWalk walk = jumpEndingAt(z: 3.45f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                walk.Begin(step: new CellStep(move: CellMove.Jump, i: 0, k: 0, j: 3, cells: 3), line_x: 0.5f, line_z: 0.5f, target_x: 0.5f, target_z: 3.5f, stand: 0f, x: 0.5f, y: 0.055f, z: 0.5f, time: 0, go_on: false);
                walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
                walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.1);
                walk.Next(x: 0.5f, y: 0.055f, z: 1.9f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.5);
                walk.Next(x: 0.5f, y: 0.055f, z: 1.9f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.6);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
