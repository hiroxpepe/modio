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
    /// Tests of the steps that are kept from search to search, of the small tables of the search, and of the frames in which the
    /// guide thinks (docs/modio_spec.md 13.28).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class KeptTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many nodes the tree of a small world may have.</summary>
        const int POOL = 16384;

        /// <summary>A room for the steps that two leaves fill.</summary>
        const int LITTLE = 24;

        /// <summary>How many bytes a megabyte is.</summary>
        const long MEGA = 1048576L;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The steps that are kept

        [Test]
        public void Steps_TheSecondTime_AreNotMadeByTheWaysAgain_AndAreTheSame() {
            Tree tree = Floors();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var kept = new Kept(tree: tree, ways: ways);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var first = new Step[Ways.MOST_STEPS];
            var second = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var again = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            int count = kept.Steps(leaf: leaf, steps: first, costs: costs, tops: tops, top: out _);
            int calls = ways.Calls;
            Assert.That(kept.Has(leaf: leaf), Is.True);
            Assert.That(kept.Steps(leaf: leaf, steps: second, costs: again, tops: tops, top: out _), Is.EqualTo(count));
            Assert.That(ways.Calls, Is.EqualTo(calls));
            Assert.That(count, Is.GreaterThan(0));
            for (int at = 0; at < count; at++) {
                Assert.That(second[at].Leaf, Is.EqualTo(first[at].Leaf));
                Assert.That(second[at].Move, Is.EqualTo(first[at].Move));
                Assert.That(again[at], Is.EqualTo(costs[at]));
            }
        }

        [Test]
        public void Steps_GiveTheTopOfTheLeaf_AndTheTopOfEachTarget() {
            Tree tree = Floors();
            var kept = new Kept(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            int leaf = tree.Find(x: 4.5f, y: 1.5f, z: 1.5f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            int count = kept.Steps(leaf: leaf, steps: steps, costs: costs, tops: tops, top: out int top);
            Assert.That(top, Is.EqualTo(tree.TopKey(leaf: leaf)));
            bool other = false;
            for (int at = 0; at < count; at++) {
                Assert.That(tops[at], Is.EqualTo(tree.TopKey(leaf: steps[at].Leaf)));
                other |= tops[at] != top;
            }
            Assert.That(other, Is.True, "no step goes to the other floor");
        }

        [Test]
        public void Steps_AfterTheTreeLearnsABoxNear_AreMadeAgain_AndABoxFarAway_AreNot() {
            Tree tree = Floors();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var kept = new Kept(tree: tree, ways: ways);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            kept.Steps(leaf: leaf, steps: steps, costs: costs, tops: tops, top: out _);
            tree.Learn(box: new float[] { 28.5f, 0f, 1.5f, 1f, 1f, 1f });
            Assert.That(kept.Has(leaf: leaf), Is.True, "a box 20 m away put the steps out");
            tree.Learn(box: new float[] { 1.5f, 1f, 2.5f, 1f, 1f, 1f });
            Assert.That(kept.Has(leaf: leaf), Is.False, "a box 1 m away did not put the steps out");
            int calls = ways.Calls;
            int count = kept.Steps(leaf: leaf, steps: steps, costs: costs, tops: tops, top: out _);
            Assert.That(ways.Calls, Is.EqualTo(calls + 1));
            var fresh = new Step[Ways.MOST_STEPS];
            Assert.That(count, Is.EqualTo(ways.Steps(leaf: leaf, steps: fresh, costs: costs)));
        }

        [Test]
        public void Steps_WithLittleRoom_PutAllOut_AndAreStillTheStepsOfTheWays() {
            Tree tree = Floors();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var kept = new Kept(tree: tree, ways: ways, steps: LITTLE);
            var steps = new Step[Ways.MOST_STEPS];
            var fresh = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            for (float x = 0.5f; x < 12f; x += 1f) {
                int leaf = tree.Find(x: x, y: 1.5f, z: 1.5f);
                if (!tree.Floor(leaf: leaf)) {
                    continue;
                }
                int count = kept.Steps(leaf: leaf, steps: steps, costs: costs, tops: tops, top: out _);
                Assert.That(count, Is.EqualTo(ways.Steps(leaf: leaf, steps: fresh, costs: costs)));
            }
            Assert.That(kept.Emptied, Is.GreaterThan(0));
        }

        [Test]
        public void Warm_MakesNoMoreThanTheNumber_AndWhenTheLineIsEmptyASearchMakesNone() {
            Tree tree = Floors();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var search = new Search(tree: tree, ways: ways);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(search.Kept.Warm(leaf: leaf, most: 2), Is.LessThanOrEqualTo(2));
            Assert.That(ways.Calls, Is.LessThanOrEqualTo(2));
            Assert.That(search.Kept.Waiting, Is.GreaterThan(0));
            for (int call = 0; call < 1000 && search.Kept.Waiting > 0; call++) {
                search.Kept.Warm(leaf: leaf, most: 2);
            }
            Assert.That(search.Kept.Waiting, Is.EqualTo(0));
            int calls = ways.Calls;
            Assert.That(search.Find(leaf: leaf, goal_x: 10.5f, goal_z: 1.5f, way: new List<Step>()), Is.True);
            Assert.That(ways.Calls, Is.EqualTo(calls));
        }

        [Test]
        public void Steps_AndWarm_AfterAllIsKept_MakeNoGarbage() {
            Tree tree = Floors();
            var kept = new Kept(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            for (int call = 0; call < 1000 && (call == 0 || kept.Waiting > 0); call++) {
                kept.Warm(leaf: leaf, most: 8);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                kept.Steps(leaf: leaf, steps: steps, costs: costs, tops: tops, top: out _);
                kept.Warm(leaf: leaf, most: 8);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The search

        [Test]
        public void Find_TheSecondTime_MakesNoStepsByTheWays() {
            Tree tree = Floors();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var search = new Search(tree: tree, ways: ways);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: leaf, goal_x: 10.5f, goal_z: 1.5f, way: way), Is.True);
            int steps = way.Count;
            int calls = ways.Calls;
            Assert.That(calls, Is.GreaterThan(0));
            Assert.That(search.Find(leaf: leaf, goal_x: 10.5f, goal_z: 1.5f, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(steps));
            Assert.That(ways.Calls, Is.EqualTo(calls));
            Assert.That(search.Full, Is.False);
        }

        [Test]
        public void NewSearch_ForTheTreeOfLevel3_TakesUnderFourMegabytes() {
            float[,] boxes = DeskLevel.Of(number: 3).Boxes;
            var tree = new Tree(boxes: boxes, low_across: -10, high_across: 10, low_up: -3, high_up: 12, low_ahead: -4, high_ahead: 34, most_nodes: 65536);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            long before = GC.GetAllocatedBytesForCurrentThread();
            var search = new Search(tree: tree, ways: ways);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(search.Full, Is.False);
            Assert.That(bytes, Is.LessThan(4L * MEGA), "a new search took " + bytes + " bytes");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide

        [Test]
        public void Next_WhileStepsAreStillToMake_ThinksWithNoButton_AndThenGivesAWay() {
            Tree tree = Floors();
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            WalkButtons held = guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Thinking, Is.True);
            Assert.That(held, Is.EqualTo(WalkButtons.None));
            int calls = 1;
            while (guide.Thinking && calls < 1000) {
                held = guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: calls * 0.02);
                calls++;
            }
            Assert.That(guide.Thinking, Is.False);
            Assert.That(calls, Is.GreaterThan(2));
            Assert.That(guide.Kept.Waiting, Is.EqualTo(0));
            Assert.That(guide.Ended, Is.False);
            Assert.That(held, Is.Not.EqualTo(WalkButtons.None));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Two floors with a gap of 2 m between them: x 0 to 5 and x 7 to 12, 3 m wide, in a tree that is 30 m long.</summary>
        static Tree Floors() {
            return new Tree(
                boxes: new float[,] { { 2.5f, 0f, 1.5f, 5f, 1f, 3f }, { 9.5f, 0f, 1.5f, 5f, 1f, 3f } },
                low_across: 0, high_across: 30, low_up: 0, high_up: 4, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
        }
    }
}
