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
    /// The leaves of a root cell, and the cell above a leaf (docs/modio_spec.md 13.5; TASK-111).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellTreeLeavesInTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // LeavesIn

        [Test]
        public void LeavesIn_OfACellNotCut_GivesOne() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var leaves = new int[CellTree.LEAVES_IN_ROOT];
            Assert.That(tree.LeavesIn(across: 1, up: 1, ahead: 1, leaves: leaves), Is.EqualTo(1));
            Assert.That(leaves[0], Is.EqualTo(tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)));
        }

        [Test]
        public void LeavesIn_OfACellCutOnce_GivesTheEightLeaves() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 2.75f, 1f, 1.75f, 0.5f, 1f, 0.5f } });
            var leaves = new int[CellTree.LEAVES_IN_ROOT];
            Assert.That(tree.LeavesIn(across: 2, up: 1, ahead: 1, leaves: leaves), Is.EqualTo(8));
            for (int at = 0; at < 8; at++) {
                Assert.That(tree.IsLeaf(leaf: leaves[at]), Is.True);
            }
            Assert.That(Array.IndexOf(leaves, tree.Find(x: 2.1f, y: 1.1f, z: 1.1f)), Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void LeavesIn_OfACellOutOfTheRange_GivesZero() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var leaves = new int[CellTree.LEAVES_IN_ROOT];
            Assert.That(tree.LeavesIn(across: 5, up: 0, ahead: 0, leaves: leaves), Is.EqualTo(0));
            Assert.That(tree.LeavesIn(across: 0, up: -1, ahead: 0, leaves: leaves), Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Parent

        [Test]
        public void Parent_OfAChildOfARoot_IsTheRoot() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            Assert.That(tree.Parent(leaf: (4 * CellTree.NODES_PER_ROOT) + 3), Is.EqualTo(4 * CellTree.NODES_PER_ROOT));
        }

        [Test]
        public void Parent_OfAChildOfAChild_IsTheChild() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            int root = 4 * CellTree.NODES_PER_ROOT;
            Assert.That(tree.Parent(leaf: root + 9 + (8 * 2) + 5), Is.EqualTo(root + 1 + 2));
        }

        [Test]
        public void Parent_OfARoot_IsNoLeaf() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            Assert.That(tree.Parent(leaf: 4 * CellTree.NODES_PER_ROOT), Is.EqualTo(CellTree.NO_LEAF));
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes, over the range from 0, 3 across, 3 up and 3 ahead.</summary>
        static CellTree Make(float[,] boxes) {
            return new CellTree(boxes: boxes, low_across: 0, high_across: 3, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
        }
    }
}
