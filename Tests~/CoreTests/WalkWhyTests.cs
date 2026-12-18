// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The reason of the buttons of the walk: for each of the 25 codes of docs/npc_log_spec.md 5, one body and one target that give it,
    /// and the code and the two numbers are read (TASK-124). The body starts at (0.5, 0.055, 0.5); the target is ahead.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WalkWhyTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const WalkButtons RUN = WalkButtons.Run | WalkButtons.Up;

        const WalkButtons NONE = WalkButtons.None;

        /// <summary>The same limits as the walk has (they are private there).</summary>
        const float TURN_ROOM = 2f, RUN_OFF = 10f, STOP_NEAR = 0.12f, TURN_NEAR = 0.4f, REST_SPEED = 0.05f, AIR_MORE = 0.1f, PAST_ROOM = 0.1f;

        const double STOPPED_TIME = 0.6, BACK_TIME = 0.45, STEP_TIME = 6, JUMP_LAND = 0.2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Code

        [Test, Description("Each code is given by its place, with the buttons and the two numbers of the table")]
        public void Why_EachCode_IsGivenByItsPlace([ValueSource(nameof(CODES))] int code) {
            (Walk walk, WalkButtons given, WalkButtons want, float a, float b) = reach(code: code);
            Assert.That(walk.Why, Is.EqualTo(code), "code");
            Assert.That(given, Is.EqualTo(want), "buttons");
            Assert.That(walk.WhyValue, Is.EqualTo(a).Within(0.01f), "value");
            Assert.That(walk.WhyLimit, Is.EqualTo(b).Within(0.01f), "limit");
        }

        [Test, Description("The codes are 1 to 25 with none missing")]
        public void Why_TheCodes_AreTwentyFive() {
            Assert.That(CODES.Count, Is.EqualTo(25));
            Assert.That(CODES.Distinct().Count(), Is.EqualTo(25));
        }

        [Test, Description("The kind of the step, the state of the walk, the seconds stopped and the way gone are told after a call")]
        public void Next_AfterACall_TellsKindStateStoppedAndGone() {
            Walk walk = WalkTests.begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1);
            walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.2);
            Assert.That(walk.Kind, Is.EqualTo(2));
            Assert.That(walk.Gone, Is.EqualTo(0.2f).Within(0.001f));
            Assert.That(walk.Stopped, Is.EqualTo(0f).Within(0.001f));
            walk.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.5);
            Assert.That(walk.Stopped, Is.EqualTo(0.3f).Within(0.001f));
        }

        [Test, Description("The kinds are 1 run, 2 jump, 3 climb and 4 drop")]
        public void Kind_OfEachMove_IsItsNumber() {
            Assert.That(WalkTests.begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false).Kind, Is.EqualTo(1));
            Assert.That(WalkTests.begin(move: CellMove.Jump, k: 0, j: 1, stand: 0f, cells: 1, go_on: false).Kind, Is.EqualTo(2));
            Assert.That(WalkTests.begin(move: CellMove.Climb, k: 1, j: 1, stand: 1f, cells: 0, go_on: false).Kind, Is.EqualTo(3));
            Assert.That(WalkTests.begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0, go_on: false).Kind, Is.EqualTo(4));
        }

        [Test, Description("Two thousand calls of every kind of step take no memory")]
        public void Next_ManyCalls_MakeNoGarbage() {
            CellMove[] moves = { CellMove.Run, CellMove.Jump, CellMove.Climb, CellMove.Drop };
            foreach (CellMove move in moves) {
                Walk walk = WalkTests.begin(move: move, k: move == CellMove.Climb ? 1 : 0, j: 3, stand: 0f, cells: 3, go_on: move == CellMove.Run);
                walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.01);
                long before = GC.GetAllocatedBytesForCurrentThread();
                for (int n = 0; n < 2000; n++) {
                    walk.Next(x: 0.5f + (n % 5 * 0.01f), y: 0.055f + (n % 3 * 0.1f), z: 0.5f + (n * 0.001f), heading: n % 360, speed: n % 4, speed_up: (n % 7) - 3, grounded: n % 2 == 0, time: 0.02 + (n * 0.002));
                }
                Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L), move.ToString());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Properties [noun, adjective]

        static List<int> CODES => Enumerable.Range(1, 25).ToList();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The walk after the calls that give one code: the walk, the buttons of the last call, the buttons wanted, and the two numbers.
        static (Walk walk, WalkButtons given, WalkButtons want, float a, float b) reach(int code) {
            Walk run = WalkTests.begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: false);
            switch (code) {
                case 1: {
                    run.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 7);
                    return (run, step(walk: run, time: 7.1), NONE, 0f, 0f);
                }
                case 2: {
                    return (run, step(walk: run, time: 6.5), NONE, 6.5f, (float)STEP_TIME);
                }
                case 3: {
                    Walk near = WalkTests.begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false);
                    near.Next(x: 0.5f, y: 0.055f, z: 1.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1);
                    return (near, near.Next(x: 0.5f, y: 0.055f, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.2), NONE, 0f, REST_SPEED);
                }
                case 4: {
                    step(walk: run, time: 0.1);
                    step(walk: run, time: 0.8);
                    return (run, step(walk: run, time: 1.0), WalkButtons.Down, 0.2f, (float)BACK_TIME);
                }
                case 5: {
                    return (run, run.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 30f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1), NONE, 3f, REST_SPEED);
                }
                case 6: {
                    return (run, run.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 30f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1), WalkButtons.Left, -30f, TURN_ROOM);
                }
                case 7: {
                    Walk none = WalkTests.begin(move: CellMove.Run, k: 0, j: 0, stand: 0f, cells: 0, go_on: true);
                    return (none, step(walk: none, time: 0.1), RUN, 0f, 0.01f);
                }
                case 8: {
                    Walk go_on = WalkTests.begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: true);
                    step(walk: go_on, time: 0.1);
                    return (go_on, go_on.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 30f, speed: 3f, speed_up: 0f, grounded: true, time: 0.2), NONE, -30f, RUN_OFF);
                }
                case 9: {
                    Walk go_on = WalkTests.begin(move: CellMove.Run, k: 0, j: 3, stand: 0f, cells: 0, go_on: true);
                    return (go_on, step(walk: go_on, time: 0.1), RUN, 0f, RUN_OFF);
                }
                case 10: {
                    Walk near = WalkTests.begin(move: CellMove.Run, k: 0, j: 1, stand: 0f, cells: 0, go_on: false);
                    return (near, near.Next(x: 0.5f, y: 0.055f, z: 1.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1), NONE, 0f, STOP_NEAR);
                }
                case 11: {
                    step(walk: run, time: 0.1);
                    return (run, run.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 30f, speed: 3f, speed_up: 0f, grounded: true, time: 0.2), NONE, -30f, RUN_OFF);
                }
                case 12: {
                    step(walk: run, time: 0.1);
                    return (run, step(walk: run, time: 0.8), WalkButtons.Down, 0.7f, (float)STOPPED_TIME);
                }
                case 13: {
                    return (run, step(walk: run, time: 0.1), RUN, 3f, TURN_NEAR);
                }
                case 14: {
                    Walk climb = WalkTests.begin(move: CellMove.Climb, k: 1, j: 1, stand: 1f, cells: 0, go_on: false);
                    return (climb, climb.Next(x: 0.5f, y: 1.055f, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1), NONE, 0f, STOP_NEAR);
                }
                case 15: {
                    Walk climb = WalkTests.begin(move: CellMove.Climb, k: 1, j: 1, stand: 1f, cells: 0, go_on: false);
                    step(walk: climb, time: 0.1);
                    return (climb, step(walk: climb, time: 0.8), WalkButtons.Down, 0.7f, (float)STOPPED_TIME);
                }
                case 16: {
                    Walk climb = WalkTests.begin(move: CellMove.Climb, k: 1, j: 1, stand: 1f, cells: 0, go_on: false);
                    return (climb, step(walk: climb, time: 0.1), RUN, 1f, STOP_NEAR);
                }
                case 17: {
                    Walk drop = WalkTests.begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0, go_on: false);
                    drop.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 1f, speed_up: 0f, grounded: true, time: 0.1);
                    drop.Next(x: 0.5f, y: 0f, z: 0.6f, heading: 0f, speed: 1f, speed_up: -1f, grounded: false, time: 0.2);
                    return (drop, drop.Next(x: 0.5f, y: 0f, z: 0.6f, heading: 0f, speed: 1f, speed_up: -2f, grounded: false, time: 0.3), NONE, 0.055f, 0.3f);
                }
                case 18: {
                    Walk drop = WalkTests.begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0, go_on: false);
                    drop.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 1f, speed_up: 0f, grounded: true, time: 0.1);
                    return (drop, drop.Next(x: 0.5f, y: 0f, z: 0.6f, heading: 0f, speed: 1f, speed_up: -1f, grounded: false, time: 0.2), NONE, 0.055f, 0.05f);
                }
                case 19: {
                    Walk drop = WalkTests.begin(move: CellMove.Drop, k: -1, j: 1, stand: -1f, cells: 0, go_on: false);
                    return (drop, drop.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 1f, speed_up: 0f, grounded: true, time: 0.1), WalkButtons.Up, 0f, 0.05f);
                }
                case 20: {
                    Walk jump = WalkTests.begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
                    return (jump, jump.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1), RUN | WalkButtons.Jump, 0.2f, 0.15f);
                }
                case 21: {
                    Walk jump = WalkTests.begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
                    return (jump, jump.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1), RUN, 0f, 0.15f);
                }
                case 22: {
                    Walk jump = WalkTests.begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
                    jump.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1);
                    return (jump, jump.Next(x: 0.5f, y: 0.055f, z: 1.0f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.4), NONE, 0.3f, (float)JUMP_LAND);
                }
                case 23: {
                    Walk jump = airborne();
                    float lands = 1f * (JumpFlight.TimeLeft(speed_up: 5f, over: 0.445f, cut: true) + AIR_MORE);
                    return (jump, jump.Next(x: 0.5f, y: 0.5f, z: 0.9f, heading: 0f, speed: 1f, speed_up: 5f, grounded: false, time: 0.2), RUN | WalkButtons.Jump, lands, 2.6f);
                }
                case 24: {
                    Walk jump = airborne();
                    jump.Next(x: 0.5f, y: 0.5f, z: 0.9f, heading: 0f, speed: 6f, speed_up: 5f, grounded: false, time: 0.2);
                    float comes = 6f * JumpFlight.TimeLeft(speed_up: 5f, over: 0.945f, cut: false);
                    return (jump, jump.Next(x: 0.5f, y: 1.0f, z: 2.8f, heading: 0f, speed: 6f, speed_up: 5f, grounded: false, time: 0.4), WalkButtons.Run, comes, 0.7f + PAST_ROOM);
                }
                default: {
                    Walk jump = airborne();
                    float comes = 6f * JumpFlight.TimeLeft(speed_up: 5f, over: 0.445f, cut: false);
                    return (jump, jump.Next(x: 0.5f, y: 0.5f, z: 0.9f, heading: 0f, speed: 6f, speed_up: 5f, grounded: false, time: 0.2), RUN, comes, 2.6f + PAST_ROOM);
                }
            }
        }

        // The buttons of a call with the body at the start, facing the target, at a speed of 3.
        static WalkButtons step(Walk walk, double time) {
            return walk.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: time);
        }

        // A jump that has taken off at time 0.1.
        static Walk airborne() {
            Walk jump = WalkTests.begin(move: CellMove.Jump, k: 0, j: 3, stand: 0f, cells: 3, go_on: false);
            jump.Next(x: 0.5f, y: 0.055f, z: 0.7f, heading: 0f, speed: 3f, speed_up: 0f, grounded: true, time: 0.1);
            return jump;
        }
    }
}
