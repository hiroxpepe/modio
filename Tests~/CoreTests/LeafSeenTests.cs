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
    /// The flags of what is seen, kept for each leaf (docs/modio_spec.md 13.5; TASK-111).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafSeenTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Flags

        [Test]
        public void IsSeen_OfANewLeaf_IsFalse() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void Mark_MakesTheLeafSeen_AndNoOther() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            seen.Mark(leaf: leaf);
            Assert.That(seen.IsSeen(leaf: leaf), Is.True);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void IsSeen_OnTheChildrenOfAMarkedLeaf_AfterALearnThatCutsIt_IsTrue() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            int leaf = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            seen.Mark(leaf: leaf);
            tree.Learn(box: new float[] { 2.75f, 1f, 1.75f, 0.5f, 1f, 0.5f });
            int child = tree.Find(x: 2.1f, y: 1.1f, z: 1.1f);
            Assert.That(child, Is.Not.EqualTo(leaf));
            Assert.That(seen.IsSeen(leaf: child), Is.True);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void IsSeen_OnAChildOfAChild_WhenOnlyTheChildAboveItWasMarked_IsTrue() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 2.625f, 1f, 1.625f, 0.25f, 1f, 0.25f } });
            var seen = new LeafSeen(tree: tree);
            int deep = tree.Find(x: 2.6f, y: 1.1f, z: 1.6f);
            Assert.That(seen.IsSeen(leaf: deep), Is.False);
            seen.Mark(leaf: tree.Parent(leaf: deep));
            Assert.That(seen.IsSeen(leaf: deep), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // View

        [Test]
        public void MarkView_OfALeafNotSeen_IsNotInView() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            seen.MarkView(leaf: leaf);
            Assert.That(seen.IsInView(leaf: leaf), Is.False);
        }

        [Test]
        public void MarkView_OfASeenLeaf_IsInViewUntilTheViewIsCleared() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            seen.Mark(leaf: leaf);
            seen.MarkView(leaf: leaf);
            Assert.That(seen.IsInView(leaf: leaf), Is.True);
            seen.ClearView();
            Assert.That(seen.IsInView(leaf: leaf), Is.False);
            Assert.That(seen.IsSeen(leaf: leaf), Is.True);
        }

        [Test]
        public void MarkAndView_ManyCalls_MakeNoGarbage() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            int leaf = tree.Find(x: 1.5f, y: 1.5f, z: 1.5f);
            seen.Mark(leaf: leaf);
            seen.MarkView(leaf: leaf);
            seen.ClearView();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 20; n++) {
                seen.Mark(leaf: leaf);
                seen.MarkView(leaf: leaf);
                seen.IsSeen(leaf: leaf);
                seen.IsInView(leaf: leaf);
                seen.ClearView();
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes, over the range from 0, 3 across, 3 up and 3 ahead.</summary>
        static CellTree Make(float[,] boxes) {
            return new CellTree(boxes: boxes, low_across: 0, high_across: 3, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
        }
    }
}
