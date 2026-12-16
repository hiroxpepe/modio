// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the NPC knows of the world, on the leaves (docs/modio_spec.md 13.5; TASK-111b-2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafKnownTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>A floor, 6 m across, 1 m high and 40 m ahead.</summary>
        static readonly float[,] LONG = { { 0f, 0f, 20f, 6f, 1f, 40f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What is known

        [Test]
        public void New_HoldsNoBox() {
            LeafKnown know = Make(boxes: LONG);
            Assert.That(know.BoxCount, Is.EqualTo(0));
            Assert.That(know.Known.Solid(leaf: know.Known.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.False);
            Assert.That(know.Truth.Solid(leaf: know.Truth.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.True);
        }

        [Test]
        public void Look_AtABox_PutsItInTheKnownTree() {
            LeafKnown know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 1f, heading_degrees: 0f, reach: 20f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.BoxCount, Is.EqualTo(1));
            Assert.That(know.Known.Solid(leaf: know.Known.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.True);
        }

        [Test]
        public void Look_AtALongBox_PutsOnlyTheSpanThatWasSeen() {
            LeafKnown know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 1f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.Known.Solid(leaf: know.Known.Find(x: 0.5f, y: 0.5f, z: 4.5f)), Is.True);
            Assert.That(know.Known.Solid(leaf: know.Known.Find(x: 0.5f, y: 0.5f, z: 30.5f)), Is.False);
        }

        [Test]
        public void Look_AtABoxBehindTheEye_PutsNothing() {
            LeafKnown know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: -3f, heading_degrees: 180f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.BoxCount, Is.EqualTo(0));
            Assert.That(know.Known.Solid(leaf: know.Known.Find(x: 0.5f, y: 0.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void SeesColumn_AheadOfTheEye_IsTrue_AndBehindIt_IsFalse() {
            LeafKnown know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 10f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.SeesColumn(x: 0.5f, z: 15.5f), Is.True);
            Assert.That(know.SeesColumn(x: 0.5f, z: 5.5f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Makes the true tree with the boxes and the known tree with none, over the same range.</summary>
        static LeafKnown Make(float[,] boxes) {
            var truth = new CellTree(boxes: boxes, low_across: -4, high_across: 4, low_up: 0, high_up: 4, low_ahead: -4, high_ahead: 44, most_nodes: POOL);
            var known = new CellTree(boxes: new float[0, 6], low_across: -4, high_across: 4, low_up: 0, high_up: 4, low_ahead: -4, high_ahead: 44, most_nodes: POOL);
            return new LeafKnown(truth: truth, known: known, world: boxes, low_up: 0, high_up: 4);
        }
    }
}
