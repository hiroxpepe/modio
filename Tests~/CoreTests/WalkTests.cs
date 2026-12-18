// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The buttons for one step over the cells, by the real moves of the body (TASK-064, §11.6).
    /// The body starts at (0.5, 0.055, 0.5): the middle of the cell (0, 0, 0), its feet at 0.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WalkTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const WalkButtons RUN = WalkButtons.Run | WalkButtons.Up;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Run

        [Test, Description("After a call, the walk tells how far the target is and how many degrees to turn to face it")]
        public void Next_Run_GivesFarAndOff() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 90f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
            Assert.That(walk.Far, Is.EqualTo(1f).Within(0.001f));
            Assert.That(walk.Off, Is.EqualTo(-90f).Within(0.001f));
            Assert.That(walk.TargetX, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(walk.TargetZ, Is.EqualTo(1.5f).Within(0.001f));
        }

        [Test, Description("Not facing the target, a run first comes to rest, then turns")]
        public void Next_RunNotFacing_StopsThenTurns() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 90f, speed: 2f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(WalkButtons.None));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 90f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1), Is.EqualTo(WalkButtons.Left));
        }

        [Test, Description("Facing the target, a run goes, lets go near the target, and is done at rest")]
        public void Next_RunFacing_RunsAndStopsAtTheTarget() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.4f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(WalkButtons.None));
            Assert.That(walk.Done, Is.False);
            walk.Next(x: 0.5f, y: 0.055f, z: 1.45f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.4);
            Assert.That(walk.Done, Is.True);
        }

        [Test, Description("With a run after it, a run is done near the target with the buttons still held")]
        public void Next_RunGoingOn_IsDoneWithNoStop() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: true);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.25f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(RUN));
            Assert.That(walk.Done, Is.False);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.47f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.35), Is.EqualTo(RUN));
            Assert.That(walk.Done, Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Drop, jump and climb

        [Test, Description("A drop walks off the edge, lets go when the body starts down, and is done on the ground under")]
        public void Next_Drop_WalksOffThenLetsGo() {
            Walk walk = begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(WalkButtons.Up));
            Assert.That(walk.Next(x: 0.5f, y: 0f, z: 1.1f, heading: 0f, speed: 2f, speed_up: -0.5f, grounded: true, time: 0.5), Is.EqualTo(WalkButtons.None));
            Assert.That(walk.Done, Is.False);
            walk.Next(x: 0.5f, y: -0.945f, z: 1.1f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 1.0);
            Assert.That(walk.Done, Is.True);
        }

        [Test, Description("A jump holds b till the body would come down at the target, then lets b go")]
        public void Next_Jump_LetsGoWhenItWouldComeDownAtTheTarget() {
            Walk walk = begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.1), Is.EqualTo(RUN | WalkButtons.Jump));
            Assert.That(walk.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 4f, speed_up: 4f, grounded: false, time: 0.2), Is.EqualTo(RUN | WalkButtons.Jump));
            // By the flight alone it would come down at 3.29, short of 3.5; with 0.1 seconds more, at 3.69: b is let go.
            Assert.That(walk.Next(x: 0.5f, y: 0.9f, z: 1.3f, heading: 0f, speed: 4f, speed_up: 3f, grounded: false, time: 0.3), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 1.2f, z: 1.6f, heading: 0f, speed: 4f, speed_up: 2f, grounded: false, time: 0.35), Is.EqualTo(RUN));
        }

        [Test, Description("A climb that does not go up goes back, then comes to the face again")]
        public void Next_ClimbStopped_GoesBackThenOnAgain() {
            Walk walk = begin(move: CellMove.Climb, k: 1, j: 1, stand: 1f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.65), Is.EqualTo(WalkButtons.Down));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.4f, heading: 0f, speed: 1f, speed_up: 0f, grounded: true, time: 0.9), Is.EqualTo(WalkButtons.Down));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.2f, heading: 0f, speed: 1f, speed_up: 0f, grounded: true, time: 1.15), Is.EqualTo(RUN));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Turn only at rest (13.19)

        [Test, Description("A run that is 20 degrees off, at speed, lets go: it is not turned while it moves")]
        public void Next_RunMovingOff_LetsGo() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 20f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(WalkButtons.None));
        }

        [Test, Description("The turn is then made at rest, with no up or run button")]
        public void Next_RunOffAtRest_TurnsAlone() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: false);
            walk.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 20f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 20f, speed: 0f, speed_up: 0f, grounded: true, time: 0.6), Is.EqualTo(WalkButtons.Left));
        }

        [Test, Description("A run that is 5 degrees off, at speed, goes on straight, with no turn")]
        public void Next_RunMovingSmallDrift_GoesOnStraight() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: false);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(RUN));
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 5f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(RUN));
        }

        [Test, Description("A step that goes on is not turned while it moves: it lets go when it is off the line")]
        public void Next_RunGoingOnOff_LetsGo() {
            Walk walk = begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: true);
            Assert.That(walk.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 20f, speed: 4f, speed_up: 0f, grounded: true, time: 0.3), Is.EqualTo(WalkButtons.None));
        }

        [Test, Description("For every heading, speed and kind of move, the left or the right button is never held with up, run or jump")]
        public void Next_EveryHeadingAndSpeed_NeverTurnsWithAMove() {
            CellMove[] moves = { CellMove.Run, CellMove.Jump, CellMove.Climb, CellMove.Drop };
            WalkButtons turns = WalkButtons.Left | WalkButtons.Right;
            WalkButtons goes = WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump;
            foreach (CellMove move in moves) {
                foreach (bool go_on in new[] { false, true }) {
                    for (float heading = -180f; heading <= 180f; heading += 15f) {
                        foreach (float speed in new[] { 0f, 4f }) {
                            Walk walk = begin(move: move, k: 0, j: 3, stand: 0f, cells: 0, go_on: go_on);
                            for (int i = 0; i < 4; i++) {
                                WalkButtons held = walk.Next(x: 0.5f, y: 0.055f, z: 0.5f + (i * 0.3f), heading: heading, speed: speed, speed_up: 0f, grounded: true, time: i * 0.1);
                                bool both = (held & turns) != WalkButtons.None && (held & goes) != WalkButtons.None;
                                Assert.That(both, Is.False, $"{move} go_on {go_on} heading {heading} speed {speed} call {i}: {held}");
                            }
                        }
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A walk begun from the middle of the cell (0, 0, 0), to the cell (0, k, j).
        internal static Walk begin(CellMove move, int k, int j, float stand, int cells, bool go_on) {
            var walk = new Walk();
            walk.Begin(step: new CellStep(move: move, i: 0, k: k, j: j, cells: cells), line_x: 0.5f, line_z: 0.5f, target_x: 0.5f, target_z: j + 0.5f, stand: stand, x: 0.5f, y: 0.055f, z: 0.5f, time: 0, go_on: go_on);
            return walk;
        }
    }
}
