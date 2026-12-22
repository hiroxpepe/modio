// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Tests of the different ways of a search: the chance of a run is put on each step from one top to another, so that the
    /// seed of the run changes which tops the way goes over (docs/modio_spec.md 13.27).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SearchWaysTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many nodes the tree of a small world may have.</summary>
        const int POOL = 16384;

        /// <summary>How many seeds are tried.</summary>
        const uint SEEDS = 6u;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The number of a top

        [Test]
        public void TopKey_OfTwoLeavesOnOneTop_IsTheSame_AndOfAnotherTopIsNot() {
            Tree tree = TwoWays();
            int near = tree.TopKey(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 1.5f));
            int far = tree.TopKey(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 7.5f));
            int other = tree.TopKey(leaf: tree.Find(x: 7.5f, y: 1.5f, z: 1.5f));
            Assert.That(near, Is.Not.EqualTo(0));
            Assert.That(far, Is.EqualTo(near));
            Assert.That(other, Is.Not.EqualTo(0));
            Assert.That(other, Is.Not.EqualTo(near));
        }

        [Test]
        public void TopKey_OfALeafThatIsNoFloor_IsZero() {
            Tree tree = TwoWays();
            Assert.That(tree.TopKey(leaf: Tree.NO_LEAF), Is.EqualTo(0));
            Assert.That(tree.TopKey(leaf: tree.Find(x: 4f, y: 1.5f, z: 1.5f)), Is.EqualTo(0));
        }

        [Test]
        public void TopKey_InATreeWithTheBoxesInAnotherOrder_IsTheSame() {
            Tree tree = TwoWays();
            float[,] boxes = Boxes();
            int last = boxes.GetLength(0) - 1;
            for (int part = 0; part < 6; part++) {
                (boxes[0, part], boxes[last, part]) = (boxes[last, part], boxes[0, part]);
            }
            var turned = new Tree(boxes: boxes, low_across: 0, high_across: 15, low_up: 0, high_up: 4, low_ahead: 0, high_ahead: 9, most_nodes: POOL);
            Assert.That(turned.TopKey(leaf: turned.Find(x: 7.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(tree.TopKey(leaf: tree.Find(x: 7.5f, y: 1.5f, z: 1.5f))));
            Assert.That(turned.TopKey(leaf: turned.Find(x: 0.5f, y: 1.5f, z: 1.5f)), Is.EqualTo(tree.TopKey(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 1.5f))));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The way by the seed

        [Test]
        public void Find_WithNoSeed_TakesTheStraightWay() {
            Tree tree = TwoWays();
            Assert.That(overTheLongWay(tree: tree, seed: 0u), Is.False);
        }

        [Test]
        public void Find_WithDifferentSeeds_TakesTheStraightWayAndTheLongWay() {
            Tree tree = TwoWays();
            var search = SearchOf(tree: tree);
            int straight = 0;
            int long_way = 0;
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                if (overTheLongWay(tree: tree, search: search, seed: seed * 2654435761u)) {
                    long_way++;
                } else {
                    straight++;
                }
            }
            Assert.That(straight, Is.GreaterThan(0));
            Assert.That(long_way, Is.GreaterThan(0));
        }

        [Test]
        public void Find_WithOneSeed_TakesTheSameWayEachTime() {
            Tree tree = TwoWays();
            var search = SearchOf(tree: tree);
            for (uint seed = 1u; seed <= SEEDS / 2u; seed++) {
                bool first = overTheLongWay(tree: tree, search: search, seed: seed * 2654435761u);
                Assert.That(overTheLongWay(tree: tree, search: search, seed: seed * 2654435761u), Is.EqualTo(first));
            }
        }

        [Test]
        public void Find_WithASeed_AfterTheFirst_MakesNoGarbage() {
            Tree tree = TwoWays();
            var search = SearchOf(tree: tree);
            search.Seed = 2654435761u;
            int start = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var way = new List<Step>();
            search.Find(leaf: start, goal_x: 13.5f, goal_z: 1.5f, way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 2; n++) {
                search.Find(leaf: start, goal_x: 13.5f, goal_z: 1.5f, way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// The boxes of the world of two ways: a start top and a goal top with gaps of 2 m, a straight top between them, and a
        /// long way at the side over two small tops.
        /// </summary>
        static float[,] Boxes() {
            return new float[,] {
                { 1.5f, 0f, 4.5f, 3f, 1f, 9f }, { 13.5f, 0f, 4.5f, 3f, 1f, 9f }, { 7.5f, 0f, 1.5f, 5f, 1f, 3f },
                { 5.75f, 0f, 7.5f, 1.5f, 1f, 3f }, { 9.25f, 0f, 7.5f, 1.5f, 1f, 3f },
            };
        }

        static Tree TwoWays() {
            return new Tree(boxes: Boxes(), low_across: 0, high_across: 15, low_up: 0, high_up: 4, low_ahead: 0, high_ahead: 9, most_nodes: POOL);
        }

        static Search SearchOf(Tree tree) {
            return new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree))), seen: null);
        }

        static bool overTheLongWay(Tree tree, uint seed) {
            return overTheLongWay(tree: tree, search: SearchOf(tree: tree), seed: seed);
        }

        /// <summary>True when the way from the start to the goal goes over a small top of the long way.</summary>
        static bool overTheLongWay(Tree tree, Search search, uint seed) {
            search.Seed = seed;
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f), goal_x: 13.5f, goal_z: 1.5f, way: way), Is.True);
            int small = tree.TopKey(leaf: tree.Find(x: 5.75f, y: 1.5f, z: 7.5f));
            for (int at = 0; at < way.Count; at++) {
                if (tree.TopKey(leaf: way[at].Leaf) == small) {
                    return true;
                }
            }
            return false;
        }
    }
}
