// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps over the leaves (docs/modio_spec.md 13.3; TASK-109).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WaysTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        const float TOLERANCE = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: runs

        [Test]
        public void Steps_OnAFlatFloor_HasARunToEachOfTheEightWays() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 2, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f), steps: steps, costs: costs);
            Assert.That(count, Is.EqualTo(8));
            int sides = 0, corners = 0;
            for (int n = 0; n < count; n++) {
                Assert.That(steps[n].Move, Is.EqualTo(CellMove.Run));
                if (Math.Abs(costs[n] - 0.28f) < TOLERANCE) {
                    sides++;
                } else if (Math.Abs(costs[n] - 0.39598f) < TOLERANCE) {
                    corners++;
                }
            }
            Assert.That(sides, Is.EqualTo(4));
            Assert.That(corners, Is.EqualTo(4));
        }

        [Test]
        public void Steps_OfALeafThatIsNotAFloor_HasNone() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 2, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            Assert.That(ways.Steps(leaf: tree.Find(x: 1.5f, y: 0.5f, z: 1.5f), steps: new Step[Ways.MOST_STEPS], costs: new float[Ways.MOST_STEPS]), Is.EqualTo(0));
        }

        [Test]
        public void Far_IsTheRunCostOfTheStraightDistance() {
            Assert.That(Ways.Far(from_x: 0f, from_z: 0f, to_x: 3f, to_z: 4f), Is.EqualTo(1.4f).Within(TOLERANCE));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: climbs

        [Test]
        public void Steps_WallOneHigh_HasAClimbOfCostOnePointSix() {
            var tree = WallWorld(size: 1f);
            Assert.That(climb(tree: tree, cost: out float cost), Is.EqualTo(tree.Find(x: 3.5f, y: 2.5f, z: 1.5f)));
            Assert.That(cost, Is.EqualTo(1.6f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_WallTwoHigh_HasAClimbToTheTop() {
            var tree = WallWorld(size: 2f);
            Assert.That(climb(tree: tree, cost: out float cost), Is.EqualTo(tree.Find(x: 3.5f, y: 3.5f, z: 1.5f)));
            Assert.That(cost, Is.EqualTo(2.26667f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_WallThreeHigh_HasAClimbToTheTop() {
            var tree = WallWorld(size: 3f);
            Assert.That(climb(tree: tree, cost: out float cost), Is.EqualTo(tree.Find(x: 3.5f, y: 4.5f, z: 1.5f)));
            Assert.That(cost, Is.EqualTo(2.93333f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_WallOfAQuarter_HasAClimbToTheLeafOnItsTop() {
            var tree = WallWorld(size: 0.25f);
            Assert.That(climb(tree: tree, cost: out float cost), Is.EqualTo(tree.Find(x: 3.375f, y: 1.3f, z: 1.5f)));
            Assert.That(cost, Is.EqualTo(1.6f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_TwoPiecesOneOnTheOther_HasNoClimb() {
            var tree = Make(boxes: new float[,] { { 3f, 0f, 1.5f, 6f, 1f, 3f }, { 3.5f, 1f, 1.5f, 1f, 1f, 1f }, { 3.5f, 2f, 1.5f, 1f, 1f, 1f } }, across: 6, up: 5, ahead: 3);
            Assert.That(climb(tree: tree, cost: out _), Is.EqualTo(Tree.NO_LEAF));
        }

        [Test]
        public void Steps_WallWithARoofOverTheStart_HasNoClimb() {
            var tree = Make(boxes: new float[,] { { 3f, 0f, 1.5f, 6f, 1f, 3f }, { 3.5f, 1f, 1.5f, 1f, 2f, 1f }, { 2.5f, 3f, 1.5f, 1f, 0.5f, 1f } }, across: 6, up: 5, ahead: 3);
            Assert.That(tree.Floor(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f)), Is.True);
            Assert.That(climb(tree: tree, cost: out _), Is.EqualTo(Tree.NO_LEAF));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: drops

        [Test]
        public void Steps_AtTheEdgeOfAHigherFloor_HasADropOfCostOnePointThree() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 2f, 3f }, { 4.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 6, up: 4, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: 2.5f, z: 1.5f), steps: steps, costs: costs);
            int drops = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Drop) {
                    drops++;
                    Assert.That(steps[n].Leaf, Is.EqualTo(tree.Find(x: 3.5f, y: 1.5f, z: 1.5f)));
                    Assert.That(costs[n], Is.EqualTo(1.3f).Within(TOLERANCE));
                }
            }
            Assert.That(drops, Is.EqualTo(1));
        }

        [Test]
        public void Steps_AtTheEdgeOfAFloorOverAFallOfMoreThanThree_HasNoDrop() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 5f, 3f }, { 4.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 6, up: 6, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: 5.5f, z: 1.5f), steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                Assert.That(steps[n].Move, Is.Not.EqualTo(CellMove.Drop));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: jumps

        [Test]
        public void Steps_OverAGapOfTwo_HasAJumpOfThreeSteps() {
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            int land = tree.Find(x: 5.5f, y: 1.5f, z: 1.5f);
            Assert.That(jump(tree: tree, land: land, cost: out float cost, length: out float length), Is.True);
            Assert.That(cost, Is.EqualTo(1.95f).Within(TOLERANCE));
            Assert.That(length, Is.EqualTo(3f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_OverAGapOfFour_HasNoJump() {
            var tree = GapWorld(gap_end: 7f, floor_end: 10f);
            for (int n = 5; n <= 9; n++) {
                Assert.That(jump(tree: tree, land: tree.Find(x: n + 0.5f, y: 1.5f, z: 1.5f), cost: out _, length: out _), Is.False);
            }
        }

        [Test]
        public void Steps_OverAGapWithAWallInIt_HasNoJump() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 6.5f, 0f, 1.5f, 3f, 1f, 3f }, { 4.5f, 1f, 1.5f, 1f, 2f, 1f } }, across: 8, up: 3, ahead: 3);
            Assert.That(jump(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f), cost: out _, length: out _), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: the room after a landing (docs/modio_spec.md 13.23)

        [Test]
        public void StopWay_IsTheSpeedSquaredOverTwiceTheSlowing() {
            Assert.That(Ways.StopWay(speed: Ways.HIGH_SPEED), Is.EqualTo(2.50104f).Within(TOLERANCE));
            Assert.That(Ways.StopWay(speed: Ways.LOW_SPEED), Is.EqualTo(1.13438f).Within(TOLERANCE));
            Assert.That(Ways.StopWay(speed: 0f), Is.EqualTo(0f));
        }

        [Test]
        public void Room_OfALandingOneAndAHalfFromTheEdge_IsOneAndAHalf() {
            var tree = GapWorld(gap_end: 5f, floor_end: 7f);
            Assert.That(room(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(1.5f).Within(TOLERANCE));
        }

        [Test]
        public void RiskCost_WithRoomToStop_IsZero() {
            float need = Ways.StopWay(speed: Ways.HIGH_SPEED) + Ways.EDGE_ROOM;
            Assert.That(Ways.RiskCost(room: need, speed: Ways.HIGH_SPEED), Is.EqualTo(0f));
            Assert.That(Ways.RiskCost(room: need + 3f, speed: Ways.HIGH_SPEED), Is.EqualTo(0f));
        }

        [Test]
        public void RiskCost_ShortOfTheRoom_IsTheCostOfAFallByThePartThatIsShort() {
            float need = Ways.StopWay(speed: Ways.HIGH_SPEED) + Ways.EDGE_ROOM;
            Assert.That(Ways.RiskCost(room: 0f, speed: Ways.HIGH_SPEED), Is.EqualTo(10f).Within(TOLERANCE));
            Assert.That(Ways.RiskCost(room: need / 2f, speed: Ways.HIGH_SPEED), Is.EqualTo(5f).Within(TOLERANCE));
            Assert.That(Ways.RiskCost(room: 1.5f, speed: Ways.HIGH_SPEED), Is.EqualTo(4.2338f).Within(TOLERANCE));
            Assert.That(Ways.RiskCost(room: -1f, speed: Ways.HIGH_SPEED), Is.EqualTo(10f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_LandingWithRoomToStop_CostsTheOldCost() {
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            Assert.That(jump(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f), cost: out float cost, length: out _), Is.True);
            Assert.That(cost, Is.EqualTo(1.95f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_LandingHalfAMeterFromTheEdge_HasTheJumpAtAHigherCost() {
            // A jump of 3 m on a flat floor can land at 2.289 m/s: it needs 0.6458 m, and 0.5 m is short of it by 0.1458 m.
            var tree = GapWorld(gap_end: 5f, floor_end: 6f);
            Assert.That(jump(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f), cost: out float cost, length: out _), Is.True);
            Assert.That(cost, Is.EqualTo(1.95f + 2.2578f).Within(0.005f));
        }

        [Test]
        public void Steps_HalfAMeterOfRoomForAJumpOfFour_CostsMoreThanForAJumpOfThree() {
            // A jump of 4 m can land at 3.1066 m/s: it needs 1.1053 m, and 0.5 m is short of it by 0.6053 m.
            var tree = GapWorld(gap_end: 6f, floor_end: 7f);
            Assert.That(room(tree: tree, land: tree.Find(x: 6.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(jump(tree: tree, land: tree.Find(x: 6.5f, y: 1.5f, z: 1.5f), cost: out float cost, length: out _), Is.True);
            Assert.That(cost, Is.EqualTo(2.2f + 5.4767f).Within(0.01f));
        }

        [Test]
        public void Steps_TheOnlyWayOverAGap_IsAJumpWithNoRoom_AndIsKept() {
            var tree = GapWorld(gap_end: 5f, floor_end: 6f);
            Assert.That(jump(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f), cost: out float cost, length: out _), Is.True);
            Assert.That(cost, Is.GreaterThan(1.95f));
        }

        [Test]
        public void Room_OfAFloorThatGoesOn_GoesToTheLastLeaf() {
            var tree = Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 6.5f, 0f, 1.5f, 3f, 1f, 3f }, { 9f, 0f, 1.5f, 2f, 1f, 3f } },
                across: 10, up: 3, ahead: 3);
            Assert.That(room(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(4.5f).Within(TOLERANCE));
        }

        [Test]
        public void Room_OfAFloorWithAStepDown_EndsAtTheStep() {
            var tree = Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 6.5f, 0f, 1.5f, 3f, 2f, 3f }, { 9f, 0f, 1.5f, 2f, 0.5f, 3f } },
                across: 10, up: 4, ahead: 3);
            Assert.That(room(tree: tree, land: tree.Find(x: 5.5f, y: 2.5f, z: 1.5f)), Is.EqualTo(2.5f).Within(TOLERANCE));
        }

        [Test]
        public void Room_OnACorner_IsReadInTheBearingOfTheJump() {
            var tree = Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 7.5f, 0f, 7.5f, 5f, 1f, 5f } },
                across: 10, up: 3, ahead: 10);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            float across = ways.Room(from: tree.Find(x: 2.5f, y: 1.5f, z: 2.5f), land: tree.Find(x: 5.5f, y: 1.5f, z: 5.5f));
            Assert.That(across, Is.EqualTo(6.364f).Within(0.01f));
        }

        [Test]
        public void Room_ShortBeforeTheEdge_DoesNotMoveTheLimit() {
            var tree = GapWorld(gap_end: 5f, floor_end: 8f);
            float need = Ways.StopWay(speed: Ways.HIGH_SPEED) + Ways.EDGE_ROOM;
            Assert.That(need, Is.EqualTo(2.60104f).Within(TOLERANCE));
            Assert.That(room(tree: tree, land: tree.Find(x: 5.5f, y: 1.5f, z: 1.5f)), Is.LessThan(need));
        }

        [Test]
        public void Room_AfterTheStart_MakesNoGarbage() {
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            int from = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            int land = tree.Find(x: 5.5f, y: 1.5f, z: 1.5f);
            ways.Room(from: from, land: land);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 100; call++) {
                ways.Room(from: from, land: land);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The speed at a landing (docs/modio_spec.md 13.24)

        [Test]
        public void LandSpeed_OfAJumpOfTwoAndNineTenthsUpOneAndAHalf_IsAboutThree() {
            Assert.That(Ways.LandSpeed(length: 2.9f, rise: 1.5f), Is.EqualTo(3.0932f).Within(0.05f));
        }

        [Test]
        public void LandSpeed_OnTheSameFloor_IsOverZeroAndUnderTheHighSpeed() {
            float speed = Ways.LandSpeed(length: 3f, rise: 0f);
            Assert.That(speed, Is.EqualTo(2.289f).Within(0.05f));
            Assert.That(speed, Is.LessThan(Ways.HIGH_SPEED));
        }

        [Test]
        public void RiskCost_WithTheRoomForTheLeastSpeed_IsZero() {
            Assert.That(Ways.RiskCost(room: 1.22f, speed: 3.1f), Is.EqualTo(0f));
        }

        [Test]
        public void Cap_FromTheRoomOfOnePointTwoTwo_IsAboutThreePointThree() {
            Assert.That(Ways.Cap(room: 1.22f, length: 2.9f, rise: 1.5f), Is.EqualTo(3.279f).Within(0.01f));
        }

        [Test]
        public void Cap_WithLittleRoom_IsTheLeastSpeed() {
            float least = Ways.LandSpeed(length: 2.9f, rise: 1.5f);
            Assert.That(Ways.Cap(room: 0.5f, length: 2.9f, rise: 1.5f), Is.EqualTo(least).Within(TOLERANCE));
            Assert.That(Ways.Cap(room: 0f, length: 2.9f, rise: 1.5f), Is.EqualTo(least).Within(TOLERANCE));
        }

        [Test]
        public void Cap_WithRoomToStopAtTheHighSpeed_IsTheHighSpeed() {
            Assert.That(Ways.Cap(room: 3.5f, length: 2.9f, rise: 1.5f), Is.EqualTo(Ways.HIGH_SPEED));
        }

        [Test]
        public void CapFor_AJumpWithRoom_IsTheCapOfItsRoom() {
            var tree = GapWorld(gap_end: 5f, floor_end: 6f);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            int from = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            int land = tree.Find(x: 5.5f, y: 1.5f, z: 1.5f);
            Assert.That(ways.CapFor(from: from, land: land), Is.EqualTo(Ways.LandSpeed(length: 3f, rise: 0f)).Within(0.001f));
        }

        [Test]
        public void Steps_OfTheBoxOfLevel3Log_KeepsTheJumpAtItsOwnCostWithNoRisk() {
            // The jump of the fall of 2026-12-19: from the ground at (-4.5, 2.5) to the corner of a box, room 1.22 m.
            float[,] boxes = DeskLevel.Of(number: 3).Boxes;
            var tree = new Tree(boxes: boxes, low_across: -10, high_across: 10, low_up: -3, high_up: 12, low_ahead: -4, high_ahead: 34, most_nodes: 65536);
            var joins = new Joins(tree: tree);
            var ways = new Ways(tree: tree, joins: joins);
            int start = joins.FloorAt(x: -4.427f, z: 2.445f, feet: 0.055f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: start, steps: steps, costs: costs);
            int jumps = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    jumps++;
                    Assert.That(ways.Room(from: start, land: steps[n].Leaf), Is.EqualTo(1.22f).Within(0.05f));
                    Assert.That(costs[n], Is.EqualTo(1.7f).Within(0.01f));
                    Assert.That(ways.CapFor(from: start, land: steps[n].Leaf), Is.EqualTo(3.279f).Within(0.02f));
                }
            }
            Assert.That(jumps, Is.EqualTo(1));
        }

        [Test]
        public void LandSpeedAndCap_AfterTheStart_MakeNoGarbage() {
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            int from = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            int land = tree.Find(x: 5.5f, y: 1.5f, z: 1.5f);
            ways.CapFor(from: from, land: land);
            Ways.LandSpeed(length: 3f, rise: 0f);
            Ways.Cap(room: 1f, length: 3f, rise: 0f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 100; call++) {
                Ways.LandSpeed(length: 3f, rise: 0f);
                Ways.Cap(room: 1f, length: 3f, rise: 0f);
                ways.CapFor(from: from, land: land);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void Steps_AfterTheStart_MakesNoGarbage() {
            var tree = GapWorld(gap_end: 5f, floor_end: 8f);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int leaf = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            ways.Steps(leaf: leaf, steps: steps, costs: costs);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                ways.Steps(leaf: leaf, steps: steps, costs: costs);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes, over the range from 0.</summary>
        static Tree Make(float[,] boxes, int across, int up, int ahead) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>A floor of x 0 to 6, with a wall on it at x 3 to 4 and z 1 to 2 of the size up.</summary>
        static Tree WallWorld(float size) {
            return Make(boxes: new float[,] { { 3f, 0f, 1.5f, 6f, 1f, 3f }, { 3.5f, 1f, 1.5f, 1f, size, 1f } }, across: 6, up: 5, ahead: 3);
        }

        /// <summary>A floor of x 0 to 3 and a floor from gap_end to floor_end, with a gap between them.</summary>
        static Tree GapWorld(float gap_end, float floor_end) {
            return Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { (gap_end + floor_end) / 2f, 0f, 1.5f, floor_end - gap_end, 1f, 3f } },
                across: (int)floor_end, up: 3, ahead: 3);
        }

        /// <summary>The leaf that the climb from the leaf at (2.5, 1.5, 1.5) ends in, or NO_LEAF; gives its cost.</summary>
        static int climb(Tree tree, out float cost) {
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Climb) {
                    cost = costs[n];
                    return steps[n].Leaf;
                }
            }
            cost = 0f;
            return Tree.NO_LEAF;
        }

        /// <summary>The room of the landing in the leaf, for a jump from the leaf at (2.5, 1.5, 1.5).</summary>
        static float room(Tree tree, int land) {
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            return ways.Room(from: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), land: land);
        }

        /// <summary>True when the leaf at (2.5, 1.5, 1.5) has a jump to the leaf; gives its cost and length.</summary>
        static bool jump(Tree tree, int land, out float cost, out float length) {
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump && steps[n].Leaf == land) {
                    cost = costs[n];
                    length = steps[n].Length;
                    return true;
                }
            }
            cost = 0f;
            length = 0f;
            return false;
        }
    }
}
