// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cap of the speed in the air of a jump (docs/modio_spec.md 13.24).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WalkCapTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const WalkButtons RUN = WalkButtons.Run | WalkButtons.Up;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("In the air, a speed under the cap keeps run and up and b held")]
        public void Next_JumpUnderTheCap_HoldsRunUpAndJump() {
            Walk walk = jumpWithCap(cap: 3.3f);
            Assert.That(walk.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 3.0f, speed_up: 4f, grounded: false, time: 0.2), Is.EqualTo(RUN | WalkButtons.Jump));
            Assert.That(walk.Why, Is.EqualTo(23));
        }

        [Test, Description("In the air, a speed at the cap lets go of run and holds up and b: code 26")]
        public void Next_JumpAtTheCap_LetsGoOfRun() {
            Walk walk = jumpWithCap(cap: 3.3f);
            Assert.That(walk.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 3.4f, speed_up: 4f, grounded: false, time: 0.2), Is.EqualTo(WalkButtons.Up | WalkButtons.Jump));
            Assert.That(walk.Why, Is.EqualTo(26));
            Assert.That(walk.WhyValue, Is.EqualTo(3.4f).Within(0.001f));
            Assert.That(walk.WhyLimit, Is.EqualTo(3.3f).Within(0.001f));
        }

        [Test, Description("In the first 0.05 seconds of the air run is held, so that the jump keeps the power of a run: the cap waits")]
        public void Next_JumpAtTheCapJustAfterTheButton_KeepsRunForThePowerOfTheJump() {
            Walk walk = jumpWithCap(cap: 3.3f);
            Assert.That(walk.Next(x: 0.5f, y: 0.056f, z: 0.72f, heading: 0f, speed: 3.4f, speed_up: 0f, grounded: true, time: 0.12), Is.EqualTo(RUN | WalkButtons.Jump));
            Assert.That(walk.Why, Is.EqualTo(23));
            Assert.That(walk.Next(x: 0.5f, y: 0.2f, z: 0.8f, heading: 0f, speed: 3.4f, speed_up: 5.8f, grounded: false, time: 0.14), Is.EqualTo(RUN | WalkButtons.Jump));
            Assert.That(walk.Next(x: 0.5f, y: 0.3f, z: 0.9f, heading: 0f, speed: 3.4f, speed_up: 5.5f, grounded: false, time: 0.16), Is.EqualTo(WalkButtons.Up | WalkButtons.Jump));
            Assert.That(walk.Why, Is.EqualTo(26));
        }

        [Test, Description("With a cap of the high speed or over, or with none, the buttons are as they were")]
        public void Next_JumpWithNoCapOrTheHighSpeed_KeepsRun() {
            Walk none = jumpWithCap(cap: float.PositiveInfinity);
            Assert.That(none.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 5.05f, speed_up: 4f, grounded: false, time: 0.2), Is.EqualTo(RUN | WalkButtons.Jump));
            Walk high = jumpWithCap(cap: Ways.HIGH_SPEED);
            Assert.That(high.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 5.05f, speed_up: 4f, grounded: false, time: 0.2), Is.EqualTo(RUN | WalkButtons.Jump));
            Assert.That(high.Why, Is.EqualTo(23));
        }

        [Test, Description("The cap is kept for the log, and a step begun with no cap has none")]
        public void Cap_OfAStep_IsTheCapOfItsBegin() {
            Walk walk = jumpWithCap(cap: 3.3f);
            Assert.That(walk.Cap, Is.EqualTo(3.3f));
            walk.Begin(move: CellMove.Jump, line_x: 0.5f, line_z: 0.5f, target_x: 0.5f, target_z: 6.5f, stand: 0f, x: 0.5f, y: 0.055f, z: 0.5f, time: 0, go_on: false);
            Assert.That(float.IsPositiveInfinity(walk.Cap), Is.True);
        }

        [Test, Description("The cap makes no garbage")]
        public void Next_JumpAtTheCap_MakesNoGarbage() {
            Walk walk = jumpWithCap(cap: 3.3f);
            walk.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 3.4f, speed_up: 4f, grounded: false, time: 0.2);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                walk.Next(x: 0.5f, y: 0.6f, z: 1.0f, heading: 0f, speed: 3.4f, speed_up: 4f, grounded: false, time: 0.2);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A jump of 6 cells begun from the middle of the cell (0, 0, 0) with a cap, and in the air at the first call that follows.
        static Walk jumpWithCap(float cap) {
            var walk = new Walk();
            walk.Begin(move: CellMove.Jump, line_x: 0.5f, line_z: 0.5f, target_x: 0.5f, target_z: 6.5f, stand: 0f, x: 0.5f, y: 0.055f, z: 0.5f, time: 0, go_on: false, cap: cap);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 4f, speed_up: 0f, grounded: true, time: 0.1);
            return walk;
        }
    }
}
