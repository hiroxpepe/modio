// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The table of the steps of every floor leaf, made once at the start (docs/modio_spec.md 13.60; TASK-155).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StepTableTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("13.60.4 row 2: each floor leaf is made once at the start, and none after it")]
        public void New_MakesEachFloorLeafOnce_AndNoneAfterIt([Values(1, 2, 3)] int level) {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: level).Boxes).Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            List<int> leaves = floorsOf(tree: tree);
            Assert.That(leaves.Count, Is.GreaterThan(300));
            Assert.That(table.Leaves, Is.EqualTo(leaves.Count));
            Assert.That(ways.Calls, Is.EqualTo(leaves.Count));
            var search = new Search(tree: tree, table: table, seen: null);
            search.Find(leaf: leaves[0], goal_x: 0f, goal_z: 20f, way: new List<Step>());
            Assert.That(ways.Calls, Is.EqualTo(leaves.Count), "a search makes none");
        }

        [Test, Description("13.60 rule 2: the table gives the steps, the costs and the tops that the ways give")]
        public void Steps_OfEveryLeaf_AreTheStepsOfTheWays() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            Step[] given = new Step[Ways.MOST_STEPS], right = new Step[Ways.MOST_STEPS];
            float[] given_costs = new float[Ways.MOST_STEPS], right_costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            int all = 0;
            foreach (int leaf in floorsOf(tree: tree)) {
                int count = table.Steps(leaf: leaf, seen: null, steps: given, costs: given_costs, tops: tops, top: out int top);
                Assert.That(count, Is.EqualTo(ways.Steps(leaf: leaf, steps: right, costs: right_costs)));
                Assert.That(top, Is.EqualTo(tree.TopKey(leaf: leaf)));
                for (int at = 0; at < count; at++) {
                    Assert.That((given[at].Leaf, given[at].Move, given[at].Length, given_costs[at]), Is.EqualTo((right[at].Leaf, right[at].Move, right[at].Length, right_costs[at])));
                    Assert.That(tops[at], Is.EqualTo(tree.TopKey(leaf: right[at].Leaf)));
                    all++;
                }
            }
            Assert.That(all, Is.GreaterThan(3000));
        }

        [Test, Description("13.60 rule 4: only the steps to leaves that are seen are given, and the leaf itself may be not seen")]
        public void Steps_WithTheFlags_AreOnlyThoseToSeenLeaves() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            int leaf = floorsOf(tree: tree)[0];
            int all = table.Steps(leaf: leaf, seen: null, steps: steps, costs: costs, tops: tops, top: out _);
            Assert.That(all, Is.GreaterThan(1));
            int target = steps[1].Leaf;
            float cost = costs[1];
            var seen = new Seen(tree: tree);
            Assert.That(table.Steps(leaf: leaf, seen: seen, steps: steps, costs: costs, tops: tops, top: out _), Is.EqualTo(0), "nothing is seen");
            seen.Mark(leaf: target);
            Assert.That(table.Steps(leaf: leaf, seen: seen, steps: steps, costs: costs, tops: tops, top: out _), Is.EqualTo(1));
            Assert.That(steps[0].Leaf, Is.EqualTo(target));
            Assert.That(costs[0], Is.EqualTo(cost));
        }

        [Test, Description("13.60.6 row 3: a leaf that is no floor leaf, and a number out of the tree, have no step")]
        public void Steps_OfNoFloorLeaf_AreNone() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            foreach (int leaf in new[] { Tree.NO_LEAF, tree.LeafRoom, tree.Find(x: 0f, y: -0.25f, z: 2f) }) {
                Assert.That(table.Steps(leaf: leaf, seen: null, steps: steps, costs: costs, tops: tops, top: out _), Is.EqualTo(0), "leaf " + leaf);
            }
        }

        [Test, Description("13.60 rule 3: two that read one table have flags of their own")]
        public void Search_TwoWithOneTable_HaveFlagsOfTheirOwn() {
            Tree tree = GuideMindTests.Make(boxes: new float[,] { { 0f, 0f, 5f, 6f, 1f, 10f } }).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            var one = new Seen(tree: tree);
            foreach (int leaf in floorsOf(tree: tree)) {
                one.Mark(leaf: leaf);
            }
            int from = tree.Find(x: 0.5f, y: 1.1f, z: 2.5f);
            var way = new List<Step>();
            Assert.That(new Search(tree: tree, table: table, seen: one).Find(leaf: from, goal_x: 0.5f, goal_z: 7.5f, way: way), Is.True);
            Assert.That(new Search(tree: tree, table: table, seen: new Seen(tree: tree)).Find(leaf: from, goal_x: 0.5f, goal_z: 7.5f, way: way), Is.False);
        }

        [Test, Description("13.60 rule 2: the guide reads the table that it is given, and makes none of its own")]
        public void Next_WithAnEmptyTable_HasNoWay() {
            float[,] boxes = { { 0f, 0f, 5f, 6f, 1f, 10f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 6f, eye_z: 2.5f, heading_degrees: 0f, reach: 20f, half_yaw: 180f, half_pitch: 80f);
            Tree bare = new Tree(boxes: new float[0, 6], low_across: know.Truth.FirstAcross, high_across: know.Truth.FirstAcross + know.Truth.RootsAcross, low_up: know.Truth.FirstUp, high_up: know.Truth.FirstUp + know.Truth.RootsUp, low_ahead: know.Truth.FirstAhead, high_ahead: know.Truth.FirstAhead + know.Truth.RootsAhead, most_nodes: 64);
            var empty = new StepTable(tree: bare, ways: new Ways(tree: bare, joins: new Joins(tree: bare)));
            Assert.That(empty.Leaves, Is.EqualTo(0));
            foreach (bool with_ways in new[] { true, false }) {
                var guide = with_ways ? new Guide(known: know) : new Guide(known: know, table: empty);
                guide.SeeHome(home_x: 0.5f, home_z: 8.5f);
                guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
                Assert.That(guide.NoHomeWay, Is.EqualTo(!with_ways));
            }
        }

        [Test, Description("13.60 rule 12: reading the table makes no garbage")]
        public void Steps_ManyCalls_MakeNoGarbage() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            var seen = new Seen(tree: tree);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            List<int> leaves = floorsOf(tree: tree);
            for (int at = 0; at < leaves.Count; at += 2) {
                seen.Mark(leaf: leaves[at]);
            }
            int given = 0;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int at = 0; at < leaves.Count; at++) {
                given += table.Steps(leaf: leaves[at], seen: seen, steps: steps, costs: costs, tops: tops, top: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(given, Is.GreaterThan(1000));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Every floor leaf of the tree.</summary>
        static List<int> floorsOf(Tree tree) {
            var room = new int[Tree.LEAVES_IN_ROOT];
            var floors = new List<int>();
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: room);
                        for (int at = 0; at < count; at++) {
                            if (tree.Floor(leaf: room[at])) {
                                floors.Add(room[at]);
                            }
                        }
                    }
                }
            }
            return floors;
        }
    }
}
