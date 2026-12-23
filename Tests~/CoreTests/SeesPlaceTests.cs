// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A thing is found only when its middle is seen: not with something in the way (docs/modio_spec.md 13.60 rules 8 to 10; TASK-155).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SeesPlaceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The height of the eye over the floor, and of the middle of the thing.</summary>
        const float EYE = 1.6f, MIDDLE = 0.625f;

        /// <summary>A floor, 10 m across and 20 m ahead, with its top at 0.</summary>
        static readonly float[] FLOOR = { 0f, -0.5f, 10f, 10f, 0.5f, 20f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("13.60.3 row 1: in the open, in reach and in the cone")]
        public void SeesPlace_InTheOpen_IsTrue() {
            Assert.That(sees(blocks: new float[0][]), Is.True);
        }

        [Test, Description("13.60.3 row 2: a block before the thing hides it, though the air over the thing is in the open")]
        public void SeesPlace_BehindABlock_IsFalse_ThoughTheAirOverItIsSeen() {
            float[] block = { 0f, 0f, 14f, 1f, 1f, 1f };
            Assert.That(sees(blocks: new[] { block }), Is.False);
            Assert.That(sees(blocks: new[] { block }, up: 2f), Is.True, "the air over it");
        }

        [Test, Description("13.60.3 row 2: a wall, a floor over the way, and a block to the side of the line")]
        public void SeesPlace_BehindAWall_IsFalse_AndBesideABlock_IsTrue() {
            Assert.That(sees(blocks: new[] { new float[] { 0f, 0f, 8f, 10f, 3f, 0.5f } }), Is.False, "a wall");
            Assert.That(sees(blocks: new[] { new float[] { 1.2f, 0f, 14f, 1f, 1f, 1f } }), Is.True, "a block at the side");
            Assert.That(sees(blocks: new[] { new float[] { 0f, 1.7f, 8f, 10f, 0.5f, 6f } }), Is.True, "a floor over the line");
        }

        [Test, Description("13.60 rule 8: the middle is hidden and a side of the thing (0.25 m from it) is in the open")]
        public void SeesPlace_OnlyASideInTheOpen_IsFalse() {
            float[] block = { -0.4f, 0f, 14.3f, 1f, 1f, 1f };
            Assert.That(sees(blocks: new[] { block }), Is.False);
            Assert.That(sees(blocks: new[] { block }, x: 0.25f), Is.True, "the side alone");
        }

        [Test, Description("13.60.3 rows 3 and 4: behind the back, and past the reach")]
        public void SeesPlace_OutOfTheConeOrTheReach_IsFalse() {
            Assert.That(sees(blocks: new float[0][], heading: 180f), Is.False);
            Assert.That(sees(blocks: new float[0][], reach: 14f), Is.False);
            Assert.That(sees(blocks: new float[0][], reach: 15.1f), Is.True);
        }

        [Test, Description("13.60.6 rows 4 and 5: a line along the side of a box is not hidden, and a thing in a box is")]
        public void SeesPlace_AlongASide_IsTrue_AndInABox_IsFalse() {
            Assert.That(sees(blocks: new[] { new float[] { 0.5f, 0f, 10f, 1f, 3f, 2f } }), Is.True, "along the side");
            Assert.That(sees(blocks: new[] { new float[] { 0f, 0f, 15.5f, 2f, 2f, 1f } }), Is.False, "in the box");
        }

        [Test, Description("13.60 rule 8: from a high floor over the edge the thing on the low floor is hidden by the floor under the eye")]
        public void SeesPlace_UnderTheEdgeOfTheFloorOfTheEye_IsFalse() {
            float[] high = { 0f, 0f, 5f, 10f, 3f, 9f };
            Known know = GuideMindTests.Make(boxes: NextMoveTests.Rig.Of(boxes: new[] { FLOOR, high }));
            Assert.That(know.SeesPlace(eye_x: 0f, eye_y: 3f + EYE, eye_z: 6f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 80f, x: 0f, y: MIDDLE, z: 10.5f), Is.False);
            Assert.That(know.SeesPlace(eye_x: 0f, eye_y: 3f + EYE, eye_z: 9.4f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 80f, x: 0f, y: MIDDLE, z: 10.5f), Is.True, "from the edge");
        }

        [Test, Description("13.60.6 row 4: a line that meets only the edge of a box, at one point, is not hidden")]
        public void SeesPlace_PastTheEdgeOfABox_IsTrue() {
            Known know = GuideMindTests.Make(boxes: NextMoveTests.Rig.Of(boxes: new[] { FLOOR, new float[] { 1.5f, 0f, 1f, 1f, 3f, 1f } }));
            Assert.That(know.SeesPlace(eye_x: 0f, eye_y: EYE, eye_z: 0.5f, heading_degrees: 45f, reach: 30f, half_yaw: 90f, half_pitch: 45f, x: 2f, y: EYE, z: 2.5f), Is.True);
            Assert.That(know.SeesPlace(eye_x: 0f, eye_y: EYE, eye_z: 0.5f, heading_degrees: 45f, reach: 30f, half_yaw: 90f, half_pitch: 45f, x: 2f, y: EYE, z: 2.4f), Is.False, "a little in it");
        }

        [Test, Description("13.60 rule 12: 1000 looks make no garbage")]
        public void SeesPlace_ManyCalls_MakeNoGarbage() {
            Known know = GuideMindTests.Make(boxes: NextMoveTests.Rig.Of(boxes: new[] { FLOOR, new float[] { 0f, 0f, 14f, 1f, 1f, 1f } }));
            bool found = false;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                found |= know.SeesPlace(eye_x: 0f, eye_y: EYE, eye_z: 0.5f + (n * 0.001f), heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f, x: 0f, y: MIDDLE, z: 15.5f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(found, Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when an eye at (0, EYE, 0.5) sees the place at 15.5 ahead, over the floor with the blocks.</summary>
        static bool sees(float[][] blocks, float x = 0f, float up = MIDDLE, float heading = 0f, float reach = 30f) {
            var all = new float[blocks.Length + 1][];
            all[0] = FLOOR;
            blocks.CopyTo(all, 1);
            Known know = GuideMindTests.Make(boxes: NextMoveTests.Rig.Of(boxes: all));
            return know.SeesPlace(eye_x: 0f, eye_y: EYE, eye_z: 0.5f, heading_degrees: heading, reach: reach, half_yaw: 90f, half_pitch: 45f, x: x, y: up, z: 15.5f);
        }
    }
}
