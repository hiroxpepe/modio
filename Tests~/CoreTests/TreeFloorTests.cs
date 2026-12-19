// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The solid leaves and the floor leaves of the cell tree (docs/modio_spec.md 13.2; TASK-107).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TreeFloorTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float TOLERANCE = 0.0001f;

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Solid

        [Test]
        public void Solid_OfALeafWithItsMiddleInABox_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } }, across: 2);
            Assert.That(tree.Boxes, Is.EqualTo(1));
            Assert.That(tree.Nodes, Is.EqualTo(0));
            Assert.That(tree.Solid(leaf: tree.Find(x: 0.5f, y: 0.5f, z: 0.5f)), Is.True);
            Assert.That(tree.Solid(leaf: tree.Find(x: 1.5f, y: 0.5f, z: 0.5f)), Is.False);
        }

        [Test]
        public void Solid_OfALeafThatIsNotOne_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.Solid(leaf: 0), Is.False);
            Assert.That(tree.Solid(leaf: -1), Is.False);
            Assert.That(tree.Solid(leaf: 73), Is.False);
        }

        [Test]
        public void Solid_OfTheLeavesOfACut_FollowsTheBox() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            foreach (int leaf in new int[] { 1, 2, 5, 6 }) {
                Assert.That(tree.Solid(leaf: leaf), Is.True);
            }
            foreach (int leaf in new int[] { 3, 4, 7, 8 }) {
                Assert.That(tree.Solid(leaf: leaf), Is.False);
            }
        }

        [Test]
        public void Solid_OfQuarterLeaves_FollowsTheBox() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } });
            Assert.That(tree.Solid(leaf: 9), Is.True);
            Assert.That(tree.Solid(leaf: 11), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Floor

        [Test]
        public void Floor_OnABigTop_IsTrueOverIt() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 2f, 3f, 1f, 4f } }, across: 4, up: 2, ahead: 4);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            Assert.That(tree.Floor(leaf: leaf), Is.True);
            Assert.That(tree.Stand(leaf: leaf, x: out float x, z: out float z), Is.True);
            Assert.That(x, Is.EqualTo(1.5f).Within(TOLERANCE));
            Assert.That(z, Is.EqualTo(1.5f).Within(TOLERANCE));
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f)), Is.True);
            Assert.That(tree.Floor(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 3.5f)), Is.True);
            Assert.That(tree.Floor(leaf: tree.Find(x: 3.5f, y: 1.5f, z: 1.5f)), Is.False);
            Assert.That(tree.Floor(leaf: tree.Find(x: 1.5f, y: 0.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void Floor_AtTheEdgeOfATopOfHalf_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.25f, 0f, 0.5f, 0.5f, 0.5f, 1f } });
            int leaf = tree.Find(x: 0.25f, y: 0.75f, z: 0.25f);
            Assert.That(tree.Stand(leaf: leaf, x: out float x, z: out float z), Is.True);
            Assert.That(x, Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(z, Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.75f, y: 0.75f, z: 0.25f)), Is.False);
        }

        [Test]
        public void Floor_OfATopLessThanHalfAcross_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.125f, 0f, 0.5f, 0.25f, 0.5f, 1f } });
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.1f, y: 0.75f, z: 0.25f)), Is.False);
        }

        [Test]
        public void Floor_OfQuarterLeaves_NeedsTheInsetToo() {
            var tree = QuarterTree();
            foreach (float[] point in new float[][] { new float[] { 0.375f, 0.375f }, new float[] { 0.625f, 0.375f }, new float[] { 0.375f, 0.625f }, new float[] { 0.625f, 0.625f } }) {
                Assert.That(tree.Floor(leaf: tree.Find(x: point[0], y: 0.3f, z: point[1])), Is.True);
            }
            foreach (float[] point in new float[][] { new float[] { 0.125f, 0.375f }, new float[] { 0.875f, 0.375f }, new float[] { 0.375f, 0.125f }, new float[] { 0.375f, 0.875f }, new float[] { 0.125f, 0.125f } }) {
                Assert.That(tree.Floor(leaf: tree.Find(x: point[0], y: 0.3f, z: point[1])), Is.False);
            }
            Assert.That(tree.Stand(leaf: tree.Find(x: 0.375f, y: 0.3f, z: 0.375f), x: out float x, z: out float z), Is.True);
            Assert.That(x, Is.EqualTo(0.375f).Within(TOLERANCE));
            Assert.That(z, Is.EqualTo(0.375f).Within(TOLERANCE));
        }

        [Test]
        public void Floor_OverTheJoinOfTwoBoxesWithOneTop_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.125f, 0f, 0.5f, 0.25f, 0.5f, 1f }, { 0.625f, 0f, 0.5f, 0.75f, 0.5f, 1f } });
            // The leaves over the top are cut to the edge of each box (13.38.10): the leaf over the join is a leaf of 0.25 m.
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.3f, y: 0.55f, z: 0.3f)), Is.True);
        }

        [Test]
        public void Floor_OverAGapBetweenTwoBoxes_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.125f, 0f, 0.5f, 0.25f, 0.5f, 1f }, { 0.75f, 0f, 0.5f, 0.5f, 0.5f, 1f } });
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.25f, y: 0.75f, z: 0.25f)), Is.False);
        }

        [Test]
        public void Floor_WithTheTopNotAtTheFeet_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } }, up: 3);
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.5f, y: 2.5f, z: 0.5f)), Is.False);
        }

        [Test]
        public void Floor_WithTheTopWithinSnap_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1.02f, 1f } }, up: 2);
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f)), Is.True);
        }

        [Test]
        public void Floor_WithABoxInTheWayOfTheBody_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f }, { 0.5f, 1.5f, 0.5f, 1f, 0.5f, 1f } }, up: 2);
            int leaf = tree.Find(x: 0.25f, y: 1.25f, z: 0.25f);
            Assert.That(tree.Solid(leaf: leaf), Is.False);
            Assert.That(tree.Floor(leaf: leaf), Is.False);
        }

        [Test]
        public void Floor_WithRoomForTheBody_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f }, { 0.5f, 1.8f, 0.5f, 1f, 0.2f, 1f } }, up: 2);
            int leaf = tree.Find(x: 0.25f, y: 1.25f, z: 0.25f);
            Assert.That(tree.Stand(leaf: leaf, x: out float x, z: out float z), Is.True);
            Assert.That(x, Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(z, Is.EqualTo(0.25f).Within(TOLERANCE));
        }

        [Test]
        public void Floor_OfALeafThatIsNotOne_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.Floor(leaf: 0), Is.False);
            Assert.That(tree.Floor(leaf: -1), Is.False);
            Assert.That(tree.Floor(leaf: 73), Is.False);
        }

        [Test]
        public void Floor_OverTheJoinOfTheTwoPlatformsOfLevel3_IsTrue() {
            var tree = DeskTree(number: 3);
            int leaf = tree.Find(x: -0.3f, y: 2.55f, z: 16.25f);
            // The leaves over the top are cut to the edge of each box (13.38.10): the leaf over the meet is a leaf of 0.25 m.
            Assert.That(tree.Size(leaf: leaf), Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(tree.LowAcross(leaf: leaf), Is.EqualTo(-0.5f).Within(TOLERANCE));
            Assert.That(tree.LowUp(leaf: leaf), Is.EqualTo(2.5f).Within(TOLERANCE));
            Assert.That(tree.Stand(leaf: leaf, x: out float x, z: out float z), Is.True);
            Assert.That(x, Is.EqualTo(-0.375f).Within(TOLERANCE));
            Assert.That(z, Is.EqualTo(16.375f).Within(TOLERANCE));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Learn

        [Test]
        public void Learn_ABoxAfterTheStart_IsKept() {
            var tree = Make(boxes: new float[0, 6], up: 2);
            Assert.That(tree.Boxes, Is.EqualTo(0));
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f)), Is.False);
            Assert.That(tree.Learn(box: new float[] { 0.5f, 0f, 0.5f, 1f, 1f, 1f }), Is.EqualTo(0));
            Assert.That(tree.Boxes, Is.EqualTo(1));
            Assert.That(tree.Solid(leaf: tree.Find(x: 0.5f, y: 0.5f, z: 0.5f)), Is.True);
            Assert.That(tree.Floor(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f)), Is.True);
        }

        [Test]
        public void Learn_WithNoRoomForTheBox_StopsAndIsFull() {
            var tree = Make(boxes: new float[0, 6], up: 2);
            var box = new float[] { 0.5f, 0f, 0.5f, 1f, 1f, 1f };
            for (int n = 0; n < Tree.LEARN_ROOM; n++) {
                tree.Learn(box: box);
            }
            Assert.That(tree.Boxes, Is.EqualTo(Tree.LEARN_ROOM));
            Assert.That(tree.Full, Is.False);
            Assert.That(tree.Learn(box: box), Is.EqualTo(0));
            Assert.That(tree.Full, Is.True);
            Assert.That(tree.Boxes, Is.EqualTo(Tree.LEARN_ROOM));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void Solid_AndFloor_ManyCalls_MakeNoGarbage() {
            var tree = QuarterTree();
            int leaf = tree.Find(x: 0.375f, y: 0.3f, z: 0.375f);
            tree.Solid(leaf: leaf);
            tree.Stand(leaf: leaf, x: out _, z: out _);
            tree.Floor(leaf: leaf);
            long before = System.GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                tree.Solid(leaf: leaf);
                tree.Stand(leaf: leaf, x: out _, z: out _);
                tree.Floor(leaf: leaf);
            }
            Assert.That(System.GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A tree over the roots from 0 to the sizes given, with a pool.</summary>
        static Tree Make(float[,] boxes, int across = 1, int up = 1, int ahead = 1) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>The tree with a top of 0.25 over one cell: its quarter leaves are on the top.</summary>
        static Tree QuarterTree() {
            return Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } });
        }

        /// <summary>The tree of a desk level, with the range as in the test of the pool.</summary>
        static Tree DeskTree(int number) {
            float[,] boxes = DeskLevel.Of(number: number).Boxes;
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = System.Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = System.Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = System.Math.Min(low_up, boxes[at, 1]);
                high_up = System.Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = System.Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = System.Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            return new Tree(
                boxes: boxes,
                low_across: (int)System.Math.Floor(low_across), high_across: (int)System.Math.Ceiling(high_across),
                low_up: (int)System.Math.Floor(low_up), high_up: (int)System.Math.Ceiling(high_up),
                low_ahead: (int)System.Math.Floor(low_ahead), high_ahead: (int)System.Math.Ceiling(high_ahead),
                most_nodes: POOL);
        }
    }
}
