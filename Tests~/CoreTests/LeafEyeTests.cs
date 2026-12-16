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
    /// The eye over the leaves: the cone, the line of sight, what is marked and what is in view (docs/modio_spec.md 13.5; TASK-111).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafEyeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Contains

        [Test]
        public void Contains_AheadWithinReach_IsTrue() {
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 0f, y: 0f, z: 3f), Is.True);
        }

        [Test]
        public void Contains_OutOfReachOrOutOfTheYawOrBehind_IsFalse() {
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 0f, y: 0f, z: 6f), Is.False);
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 3f, y: 0f, z: 0.5f), Is.False);
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 0f, y: 0f, z: -3f), Is.False);
        }

        [Test]
        public void Contains_UnderTheEye_IsTrueOnlyWhenTheEyeLooksDown() {
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 0f, y: -3f, z: 1f), Is.False);
            Assert.That(LeafEye.Contains(eye_x: 0f, eye_y: 0f, eye_z: 0f, heading_degrees: 0f, reach: 5f, half_yaw: 45f, half_pitch: 30f,  x: 0f, y: -3f, z: 1f, look_down: true), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Sees and Mark

        [Test]
        public void Mark_AheadInTheOpen_MarksTheLeaf() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            var eye = new LeafEye(truth: tree, seen: seen);
            eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 2.5f)), Is.True);
        }

        [Test]
        public void Mark_BehindTheEye_DoesNotMarkTheLeaf() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            var eye = new LeafEye(truth: tree, seen: seen);
            eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 1.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 0.5f)), Is.False);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 2.5f)), Is.True);
        }

        [Test]
        public void Mark_WithAWallBetween_MarksTheWallButNotTheLeafBehindIt() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 1.5f, 1f, 1.75f, 3f, 2f, 0.5f } });
            var seen = new LeafSeen(tree: tree);
            var eye = new LeafEye(truth: tree, seen: seen);
            Assert.That(eye.Sees(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, leaf: tree.Find(x: 1.5f, y: 1.5f, z: 2.5f)), Is.False);
            eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 2.5f)), Is.False);
            Assert.That(seen.IsSeen(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // View

        [Test]
        public void View_MarksOnlyTheSeenLeavesThatTheEyeSeesNow() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            var eye = new LeafEye(truth: tree, seen: seen);
            int ahead = tree.Find(x: 1.5f, y: 1.5f, z: 2.5f);
            eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            eye.View(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 180f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            Assert.That(seen.IsSeen(leaf: ahead), Is.True);
            Assert.That(seen.IsInView(leaf: ahead), Is.False);
            eye.View(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            Assert.That(seen.IsInView(leaf: ahead), Is.True);
        }

        [Test]
        public void MarkAndView_ManyCalls_MakeNoGarbage() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } });
            var seen = new LeafSeen(tree: tree);
            var eye = new LeafEye(truth: tree, seen: seen);
            eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            eye.View(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: 0f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 20; n++) {
                eye.Mark(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: n * 10f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
                eye.View(eye_x: 1.5f, eye_y: 1.8f, eye_z: 0.5f, heading_degrees: n * 10f, reach: 4f, half_yaw: 45f, half_pitch: 30f);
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
