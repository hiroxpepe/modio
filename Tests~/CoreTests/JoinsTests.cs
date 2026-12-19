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
    /// The joins of the floor leaves (docs/modio_spec.md 13.3; TASK-108).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class JoinsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        const int HIGH_ACROSS = 0, LOW_ACROSS = 1, HIGH_AHEAD = 2, LOW_AHEAD = 3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Side

        [Test]
        public void Side_OnAFlatFloor_JoinsTheLeafOnEachSide() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var joined = new int[Joins.MOST_ON_SIDE];
            Assert.That(joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 1.5f)));
            Assert.That(joins.Side(leaf: leaf, side: LOW_ACROSS, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 0.5f, y: 1.5f, z: 1.5f)));
            Assert.That(joins.Side(leaf: leaf, side: HIGH_AHEAD, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 1.5f, y: 1.5f, z: 2.5f)));
            Assert.That(joins.Side(leaf: leaf, side: LOW_AHEAD, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 1.5f, y: 1.5f, z: 0.5f)));
        }

        [Test]
        public void Side_OfALeafOfOneWithLeavesOfHalfBesideIt_JoinsBoth() {
            var tree = SplitFloor();
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var joined = new int[Joins.MOST_ON_SIDE];
            Assert.That(joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined), Is.EqualTo(2));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 2.25f, y: 1.25f, z: 1.25f)));
            Assert.That(joined[1], Is.EqualTo(tree.Find(x: 2.25f, y: 1.25f, z: 1.75f)));
        }

        [Test]
        public void Side_OfALeafOfHalfBesideALeafOfOne_JoinsTheLeafOfOne() {
            var tree = SplitFloor();
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 2.25f, y: 1.25f, z: 1.25f);
            var joined = new int[Joins.MOST_ON_SIDE];
            Assert.That(joins.Side(leaf: leaf, side: LOW_ACROSS, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)));
        }

        [Test]
        public void Side_WithARoomOfOne_GivesTheCountOfOne() {
            var tree = SplitFloor();
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var joined = new int[1];
            Assert.That(joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined), Is.EqualTo(1));
            Assert.That(joined[0], Is.EqualTo(tree.Find(x: 2.25f, y: 1.25f, z: 1.25f)));
        }

        [Test]
        public void Side_OverAStepOfOne_JoinsNothing() {
            var tree = Make(boxes: new float[,] { { 1f, 0f, 1.5f, 2f, 1f, 3f }, { 2.5f, 0f, 1.5f, 1f, 2f, 3f } }, up: 3);
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(tree.Floor(leaf: leaf), Is.True);
            Assert.That(joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: new int[Joins.MOST_ON_SIDE]), Is.EqualTo(0));
        }

        [Test]
        public void Side_OfALeafThatIsNotAFloor_JoinsNothing() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var joins = new Joins(tree: tree);
            var joined = new int[Joins.MOST_ON_SIDE];
            int solid = tree.Find(x: 1.5f, y: 0.5f, z: 1.5f);
            int air = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(tree.Floor(leaf: solid), Is.False);
            Assert.That(tree.Floor(leaf: air), Is.True);
            for (int side = 0; side < Joins.SIDES; side++) {
                Assert.That(joins.Side(leaf: solid, side: side, joined: joined), Is.EqualTo(0));
            }
            var empty = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } }, across: 3, up: 2, ahead: 3);
            var empty_joins = new Joins(tree: empty);
            int over = empty.Find(x: 2.5f, y: 1.5f, z: 2.5f);
            Assert.That(empty.Floor(leaf: over), Is.False);
            Assert.That(empty_joins.Side(leaf: over, side: LOW_ACROSS, joined: joined), Is.EqualTo(0));
        }

        [Test]
        public void Side_OnTheDeskLevelThree_JoinsTheLeafOverTheMeetOfTheTwoPlatforms() {
            var tree = DeskTree(number: 3);
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: -0.75f, y: 2.6f, z: 15.25f);
            var joined = new int[Joins.MOST_ON_SIDE];
            Assert.That(tree.Floor(leaf: leaf), Is.True);
            // The leaves over a join are cut to the edge of each box, so that the leaf over the meet is two leaves of 0.25 m (13.38.10).
            Assert.That(joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined), Is.EqualTo(2));
            for (int at = 0; at < 2; at++) {
                Assert.That(tree.LowAcross(leaf: joined[at]), Is.EqualTo(-0.5f).Within(0.0001f));
                Assert.That(tree.Floor(leaf: joined[at]), Is.True);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Corner

        [Test]
        public void Corner_OnAFlatFloor_IsTheLeafAtTheCorner() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(joins.Corner(leaf: leaf, across_side: HIGH_ACROSS, ahead_side: HIGH_AHEAD), Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 2.5f)));
            Assert.That(joins.Corner(leaf: leaf, across_side: LOW_ACROSS, ahead_side: LOW_AHEAD), Is.EqualTo(tree.Find(x: 0.5f, y: 1.5f, z: 0.5f)));
        }

        [Test]
        public void Corner_WhenTheLeafAcrossIsNotAFloor_IsNoLeaf() {
            var tree = Make(boxes: new float[,] { { 1f, 0f, 1.5f, 2f, 1f, 3f }, { 2.5f, 0f, 2.5f, 1f, 1f, 1f } });
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(tree.Floor(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 2.5f)), Is.True);
            Assert.That(tree.Floor(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f)), Is.False);
            Assert.That(joins.Corner(leaf: leaf, across_side: HIGH_ACROSS, ahead_side: HIGH_AHEAD), Is.EqualTo(Tree.NO_LEAF));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void SideAndCorner_AfterTheStart_MakeNoGarbage() {
            var tree = SplitFloor();
            var joins = new Joins(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            var joined = new int[Joins.MOST_ON_SIDE];
            joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined);
            joins.Corner(leaf: leaf, across_side: HIGH_ACROSS, ahead_side: HIGH_AHEAD);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                joins.Side(leaf: leaf, side: HIGH_ACROSS, joined: joined);
                joins.Side(leaf: leaf, side: LOW_AHEAD, joined: joined);
                joins.Corner(leaf: leaf, across_side: HIGH_ACROSS, ahead_side: HIGH_AHEAD);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes, over the range from 0, 3 across, 2 up and 3 ahead if not said.</summary>
        static Tree Make(float[,] boxes, int across = 3, int up = 2, int ahead = 3) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>The flat floor, and a box on it at x 2.5 to 3 and z 1.5 to 2, so the cell of 2 to 3 over the floor is cut into leaves of 0.5.</summary>
        static Tree SplitFloor() {
            return Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 2.75f, 1f, 1.75f, 0.5f, 1f, 0.5f } });
        }

        /// <summary>The tree of a desk level, with the range from the boxes.</summary>
        static Tree DeskTree(int number) {
            float[,] boxes = DeskLevel.Of(number: number).Boxes;
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            return new Tree(
                boxes: boxes,
                low_across: (int)Math.Floor(low_across), high_across: (int)Math.Ceiling(high_across),
                low_up: (int)Math.Floor(low_up), high_up: (int)Math.Ceiling(high_up),
                low_ahead: (int)Math.Floor(low_ahead), high_ahead: (int)Math.Ceiling(high_ahead),
                most_nodes: POOL);
        }
    }
}
