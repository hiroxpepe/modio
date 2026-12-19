// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Diagnostics;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The jumps that are made from the landing, not from the edge (docs/modio_spec.md 13.25; TASK-128).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WaysJumpTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        const float TOLERANCE = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // JumpFlight.HeightAt

        [Test]
        public void HeightAt_OfAFullHold_IsTheHeightOfAFreeFlight() {
            Assert.That(JumpFlight.HeightAt(hold: JumpFlight.FULL_HOLD, time: 0f), Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(JumpFlight.HeightAt(hold: JumpFlight.FULL_HOLD, time: 0.3f), Is.EqualTo((6f * 0.3f) - (9.81f * 0.09f / 2f)).Within(TOLERANCE));
        }

        [Test]
        public void HeightAt_AtThePeakTime_IsThePeak() {
            float time = (JumpFlight.FULL_HOLD + JumpFlight.CUT_LAG);
            Assert.That(JumpFlight.HeightAt(hold: JumpFlight.FULL_HOLD, time: time), Is.EqualTo(JumpFlight.Peak(hold: JumpFlight.FULL_HOLD)).Within(0.01f));
        }

        [Test]
        public void HeightAt_AfterAShortHold_FallsFromThePeak() {
            // Hold 0.1: the going up is cut at 0.15 s, at the height 0.7897; 0.2 s after that the feet are 0.1962 lower.
            Assert.That(JumpFlight.HeightAt(hold: 0.1f, time: 0.35f), Is.EqualTo(0.7897f - 0.1962f).Within(0.005f));
        }

        [Test]
        public void HeightAt_AtTheAirTime_IsTheRise() {
            float air = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: 1f);
            Assert.That(JumpFlight.HeightAt(hold: JumpFlight.FULL_HOLD, time: air), Is.EqualTo(1f).Within(0.01f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // MarginCost and Margin

        [Test]
        public void MarginCost_IsTheCostOfAFallByThePartOfTheWantedMarginThatIsShort() {
            Assert.That(Ways.MARGIN_WANT, Is.EqualTo(0.75f));
            Assert.That(Ways.MarginCost(margin: 0.75f), Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(Ways.MarginCost(margin: 1.5f), Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(Ways.MarginCost(margin: 0.25f), Is.EqualTo(Ways.FALL_COST * 2f / 3f).Within(TOLERANCE));
            Assert.That(Ways.MarginCost(margin: 0f), Is.EqualTo(Ways.FALL_COST).Within(TOLERANCE));
        }

        [Test]
        public void Margin_OfALeafHalfAMeterFromTheEdge_IsHalfAMeter() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 1.5f, 1f, 1f, 3f } }, across: 2, up: 3, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            Assert.That(ways.Margin(land: tree.Find(x: 0.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(0.5f).Within(0.03f));
        }

        [Test]
        public void Margin_OfALeafInTheMiddleOfAFloor_IsTheWayToTheNearestEdge() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 3, ahead: 3);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            Assert.That(ways.Margin(land: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(1.5f).Within(0.03f));
        }

        [Test]
        public void Margin_OnAWideFloor_IsAtTheMost() {
            var tree = Make(boxes: new float[,] { { 4.5f, 0f, 4.5f, 9f, 1f, 9f } }, across: 9, up: 3, ahead: 9);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            Assert.That(ways.Margin(land: tree.Find(x: 4.5f, y: 1.5f, z: 4.5f)), Is.EqualTo(Ways.MARGIN_MOST).Within(TOLERANCE));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: the candidates

        [Test]
        public void Steps_OverAGapOfTwoAndOfThree_HaveTheJumps() {
            Assert.That(jumpTo(tree: GapWorld(gap_end: 5f, floor_end: 9f), cost: out _, x: 5.5f, y: 1.5f, z: 1.5f), Is.True);
            Assert.That(jumpTo(tree: GapWorld(gap_end: 6f, floor_end: 10f), cost: out _, x: 6.5f, y: 1.5f, z: 1.5f), Is.True);
        }

        [Test]
        public void Steps_UpToATopOfOneAndAHalfWithTheGroundGoingOn_HasAJump() {
            // The ground goes on under and in front of the top: the old rule asked for an end of the floor in the way.
            // The start is 2.5 m from the wall, so that the flight is over it at the most speed of a run too (13.26).
            var tree = Make(boxes: new float[,] { { 5f, 0f, 1.5f, 10f, 1f, 3f }, { 6.5f, 1f, 1.5f, 5f, 1.5f, 3f } }, across: 10, up: 4, ahead: 3);
            int ups = 0;
            foreach (var land in jumpsOf(tree: tree, from_x: 1.5f, from_y: 1.5f, from_z: 1.5f)) {
                if (tree.LowUp(leaf: land) > 2f) {
                    ups++;
                    Assert.That(tree.LowUp(leaf: land), Is.EqualTo(2.5f).Within(TOLERANCE));
                }
            }
            Assert.That(ups, Is.GreaterThan(0));
        }

        [Test]
        public void Steps_UpToATopOfOneAndAHalfFromNearTheWall_HasNoJumpBecauseTheFlightAtTheMostSpeedMeetsIt() {
            // 1.5 m from the wall the body is up 1.5 m in time at the low speed, and not at the most speed of a run (13.26).
            var tree = Make(boxes: new float[,] { { 5f, 0f, 1.5f, 10f, 1f, 3f }, { 6.5f, 1f, 1.5f, 5f, 1.5f, 3f } }, across: 10, up: 4, ahead: 3);
            foreach (var land in jumpsOf(tree: tree, from_x: 2.5f, from_y: 1.5f, from_z: 1.5f)) {
                Assert.That(tree.LowUp(leaf: land), Is.LessThan(2f));
            }
        }

        [Test]
        public void AirSpeed_OfARun_IsTheSpeedAfterThePushesThatComeUnderTheLimit() {
            Assert.That(Push.AirSpeed(speed: 0f), Is.EqualTo(3.6f).Within(TOLERANCE));
            Assert.That(Push.AirSpeed(speed: 3.247f), Is.EqualTo(5.047f).Within(TOLERANCE));
            Assert.That(Push.AirSpeed(speed: 3.3f), Is.EqualTo(3.3f).Within(TOLERANCE));
            Assert.That(Push.MOST, Is.EqualTo(5.05f).Within(TOLERANCE));
        }

        [Test]
        public void Steps_UnderATopWhoseUnderSideIsAMeterOver_HasNoJumpThatGoesUnderIt() {
            var open = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 7.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 9, up: 4, ahead: 3);
            Assert.That(jumpTo(tree: open, cost: out _, x: 6.5f, y: 1.5f, z: 1.5f), Is.True);
            var shut = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 7.5f, 0f, 1.5f, 3f, 1f, 3f }, { 4.5f, 2f, 1.5f, 2f, 1f, 3f } }, across: 9, up: 4, ahead: 3);
            Assert.That(jumpTo(tree: shut, cost: out _, x: 6.5f, y: 1.5f, z: 1.5f), Is.False);
        }

        [Test]
        public void Steps_OnAFlatFloor_HasNoJump() {
            var tree = Make(boxes: new float[,] { { 4f, 0f, 1.5f, 8f, 1f, 3f } }, across: 8, up: 3, ahead: 3);
            Assert.That(jumpsOf(tree: tree, from_x: 2.5f, from_y: 1.5f, from_z: 1.5f).Length, Is.EqualTo(0));
        }

        [Test]
        public void Steps_ToALandingThatADropReaches_HasNoJumpToIt() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 2f, 3f }, { 6f, 0f, 1.5f, 6f, 1f, 3f } }, across: 9, up: 4, ahead: 3);
            Assert.That(jumpTo(tree: tree, cost: out _, x: 3.5f, y: 1.5f, z: 1.5f, from_y: 2.5f), Is.False);
            Assert.That(jumpTo(tree: tree, cost: out _, x: 5.5f, y: 1.5f, z: 1.5f, from_y: 2.5f), Is.True);
        }

        [Test]
        public void Steps_ALandingFartherThanTheMost_HasNoJump() {
            var tree = GapWorld(gap_end: 8f, floor_end: 11f);
            Assert.That(jumpTo(tree: tree, cost: out _, x: 9.5f, y: 1.5f, z: 1.5f), Is.False);
            foreach (var land in jumpsOf(tree: tree, from_x: 2.5f, from_y: 1.5f, from_z: 1.5f)) {
                Assert.That(land, Is.Not.EqualTo(Tree.NO_LEAF));
            }
        }

        [Test]
        public void Steps_OverAGapOfTwo_CostsTheBaseThePerMeterAndTheMarginOfTheLanding() {
            // The landing is 0.5 m from the edge behind it: the margin cost of 0.5 m.
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            Assert.That(jumpTo(tree: tree, cost: out float cost, x: 5.5f, y: 1.5f, z: 1.5f), Is.True);
            Assert.That(cost, Is.EqualTo(Ways.JUMP_BASE + (Ways.JUMP_PER * 3f) + Ways.MarginCost(margin: 0.5f)).Within(0.05f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: the count

        [Test]
        public void MostJumps_IsSixtyFour() {
            Assert.That(Ways.MOST_JUMPS, Is.EqualTo(64));
        }

        [Test]
        public void Steps_WithRoomForTwoJumps_GivesTheTwoOfLeastCost() {
            var tree = Level3Tree(out var joins);
            var ways = new Ways(tree: tree, joins: joins);
            int start = joins.FloorAt(x: -4.427f, z: 2.445f, feet: 0.055f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: start, steps: steps, costs: costs);
            int others = 0;
            var jump_costs = new System.Collections.Generic.List<float>();
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    jump_costs.Add(costs[n]);
                } else {
                    others++;
                }
            }
            Assert.That(jump_costs.Count, Is.GreaterThan(2));
            jump_costs.Sort();
            var few_steps = new Step[others + 2];
            var few_costs = new float[others + 2];
            int few_count = ways.Steps(leaf: start, steps: few_steps, costs: few_costs);
            Assert.That(few_count, Is.EqualTo(others + 2));
            var few_jump_costs = new System.Collections.Generic.List<float>();
            for (int n = 0; n < few_count; n++) {
                if (few_steps[n].Move == CellMove.Jump) {
                    few_jump_costs.Add(few_costs[n]);
                }
            }
            few_jump_costs.Sort();
            Assert.That(few_jump_costs.Count, Is.EqualTo(2));
            Assert.That(few_jump_costs[0], Is.EqualTo(jump_costs[0]).Within(TOLERANCE));
            Assert.That(few_jump_costs[1], Is.EqualTo(jump_costs[1]).Within(TOLERANCE));
        }

        [Test]
        public void Steps_FromALeafOfLevel3WithMoreJumpsThanTheMost_GivesSixtyFourAndTheyAreTheCheapest() {
            var tree = Level3Tree(out var joins);
            var ways = new Ways(tree: tree, joins: joins);
            int start = tree.Find(x: -5.75f, y: 2.75f, z: 9.25f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: start, steps: steps, costs: costs);
            int others = 0;
            var jump_costs = new System.Collections.Generic.List<float>();
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    jump_costs.Add(costs[n]);
                } else {
                    others++;
                }
            }
            Assert.That(jump_costs.Count, Is.EqualTo(Ways.MOST_JUMPS));
            jump_costs.Sort();
            // With room for one jump less, the dearest of the 64 is the one that is left out.
            var few_steps = new Step[others + Ways.MOST_JUMPS - 1];
            var few_costs = new float[others + Ways.MOST_JUMPS - 1];
            int few_count = ways.Steps(leaf: start, steps: few_steps, costs: few_costs);
            var few_jump_costs = new System.Collections.Generic.List<float>();
            for (int n = 0; n < few_count; n++) {
                if (few_steps[n].Move == CellMove.Jump) {
                    few_jump_costs.Add(few_costs[n]);
                }
            }
            few_jump_costs.Sort();
            Assert.That(few_jump_costs.Count, Is.EqualTo(Ways.MOST_JUMPS - 1));
            for (int n = 0; n < few_jump_costs.Count; n++) {
                Assert.That(few_jump_costs[n], Is.EqualTo(jump_costs[n]).Within(TOLERANCE));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Steps: the boxes of Level_3

        [Test]
        public void Steps_FromTheStartPlaceOfLevel3_HasManyJumpsUpToTheBoxAndTheCheapestIsNearlyStraight() {
            var tree = Level3Tree(out var joins);
            var ways = new Ways(tree: tree, joins: joins);
            int start = joins.FloorAt(x: -4.427f, z: 2.445f, feet: 0.055f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: start, steps: steps, costs: costs);
            tree.Stand(leaf: start, x: out float from_x, z: out float from_z);
            int ups = 0;
            float cheapest = float.MaxValue;
            int cheapest_leaf = Tree.NO_LEAF;
            float corner = float.MaxValue;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move != CellMove.Jump) {
                    continue;
                }
                int land = steps[n].Leaf;
                tree.Stand(leaf: land, x: out float to_x, z: out float to_z);
                float length = (float)Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
                Assert.That(length, Is.InRange(Ways.JUMP_LEAST - TOLERANCE, Ways.JUMP_MOST + TOLERANCE));
                float least = Ways.JUMP_BASE + (Ways.JUMP_PER * length) + Ways.MarginCost(margin: ways.Margin(land: land));
                Assert.That(costs[n], Is.GreaterThanOrEqualTo(least - 0.05f));
                if (tree.LowUp(leaf: land) < 1f) {
                    continue;
                }
                ups++;
                if (Math.Abs(to_x - from_x) < 0.01f + (0.2679f * (to_z - from_z)) && costs[n] < cheapest) {
                    cheapest = costs[n];
                    cheapest_leaf = land;
                }
                if (Math.Abs(to_x + 6.25f) < 0.01f && Math.Abs(to_z - 4.75f) < 0.01f) {
                    corner = costs[n];
                }
            }
            Assert.That(ups, Is.GreaterThanOrEqualTo(4));
            Assert.That(cheapest_leaf, Is.Not.EqualTo(Tree.NO_LEAF), "a jump within 15 degrees of straight at the box");
            Assert.That(corner, Is.GreaterThan(cheapest), "the corner jump of the fall of 2026-12-19 is not the cheapest");
        }

        [Test]
        public void Steps_AfterTheStartInTheWorldOfLevel3_TakeUnderASecondForAThousandCallsAndMakeNoGarbage() {
            var tree = Level3Tree(out var joins);
            var ways = new Ways(tree: tree, joins: joins);
            int start = joins.FloorAt(x: -4.427f, z: 2.445f, feet: 0.055f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            ways.Steps(leaf: start, steps: steps, costs: costs);
            var watch = new Stopwatch();
            long before = GC.GetAllocatedBytesForCurrentThread();
            watch.Start();
            for (int n = 0; n < 1000; n++) {
                ways.Steps(leaf: start, steps: steps, costs: costs);
            }
            watch.Stop();
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(watch.ElapsedMilliseconds, Is.LessThan(1000L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static Tree Make(float[,] boxes, int across, int up, int ahead) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>The tree of the boxes of Level_3, with its joins.</summary>
        static Tree Level3Tree(out Joins joins) {
            float[,] boxes = DeskLevel.Of(number: 3).Boxes;
            var tree = new Tree(boxes: boxes, low_across: -10, high_across: 10, low_up: -3, high_up: 12, low_ahead: -4, high_ahead: 34, most_nodes: 65536);
            joins = new Joins(tree: tree);
            return tree;
        }

        /// <summary>A floor of x 0 to 3 and a floor from gap_end to floor_end, with a gap between them.</summary>
        static Tree GapWorld(float gap_end, float floor_end) {
            return Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { (gap_end + floor_end) / 2f, 0f, 1.5f, floor_end - gap_end, 1f, 3f } },
                across: (int)floor_end, up: 4, ahead: 3);
        }

        /// <summary>The landing leaves of the jumps from the leaf at the place (from_x, from_y, from_z).</summary>
        static int[] jumpsOf(Tree tree, float from_x, float from_y, float from_z) {
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: from_x, y: from_y, z: from_z), steps: steps, costs: costs);
            int jumps = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    jumps++;
                }
            }
            var lands = new int[jumps];
            int at = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    lands[at++] = steps[n].Leaf;
                }
            }
            return lands;
        }

        /// <summary>True when the leaf at (2.5, from_y, 1.5) has a jump to the leaf at (x, y, z); gives its cost.</summary>
        static bool jumpTo(Tree tree, out float cost, float x, float y, float z, float from_y = 1.5f) {
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int target = tree.Find(x: x, y: y, z: z);
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: from_y, z: 1.5f), steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump && steps[n].Leaf == target) {
                    cost = costs[n];
                    return true;
                }
            }
            cost = 0f;
            return false;
        }
    }
}
