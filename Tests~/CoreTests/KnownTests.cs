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
    /// What the NPC knows of the world, on the leaves (docs/modio_spec.md 13.5; TASK-111b-2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class KnownTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>A floor, 6 m across, 1 m high and 40 m ahead.</summary>
        static readonly float[,] LONG = { { 0f, 0f, 20f, 6f, 1f, 40f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What is known

        [Test]
        public void New_HoldsNoBox() {
            Known know = Make(boxes: LONG);
            Assert.That(know.BoxCount, Is.EqualTo(0));
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.False);
            Assert.That(know.Truth.Solid(leaf: know.Truth.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.True);
        }

        [Test]
        public void Look_AtABox_PutsItInTheKnownTree() {
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 1f, heading_degrees: 0f, reach: 20f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.BoxCount, Is.EqualTo(1));
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 5.5f)), Is.True);
        }

        [Test]
        public void Look_AtALongBox_PutsOnlyTheSpanThatWasSeen() {
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 1f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 4.5f)), Is.True);
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 30.5f)), Is.False);
        }

        [Test]
        public void Look_AtABoxBehindTheEye_PutsNothing() {
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: -3f, heading_degrees: 180f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.BoxCount, Is.EqualTo(0));
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 1.5f)), Is.False);
        }

        [Test]
        public void Look_AtAFloorBehindAWall_PutsTheWallAndNotTheFloor() {
            float[,] boxes = { { 0f, 0f, 6f, 8f, 4f, 1f }, { 0f, 0f, 18f, 4f, 1f, 20f } };
            Known know = Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 1.5f, z: 5.75f)), Is.True);
            Assert.That(know.Map.Solid(leaf: know.Map.Find(x: 0.5f, y: 0.5f, z: 18.5f)), Is.False);
        }

        [Test]
        public void Look_AtABoxFarUnderTheEye_PutsNothing_AndWithTheLookDown_PutsIt() {
            float[,] boxes = { { 0f, 0f, 3f, 2f, 1f, 2f } };
            Known know = Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 3.9f, eye_z: 2.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.BoxCount, Is.EqualTo(0));
            know.Look(eye_x: 0.5f, eye_y: 3.9f, eye_z: 2.5f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            Assert.That(know.BoxCount, Is.EqualTo(1));
        }

        [Test]
        public void SeesColumn_AheadOfTheEye_IsTrue_AndBehindIt_IsFalse() {
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0f, eye_y: 2.6f, eye_z: 10f, heading_degrees: 0f, reach: 8f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.SeesColumn(x: 0.5f, z: 15.5f), Is.True);
            Assert.That(know.SeesColumn(x: 0.5f, z: 5.5f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Makes the true tree with the boxes and the known tree with none, over the same range.</summary>
        static Known Make(float[,] boxes) {
            var truth = new Tree(boxes: boxes, low_across: -4, high_across: 4, low_up: 0, high_up: 4, low_ahead: -4, high_ahead: 44, most_nodes: POOL);
            var known = new Tree(boxes: new float[0, 6], low_across: -4, high_across: 4, low_up: 0, high_up: 4, low_ahead: -4, high_ahead: 44, most_nodes: POOL);
            return new Known(truth: truth, known: known, world: boxes, low_up: 0, high_up: 4);
        }
    }
}
