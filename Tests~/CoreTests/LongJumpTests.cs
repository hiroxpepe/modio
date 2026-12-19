// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Tests of the long jumps: a jump that is too long for the low speed of a run is made at the most speed, after a run-up
    /// on the floor, and the walk holds the button for the time of the flight that the ways made sure of (docs/modio_spec.md 13.31).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LongJumpTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many nodes the tree of a small world may have.</summary>
        const int POOL = 16384;

        /// <summary>The height of the two floors, the far side of the near floor and the near side of the far floor.</summary>
        const float TOP = 0.5f, NEAR_END = 2f, FAR_START = 6f;

        /// <summary>The least floor in front of the start of a long jump: the floor of the run-up is asked by columns of 0.5 m, and the body has its width.</summary>
        const float RUN_FLOOR = 0.25f;

        /// <summary>The reason number of the walk while it holds the button of a long jump (docs/npc_log_spec.md 5).</summary>
        const int WHY_LONG = 27;

        /// <summary>The reason number of the walk while it waits for the body to come to rest.</summary>
        const int WHY_SLOWING = 5;

        /// <summary>The near side of the far floor of the short gap, and the place ahead of the post in it.</summary>
        const float SHORT_START = 4f, POST_AHEAD = 3f;

        /// <summary>How many frames a walk of one jump may take.</summary>
        const int FRAMES = 600;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The name of a long jump

        [Test]
        public void Fast_OfAJumpTooLongForTheLowSpeed_IsTrue_AndOfAShortOneIsFalse() {
            Assert.That(Ways.Fast(length: 4.5f, rise: 0f), Is.True);
            Assert.That(Ways.Fast(length: 2.5f, rise: 0f), Is.False);
        }

        [Test]
        public void Fast_OfAJumpUp_IsTrueFromALessLength() {
            Assert.That(Ways.Fast(length: 3.5f, rise: 1.5f), Is.True);
            Assert.That(Ways.Fast(length: 3.5f, rise: 0f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The long jumps of the ways

        [Test]
        public void Steps_OverAGapThatOnlyTheMostSpeedGetsOver_HasLongJumps_FromLeavesWithFloorForTheRun() {
            Tree tree = Gap(wall_up: 0f);
            int jumps = overTheGap(tree: tree, least_run: out float least_run);
            Assert.That(jumps, Is.GreaterThan(0), "no jump gets over the gap");
            Assert.That(least_run, Is.GreaterThanOrEqualTo(RUN_FLOOR), "a long jump starts with less floor than its run-up needs");
        }

        [Test]
        public void Steps_WithALowWallInTheGap_HasLongJumpsStill() {
            Assert.That(overTheGap(tree: Gap(wall_up: 0.5f), least_run: out _), Is.GreaterThan(0));
        }

        [Test]
        public void Steps_WithAHighWallInTheGap_HasNoJumpOverIt() {
            Assert.That(overTheGap(tree: Gap(wall_up: 3f), least_run: out _), Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The room at the sides of a jump that is not long

        [Test]
        public void Steps_WithAPostNearTheSideOfTheFlight_HasNoStraightJump_AndWithThePostFartherOffHasIt() {
            Assert.That(straightJump(post_off: float.NaN), Is.True, "no straight jump over the short gap with no post");
            Assert.That(straightJump(post_off: 0.5f), Is.False, "a jump goes by a post that is 0.25 m from its line");
            Assert.That(straightJump(post_off: 0.75f), Is.True, "no jump goes by a post that is 0.5 m from its line");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The long jump of the walk

        [Test]
        public void Next_OfALongJumpWhileTheBodyStillMoves_HoldsNoButtonTillItIsAtRest() {
            var walk = new Walk();
            walk.Begin(move: CellMove.Jump, line_x: 0.25f, line_z: 1.25f, target_x: 0.25f, target_z: 6.25f, stand: TOP, x: 0.25f, y: TOP + DeskHuman.FEET, z: 1.25f, time: 0, go_on: false, cap: float.PositiveInfinity);
            Assert.That(walk.Next(x: 0.25f, y: TOP + DeskHuman.FEET, z: 1.25f, heading: 0f, speed: 2f, speed_up: 0f, grounded: true, time: 0), Is.EqualTo(WalkButtons.None));
            Assert.That(walk.Why, Is.EqualTo(WHY_SLOWING));
            Assert.That(walk.Next(x: 0.25f, y: TOP + DeskHuman.FEET, z: 1.3f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1), Is.EqualTo(WalkButtons.Up | WalkButtons.Run));
        }

        [Test]
        public void Next_OfALongJump_GoesUpAtTheMostSpeed_HoldsTheButtonByThePlan_AndGetsToTheLanding() {
            float[,] boxes = Boxes(wall_up: 0f);
            var walk = new Walk();
            var body = new DeskHuman(boxes: boxes, x: 0.25f, y: TOP + DeskHuman.FEET, z: 1.25f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            walk.Begin(move: CellMove.Jump, line_x: 0.25f, line_z: 1.25f, target_x: 0.25f, target_z: 6.25f, stand: TOP, x: body.X, y: body.Y, z: body.Z, time: 0, go_on: false, cap: float.PositiveInfinity);
            bool planned = false, was = true;
            float off = 0f;
            for (int frame = 0; frame < FRAMES && !walk.Done && !walk.Failed; frame++) {
                WalkButtons held = walk.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                planned |= walk.Why == WHY_LONG;
                body.Step(held: held);
                if (was && !body.Grounded && off == 0f) {
                    off = body.Speed;
                }
                was = body.Grounded;
            }
            Assert.That(planned, Is.True, "the walk did not hold the button by the plan of a long jump");
            Assert.That(off, Is.GreaterThanOrEqualTo(4.8f), "the body went up at a low speed");
            Assert.That(walk.Done, Is.True, "the walk did not get to the landing; the body is at z " + body.Z);
            Assert.That(body.Z, Is.EqualTo(6.25f).Within(0.6f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // How many jumps of the steps of the leaves of the near floor land on the far floor, and the least floor that such a
        // jump has in front of its start.
        static int overTheGap(Tree tree, out float least_run) {
            var joins = new Joins(tree: tree);
            var ways = new Ways(tree: tree, joins: joins);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var seen = new HashSet<int>();
            int jumps = 0;
            least_run = float.MaxValue;
            for (float z = -1.875f; z < NEAR_END; z += 0.25f) {
                int leaf = joins.NearFloor(x: 0.125f, feet: TOP, z: z);
                if (leaf == Tree.NO_LEAF || !seen.Add(leaf)) {
                    continue;
                }
                tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z);
                int count = ways.Steps(leaf: leaf, steps: steps, costs: costs);
                for (int at = 0; at < count; at++) {
                    tree.Stand(leaf: steps[at].Leaf, x: out float to_x, z: out float to_z);
                    if (steps[at].Move != CellMove.Jump || to_z < FAR_START) {
                        continue;
                    }
                    jumps++;
                    float length = (float)Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
                    Assert.That(Ways.Fast(length: length, rise: 0f), Is.True, "a jump over the gap is not a long one");
                    least_run = Math.Min(least_run, NEAR_END - from_z);
                }
            }
            return jumps;
        }

        // True when the steps of a leaf of the near floor have a jump straight ahead over a gap of 2 m, which is not a long one.
        // With a number, a post of 0.5 m stands in the gap, with its middle this far across from the line of the jump.
        static bool straightJump(float post_off) {
            float from_x = standAcross();
            float[,] boxes = float.IsNaN(post_off)
                ? new float[,] { { 0f, 0f, 0f, 4f, TOP, 4f }, { 0f, 0f, 6f, 4f, TOP, 4f } }
                : new float[,] { { 0f, 0f, 0f, 4f, TOP, 4f }, { 0f, 0f, 6f, 4f, TOP, 4f }, { from_x + post_off, 0f, POST_AHEAD, 0.5f, TOP + 3f, 0.5f } };
            var tree = new Tree(boxes: boxes, low_across: -2, high_across: 2, low_up: 0, high_up: 5, low_ahead: -2, high_ahead: 10, most_nodes: POOL);
            var joins = new Joins(tree: tree);
            var ways = new Ways(tree: tree, joins: joins);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int leaf = joins.NearFloor(x: from_x, feet: TOP, z: 1.25f);
            tree.Stand(leaf: leaf, x: out float stand_x, z: out float stand_z);
            Assert.That(stand_x, Is.EqualTo(from_x).Within(0.001f), "the post changed the leaf of the start");
            int count = ways.Steps(leaf: leaf, steps: steps, costs: costs);
            for (int at = 0; at < count; at++) {
                tree.Stand(leaf: steps[at].Leaf, x: out float to_x, z: out float to_z);
                if (steps[at].Move == CellMove.Jump && to_z > SHORT_START && Math.Abs(to_x - stand_x) < 0.001f) {
                    Assert.That(Ways.Fast(length: to_z - stand_z, rise: 0f), Is.False, "the straight jump is a long one");
                    return true;
                }
            }
            return false;
        }

        // The place across of the leaf of the near floor that the straight jump is made from, in the world with no post.
        static float standAcross() {
            var tree = new Tree(boxes: new float[,] { { 0f, 0f, 0f, 4f, TOP, 4f }, { 0f, 0f, 6f, 4f, TOP, 4f } }, low_across: -2, high_across: 2, low_up: 0, high_up: 5, low_ahead: -2, high_ahead: 10, most_nodes: POOL);
            tree.Stand(leaf: new Joins(tree: tree).NearFloor(x: 0.25f, feet: TOP, z: 1.25f), x: out float x, z: out _);
            return x;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The small worlds

        /// <summary>
        /// Two floors of 4 m at the same height with a gap of 4 m, which a jump at the low speed of a run does not get over,
        /// and a wall in the middle of the gap that comes up this much over the floors (none with 0).
        /// </summary>
        static float[,] Boxes(float wall_up) {
            if (wall_up <= 0f) {
                return new float[,] { { 0f, 0f, 0f, 4f, TOP, 4f }, { 0f, 0f, 8f, 4f, TOP, 4f } };
            }
            return new float[,] { { 0f, 0f, 0f, 4f, TOP, 4f }, { 0f, 0f, 8f, 4f, TOP, 4f }, { 0f, 0f, 4f, 4f, TOP + wall_up, 0.5f } };
        }

        /// <summary>The tree of the two floors and the wall.</summary>
        static Tree Gap(float wall_up) {
            return new Tree(boxes: Boxes(wall_up: wall_up), low_across: -2, high_across: 2, low_up: 0, high_up: 5, low_ahead: -2, high_ahead: 10, most_nodes: POOL);
        }
    }
}
