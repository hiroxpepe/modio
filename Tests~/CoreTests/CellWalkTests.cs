// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The buttons for one step over the cells (TASK-058, §11.4). The body is at (0.5, 0, 0.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellWalkTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Turn and walk

        [Test, Description("Not facing the target, the body turns to it")]
        public void Next_NotFacing_Turns() {
            var walk = walkTo(move: CellMove.Walk, j: 1);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 30f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Left));
            walk = walkTo(move: CellMove.Walk, j: 1);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 330f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Right));
        }

        [Test, Description("Facing the target, a walk goes up")]
        public void Next_Facing_Walks() {
            var walk = walkTo(move: CellMove.Walk, j: 1);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 0f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Up));
            Assert.That(walk.Done, Is.False);
        }

        [Test, Description("Past the middle of the target, the walk rests, then is done when still")]
        public void Next_PastTheMiddle_RestsAndIsDone() {
            var walk = walkTo(move: CellMove.Walk, j: 1);
            walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 0f, grounded: true, still: true, time: 0);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 1.6f, heading: 0f, grounded: true, still: false, time: 0.5), Is.EqualTo(WalkButtons.None));
            walk.Next(x: 0.5f, y: 0f, z: 1.6f, heading: 0f, grounded: true, still: true, time: 0.6);
            Assert.That(walk.Done, Is.True);
        }

        [Test, Description("A walk to a place turns to that place, not to the middle of a cell, and rests past it")]
        public void Next_WalkToAPlace_TurnsToThePlaceAndRests() {
            var walk = new CellWalk();
            walk.BeginTo(target_x: 0f, target_z: 28.75f, x: 0.5f, y: 0f, z: 28.5f, time: 0);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 28.5f, heading: 0f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Left));
            walk = new CellWalk();
            walk.BeginTo(target_x: 0f, target_z: 28.75f, x: 0.5f, y: 0f, z: 28.5f, time: 0);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 28.5f, heading: -63.4f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Up));
            Assert.That(walk.Next(x: -0.05f, y: 0f, z: 28.78f, heading: -63.4f, grounded: true, still: false, time: 0.5), Is.EqualTo(WalkButtons.None));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Climb and jump

        [Test, Description("A climb runs up into the face, and rests when it is up and past the middle")]
        public void Next_Climb_RunsUpThenRests() {
            var walk = walkTo(move: CellMove.Climb, j: 1);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 0f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(walk.Next(x: 0.5f, y: 0.9f, z: 1.6f, heading: 0f, grounded: true, still: false, time: 1), Is.EqualTo(WalkButtons.None));
        }

        [Test, Description("A jump runs, presses b for 0.35 seconds, runs on, and lets go near the target")]
        public void Next_Jump_RunsPressesAndLetsGo() {
            var walk = walkTo(move: CellMove.Jump, j: 3);
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 0.5f, heading: 0f, grounded: true, still: true, time: 0), Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 1.0f, heading: 0f, grounded: true, still: false, time: 1), Is.EqualTo(WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump));
            Assert.That(walk.Next(x: 0.5f, y: 1f, z: 2.0f, heading: 0f, grounded: false, still: false, time: 1.4), Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(walk.Next(x: 0.5f, y: 0.5f, z: 3.4f, heading: 0f, grounded: false, still: false, time: 1.5), Is.EqualTo(WalkButtons.None));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static CellWalk walkTo(CellMove move, int j) {
            var walk = new CellWalk();
            walk.Begin(step: new CellStep(move: move, i: 0, k: 0, j: j, cells: move == CellMove.Jump ? j : 0), x: 0.5f, y: 0f, z: 0.5f, time: 0);
            return walk;
        }
    }
}
