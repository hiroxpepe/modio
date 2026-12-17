// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The log of the moves of the body: a line for every fifth frame, and the frames around a turn of 20 degrees or more
    /// (docs/modio_spec.md 13.17; TASK-118).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MoveLogTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tick

        [Test, Description("The first four frames make no line, and the fifth makes a tick line")]
        public void Next_FiveFrames_TickOnTheFifth() {
            var log = new MoveLog();
            for (int n = 1; n <= 4; n++) {
                frame(log: log, n: n, heading: 90f);
                Assert.That(log.Length, Is.EqualTo(0));
            }
            frame(log: log, n: 5, heading: 90f);
            Assert.That(tags(log: log), Is.EqualTo(new[] { "tick" }));
        }

        [Test, Description("A tick line holds the time, place, heading, change, speed, ground, buttons and goal")]
        public void Next_Tick_HoldsAllTheNumbers() {
            var log = new MoveLog();
            for (int n = 1; n <= 4; n++) {
                frame(log: log, n: n, heading: 90f);
            }
            log.Next(time: 1.5, x: 1f, y: 2f, z: 3f, heading: 90f, speed: 2.5f, grounded: true, buttons: WalkButtons.Up | WalkButtons.Run, goal_x: 4f, goal_z: 5f, far: 6.5f, off: -7.5f);
            Assert.That(log.ToString(), Is.EqualTo("[Modio Move] tick t=1.50 p=(1.00,2.00,3.00) h=90.00 dh=0.00 v=2.50 g=1 b=up+run goal=(4.00,5.00) far=6.50 off=-7.50"));
        }

        [Test, Description("A frame in the air with no buttons says g=0 and none")]
        public void Next_InTheAirWithNoButtons_SaysGroundNoAndNone() {
            var log = new MoveLog();
            for (int n = 1; n <= 4; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            log.Next(time: 0.0, x: -1.234f, y: 0f, z: 0f, heading: 0f, speed: 0f, grounded: false, buttons: WalkButtons.None, goal_x: 0f, goal_z: 0f, far: 0f, off: 0f);
            string text = log.ToString();
            Assert.That(text, Does.Contain("p=(-1.23,0.00,0.00)"));
            Assert.That(text, Does.Contain("g=0 b=none"));
        }

        [Test, Description("Every button is named in the order up, down, left, right, run, jump")]
        public void Next_AllButtons_AreNamedInOrder() {
            var log = new MoveLog();
            for (int n = 1; n <= 4; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            WalkButtons all = WalkButtons.Up | WalkButtons.Down | WalkButtons.Left | WalkButtons.Right | WalkButtons.Run | WalkButtons.Jump;
            log.Next(time: 0.0, x: 0f, y: 0f, z: 0f, heading: 0f, speed: 0f, grounded: true, buttons: all, goal_x: 0f, goal_z: 0f, far: 0f, off: 0f);
            Assert.That(log.ToString(), Does.Contain("b=up+down+left+right+run+jump"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Turn

        [Test, Description("A turn of 30 degrees in one frame makes the three frames before it, then the turn")]
        public void Next_Turn_MakesTheFramesBeforeIt() {
            var log = new MoveLog();
            for (int n = 1; n <= 3; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            frame(log: log, n: 4, heading: 30f);
            Assert.That(tags(log: log), Is.EqualTo(new[] { "before", "before", "before", "turn" }));
            Assert.That(log.ToString(), Does.Contain("dh=30.00"));
        }

        [Test, Description("The three frames after a turn make lines, and then the lines stop")]
        public void Next_AfterATurn_ThreeFramesMakeLines() {
            var log = new MoveLog();
            for (int n = 1; n <= 3; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            frame(log: log, n: 4, heading: 30f);
            for (int n = 5; n <= 7; n++) {
                frame(log: log, n: n, heading: 30f);
                Assert.That(tags(log: log), Is.EqualTo(new[] { "after" }), "frame " + n);
            }
            frame(log: log, n: 8, heading: 30f);
            Assert.That(log.Length, Is.EqualTo(0));
        }

        [Test, Description("A change of 19.9 degrees is not a turn")]
        public void Next_SmallChange_IsNotATurn() {
            var log = new MoveLog();
            frame(log: log, n: 1, heading: 0f);
            frame(log: log, n: 2, heading: 19.9f);
            Assert.That(log.Length, Is.EqualTo(0));
        }

        [Test, Description("A change of 20 degrees is a turn")]
        public void Next_TwentyDegrees_IsATurn() {
            var log = new MoveLog();
            frame(log: log, n: 1, heading: 0f);
            frame(log: log, n: 2, heading: 20f);
            Assert.That(tags(log: log), Is.EqualTo(new[] { "before", "turn" }));
        }

        [Test, Description("From 350 to 20 degrees is a change of 30 and is a turn; from 350 to 5 is 15 and is not")]
        public void Next_AroundZero_TheChangeIsTheShortWay() {
            var turn = new MoveLog();
            frame(log: turn, n: 1, heading: 350f);
            frame(log: turn, n: 2, heading: 20f);
            Assert.That(turn.ToString(), Does.Contain("dh=30.00"));
            var small = new MoveLog();
            frame(log: small, n: 1, heading: 350f);
            frame(log: small, n: 2, heading: 5f);
            Assert.That(small.Length, Is.EqualTo(0));
        }

        [Test, Description("A frame already made as a tick is not made again as a frame before a turn")]
        public void Next_TurnAfterATick_DoesNotMakeTheTickAgain() {
            var log = new MoveLog();
            for (int n = 1; n <= 5; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            frame(log: log, n: 6, heading: 30f);
            Assert.That(tags(log: log), Is.EqualTo(new[] { "before", "before", "turn" }));
        }

        [Test, Description("A second turn in the three frames after a turn makes a turn line and the window starts again")]
        public void Next_SecondTurnInTheWindow_StartsTheWindowAgain() {
            var log = new MoveLog();
            for (int n = 1; n <= 3; n++) {
                frame(log: log, n: n, heading: 0f);
            }
            frame(log: log, n: 4, heading: 30f);
            frame(log: log, n: 5, heading: 60f);
            Assert.That(tags(log: log), Is.EqualTo(new[] { "turn" }));
            for (int n = 6; n <= 8; n++) {
                frame(log: log, n: n, heading: 60f);
                Assert.That(tags(log: log), Is.EqualTo(new[] { "after" }), "frame " + n);
            }
            frame(log: log, n: 9, heading: 60f);
            Assert.That(log.Length, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Garbage

        [Test, Description("Many frames, with turns, make no garbage")]
        public void Next_ManyFrames_MakeNoGarbage() {
            var log = new MoveLog();
            for (int n = 1; n <= 200; n++) {
                frame(log: log, n: n, heading: n % 7 == 0 ? 40f : 0f);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 1; n <= 2000; n++) {
                log.Next(time: n * 0.02, x: n * 0.1f, y: 0.055f, z: 2f, heading: (n % 7 == 0 ? 40f : 0f) + (n % 3), speed: 2f, grounded: n % 2 == 0, buttons: WalkButtons.Up | WalkButtons.Run, goal_x: 4f, goal_z: 5f, far: 1.5f, off: -3f);
                int length = log.Length;
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // One frame with the same numbers every time, but the heading.
        static void frame(MoveLog log, int n, float heading) {
            log.Next(time: n * 0.02, x: 0f, y: 0.055f, z: 0f, heading: heading, speed: 1f, grounded: true, buttons: WalkButtons.Up, goal_x: 1f, goal_z: 1f, far: 1f, off: 0f);
        }

        // The tags of the lines of the last frame, in order: the word after "[Modio Move] ".
        static string[] tags(MoveLog log) {
            string[] lines = log.ToString().Split('\n');
            var tags = new string[lines.Length];
            for (int at = 0; at < lines.Length; at++) {
                string rest = lines[at].Substring("[Modio Move] ".Length);
                tags[at] = rest.Substring(0, rest.IndexOf(' '));
            }
            return tags;
        }
    }
}
