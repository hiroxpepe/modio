// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cell tree: a cell of 1 m cut by the faces of the boxes, down to 0.25 m, in a fixed pool
    /// (docs/modio_spec.md 13.1, 13.4 and 13.7; TASK-106).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellTreeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float TOLERANCE = 0.0001f;

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Roots

        [Test]
        public void Roots_WithNoBoxes_AreLeavesOfOneCell() {
            var tree = Make(boxes: new float[0, 6], across: 2, up: 1, ahead: 2);
            Assert.That(tree.Nodes, Is.EqualTo(0));
            Assert.That(tree.Leaves, Is.EqualTo(4));
            Assert.That(tree.OffFaces, Is.EqualTo(0));
            Assert.That(tree.Full, Is.False);
            Assert.That(tree.Find(x: 0.5f, y: 0.5f, z: 0.5f), Is.EqualTo(0));
            Assert.That(tree.Find(x: 0.5f, y: 0.5f, z: 1.5f), Is.EqualTo(73));
            int leaf = tree.Find(x: 1.5f, y: 0.5f, z: 1.5f);
            Assert.That(leaf, Is.EqualTo(219));
            Assert.That(tree.LowAcross(leaf: leaf), Is.EqualTo(1f).Within(TOLERANCE));
            Assert.That(tree.LowAhead(leaf: leaf), Is.EqualTo(1f).Within(TOLERANCE));
            Assert.That(tree.Size(leaf: leaf), Is.EqualTo(1f).Within(TOLERANCE));
        }

        [Test]
        public void Find_Outside_IsNoLeaf() {
            var tree = Make(boxes: new float[0, 6], across: 2, up: 1, ahead: 2);
            Assert.That(tree.Find(x: -0.1f, y: 0.5f, z: 0.5f), Is.EqualTo(CellTree.NO_LEAF));
            Assert.That(tree.Find(x: 2f, y: 0.5f, z: 0.5f), Is.EqualTo(CellTree.NO_LEAF));
            Assert.That(tree.Find(x: 0.5f, y: 1f, z: 0.5f), Is.EqualTo(CellTree.NO_LEAF));
            Assert.That(tree.Find(x: 0.5f, y: 0.5f, z: 2f), Is.EqualTo(CellTree.NO_LEAF));
            Assert.That(tree.Find(x: 0f, y: 0f, z: 0f), Is.EqualTo(0));
        }

        [Test]
        public void Find_WithANegativeRange_UsesTheRootNumber() {
            var tree = new CellTree(boxes: new float[0, 6], low_across: -2, high_across: 0, low_up: 0, high_up: 1, low_ahead: 0, high_ahead: 1, most_nodes: POOL);
            Assert.That(tree.Find(x: -1.5f, y: 0.5f, z: 0.5f), Is.EqualTo(0));
            int leaf = tree.Find(x: -0.5f, y: 0.5f, z: 0.5f);
            Assert.That(leaf, Is.EqualTo(73));
            Assert.That(tree.LowAcross(leaf: leaf), Is.EqualTo(-1f).Within(TOLERANCE));
        }

        [Test]
        public void Constructor_WithAnEmptyRange_Throws() {
            Assert.Throws<ArgumentException>(() => new CellTree(boxes: new float[0, 6], low_across: 1, high_across: 1, low_up: 0, high_up: 1, low_ahead: 0, high_ahead: 1, most_nodes: POOL));
            Assert.Throws<ArgumentException>(() => new CellTree(boxes: new float[0, 6], low_across: 0, high_across: 1, low_up: 0, high_up: 1, low_ahead: 0, high_ahead: 1, most_nodes: -1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Cuts

        [Test]
        public void Box_OnTheLines_CutsNothing() {
            var tree = Make(boxes: new float[,] { { 1f, 0f, 1f, 2f, 1f, 2f } }, across: 2, up: 1, ahead: 2);
            Assert.That(tree.Nodes, Is.EqualTo(0));
            Assert.That(tree.Leaves, Is.EqualTo(4));
        }

        [Test]
        public void Face_AtHalf_CutsTheRootOnce() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.Nodes, Is.EqualTo(9));
            Assert.That(tree.Leaves, Is.EqualTo(8));
            Assert.That(tree.Find(x: 0.25f, y: 0.25f, z: 0.25f), Is.EqualTo(1));
            Assert.That(tree.Size(leaf: 1), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(tree.Find(x: 0.75f, y: 0.25f, z: 0.25f), Is.EqualTo(2));
            Assert.That(tree.Find(x: 0.25f, y: 0.75f, z: 0.25f), Is.EqualTo(3));
            Assert.That(tree.Find(x: 0.25f, y: 0.25f, z: 0.75f), Is.EqualTo(5));
            Assert.That(tree.Find(x: 0.75f, y: 0.75f, z: 0.75f), Is.EqualTo(8));
            Assert.That(tree.LowAcross(leaf: 2), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(tree.LowUp(leaf: 3), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(tree.LowAhead(leaf: 5), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(tree.IsLeaf(leaf: 0), Is.False);
            for (int leaf = 1; leaf <= 8; leaf++) {
                Assert.That(tree.IsLeaf(leaf: leaf), Is.True);
            }
        }

        [Test]
        public void Face_AtQuarter_CutsTwice() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } });
            Assert.That(tree.Nodes, Is.EqualTo(41));
            Assert.That(tree.Leaves, Is.EqualTo(36));
            Assert.That(tree.Find(x: 0.1f, y: 0.1f, z: 0.1f), Is.EqualTo(9));
            Assert.That(tree.Size(leaf: 9), Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(tree.Find(x: 0.3f, y: 0.1f, z: 0.1f), Is.EqualTo(10));
            Assert.That(tree.Find(x: 0.1f, y: 0.3f, z: 0.1f), Is.EqualTo(11));
            Assert.That(tree.Find(x: 0.3f, y: 0.3f, z: 0.3f), Is.EqualTo(16));
            Assert.That(tree.Find(x: 0.6f, y: 0.1f, z: 0.1f), Is.EqualTo(17));
            Assert.That(tree.Find(x: 0.9f, y: 0.9f, z: 0.9f), Is.EqualTo(8));
            Assert.That(tree.Size(leaf: 8), Is.EqualTo(0.5f).Within(TOLERANCE));
            Assert.That(tree.LowAcross(leaf: 10), Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(tree.LowUp(leaf: 11), Is.EqualTo(0.25f).Within(TOLERANCE));
            Assert.That(tree.LowAcross(leaf: 17), Is.EqualTo(0.5f).Within(TOLERANCE));
        }

        [Test]
        public void Face_NearASide_IsTakenOnTheSide() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.52f, 1f } });
            Assert.That(tree.Nodes, Is.EqualTo(9));
            Assert.That(tree.Leaves, Is.EqualTo(8));
            Assert.That(tree.OffFaces, Is.EqualTo(0));
        }

        [Test]
        public void Face_OffTheSteps_CutsToAQuarterAndIsCounted() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.4f, 1f } });
            Assert.That(tree.Nodes, Is.EqualTo(41));
            Assert.That(tree.Leaves, Is.EqualTo(36));
            Assert.That(tree.OffFaces, Is.EqualTo(1));
        }

        [Test]
        public void Box_NotInTheLeaf_DoesNotCutIt() {
            var tree = Make(boxes: new float[,] { { 1.4f, 0f, 0.5f, 0.4f, 0.5f, 1f } }, across: 2);
            Assert.That(tree.Find(x: 0.5f, y: 0.5f, z: 0.5f), Is.EqualTo(0));
            Assert.That(tree.IsLeaf(leaf: 0), Is.True);
            Assert.That(tree.Size(leaf: 0), Is.EqualTo(1f).Within(TOLERANCE));
            int leaf = tree.Find(x: 1.1f, y: 0.1f, z: 0.1f);
            Assert.That(tree.Size(leaf: leaf), Is.EqualTo(0.25f).Within(TOLERANCE));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Learn

        [Test]
        public void Learn_ANewBox_CutsOnlyTheLeavesItCuts() {
            var tree = Make(boxes: new float[0, 6], across: 2);
            Assert.That(tree.Learn(box: new float[] { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f }), Is.EqualTo(1));
            Assert.That(tree.Nodes, Is.EqualTo(9));
            Assert.That(tree.Leaves, Is.EqualTo(9));
            Assert.That(tree.Learn(box: new float[] { 1.5f, 0f, 0.5f, 1f, 0.5f, 1f }), Is.EqualTo(1));
            Assert.That(tree.Nodes, Is.EqualTo(18));
            Assert.That(tree.Leaves, Is.EqualTo(16));
            Assert.That(tree.Find(x: 0.25f, y: 0.25f, z: 0.25f), Is.EqualTo(1));
            Assert.That(tree.Find(x: 1.25f, y: 0.25f, z: 0.25f), Is.EqualTo(74));
        }

        [Test]
        public void Learn_TheSameBoxAgain_ChangesNothing() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.Learn(box: new float[] { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f }), Is.EqualTo(0));
            Assert.That(tree.Nodes, Is.EqualTo(9));
        }

        [Test]
        public void Learn_ABoxThatCutsBelow_CutsTheLowerChildren() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.Learn(box: new float[] { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f }), Is.EqualTo(4));
            Assert.That(tree.Nodes, Is.EqualTo(41));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Pool

        [Test]
        public void Pool_WithNoRoom_StopsCutting() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } }, most_nodes: 9);
            Assert.That(tree.Full, Is.True);
            Assert.That(tree.Nodes, Is.EqualTo(9));
            Assert.That(tree.Leaves, Is.EqualTo(8));
        }

        [Test]
        public void Pool_WithRoomForPart_StopsAtTheLast() {
            var part = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } }, most_nodes: 40);
            Assert.That(part.Full, Is.True);
            Assert.That(part.Nodes, Is.EqualTo(33));
            Assert.That(part.Leaves, Is.EqualTo(29));
            var whole = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } }, most_nodes: 41);
            Assert.That(whole.Full, Is.False);
            Assert.That(whole.Nodes, Is.EqualTo(41));
        }

        [Test]
        public void IsLeaf_OfOtherNumbers_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f } });
            Assert.That(tree.IsLeaf(leaf: 9), Is.False);
            Assert.That(tree.IsLeaf(leaf: 73), Is.False);
            Assert.That(tree.IsLeaf(leaf: -1), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The desk levels

        [TestCase(1, 7070, 7903)]
        [TestCase(2, 7394, 10808)]
        [TestCase(3, 7483, 10570)]
        public void DeskLevels_FitThePool(int number, int nodes, int leaves) {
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
            var tree = new CellTree(
                boxes: boxes,
                low_across: (int)Math.Floor(low_across), high_across: (int)Math.Ceiling(high_across),
                low_up: (int)Math.Floor(low_up), high_up: (int)Math.Ceiling(high_up),
                low_ahead: (int)Math.Floor(low_ahead), high_ahead: (int)Math.Ceiling(high_ahead),
                most_nodes: POOL);
            Assert.That(tree.Full, Is.False);
            Assert.That(tree.Nodes, Is.EqualTo(nodes));
            Assert.That(tree.Leaves, Is.EqualTo(leaves));
            Assert.That(tree.OffFaces, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void Find_ManyCalls_MakeNoGarbage() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 0.25f, 1f } });
            tree.Find(x: 0.1f, y: 0.1f, z: 0.1f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                int leaf = tree.Find(x: 0.3f, y: 0.3f, z: 0.3f);
                tree.IsLeaf(leaf: leaf);
                tree.Size(leaf: leaf);
                tree.LowAcross(leaf: leaf);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test]
        public void Learn_OfABox_MakesNoGarbage() {
            var tree = Make(boxes: new float[0, 6], across: 2);
            var first = new float[] { 0.5f, 0f, 0.5f, 1f, 0.5f, 1f };
            var second = new float[] { 1.5f, 0f, 0.5f, 1f, 0.25f, 1f };
            tree.Learn(box: first);
            long before = GC.GetAllocatedBytesForCurrentThread();
            tree.Learn(box: second);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                tree.Learn(box: second);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A tree over the range of roots from 0 to the sizes given, with a pool.</summary>
        static CellTree Make(float[,] boxes, int across = 1, int up = 1, int ahead = 1, int most_nodes = POOL) {
            return new CellTree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: most_nodes);
        }
    }
}
