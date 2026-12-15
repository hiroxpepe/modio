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
    /// The real face of a wall cell, for the panels on the side of a wall (docs/modio_spec.md 11.7.17, row 9; TASK-104).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellFaceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float HALF = 0.3f, MARGIN = 0.05f, TOLERANCE = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("From the low across side the plane is the low side of the box, not the edge of the cell")]
        public void Face_FromTheLowAcrossSide_IsTheLowSideOfTheBox() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: -2, k: 0, j: 2, from_i: -3, from_j: 2, half: HALF, margin: MARGIN, plane: out float plane, low_along: out float low_along, high_along: out float high_along, low_up: out float low_up, high_up: out float high_up), Is.True);
            assertFace(plane, low_along, high_along, low_up, high_up, -1.5f, 2.2f, 2.8f, 0.05f, 0.95f);
        }

        [Test, Description("From the high across side the plane is the high side of the box")]
        public void Face_FromTheHighAcrossSide_IsTheHighSideOfTheBox() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: -1, k: 0, j: 2, from_i: 0, from_j: 2, half: HALF, margin: MARGIN, plane: out float plane, low_along: out float low_along, high_along: out float high_along, low_up: out float low_up, high_up: out float high_up), Is.True);
            assertFace(plane, low_along, high_along, low_up, high_up, -0.5f, 2.2f, 2.8f, 0.05f, 0.95f);
        }

        [Test, Description("From the low ahead side the panel is cut to the side of the box")]
        public void Face_FromTheLowAheadSide_IsCutToTheBox() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: -2, k: 0, j: 2, from_i: -2, from_j: 1, half: HALF, margin: MARGIN, plane: out float plane, low_along: out float low_along, high_along: out float high_along, low_up: out float low_up, high_up: out float high_up), Is.True);
            assertFace(plane, low_along, high_along, low_up, high_up, 2.0f, -1.5f, -1.2f, 0.05f, 0.95f);
        }

        [Test, Description("From the high ahead side the plane is the high side of the box, cut at the high side")]
        public void Face_FromTheHighAheadSide_IsTheHighSideOfTheBox() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: -1, k: 0, j: 2, from_i: -1, from_j: 3, half: HALF, margin: MARGIN, plane: out float plane, low_along: out float low_along, high_along: out float high_along, low_up: out float low_up, high_up: out float high_up), Is.True);
            assertFace(plane, low_along, high_along, low_up, high_up, 3.0f, -0.8f, -0.5f, 0.05f, 0.95f);
        }

        [Test, Description("On a box that goes from 0.25 to 1.25 the panel starts at the bottom of the box, and the cell over it that the box covers by 0.25 has no face")]
        public void Face_OnABoxWithATopOver1_UsesTheTopOfTheBox() {
            var map = new CellMap(boxes: new float[,] { { 0.5f, 0.25f, 0.5f, 1f, 1f, 1f } });
            Assert.That(map.Face(i: 0, k: 0, j: 0, from_i: -1, from_j: 0, half: HALF, margin: MARGIN, plane: out float plane, low_along: out _, high_along: out _, low_up: out float low_up, high_up: out float high_up), Is.True);
            Assert.That(plane, Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(low_up, Is.EqualTo(0.3f).Within(TOLERANCE));
            Assert.That(high_up, Is.EqualTo(0.95f).Within(TOLERANCE));
            Assert.That(map.Face(i: 0, k: 1, j: 0, from_i: -1, from_j: 0, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _), Is.False);
        }

        [Test, Description("From a corner cell and from the same cell there is no face")]
        public void Face_FromACellThatIsNotNext_IsFalse() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: -2, k: 0, j: 2, from_i: -3, from_j: 1, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _), Is.False);
            Assert.That(map.Face(i: -2, k: 0, j: 2, from_i: -2, from_j: 2, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _), Is.False);
        }

        [Test, Description("A cell that is not solid has no face")]
        public void Face_OfACellThatIsNotSolid_IsFalse() {
            var map = blockOfOneMetre();
            Assert.That(map.Face(i: 5, k: 0, j: 5, from_i: 4, from_j: 5, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _), Is.False);
        }

        [Test, Description("A thousand calls make no garbage")]
        public void Face_ManyCalls_MakeNoGarbage() {
            var map = blockOfOneMetre();
            map.Face(i: -2, k: 0, j: 2, from_i: -3, from_j: 2, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                map.Face(i: -2, k: 0, j: 2, from_i: -3, from_j: 2, half: HALF, margin: MARGIN, plane: out _, low_along: out _, high_along: out _, low_up: out _, high_up: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The block of 1 m of Level_1: the sides are at -1.5 and -0.5 across, 2.0 and 3.0 ahead.
        static CellMap blockOfOneMetre() {
            return new CellMap(boxes: new float[,] { { -1f, 0f, 2.5f, 1f, 1f, 1f } });
        }

        // Checks the five numbers of a face.
        static void assertFace(float plane, float low_along, float high_along, float low_up, float high_up, float expected_plane, float expected_low_along, float expected_high_along, float expected_low_up, float expected_high_up) {
            Assert.That(plane, Is.EqualTo(expected_plane).Within(TOLERANCE), "plane");
            Assert.That(low_along, Is.EqualTo(expected_low_along).Within(TOLERANCE), "low_along");
            Assert.That(high_along, Is.EqualTo(expected_high_along).Within(TOLERANCE), "high_along");
            Assert.That(low_up, Is.EqualTo(expected_low_up).Within(TOLERANCE), "low_up");
            Assert.That(high_up, Is.EqualTo(expected_high_up).Within(TOLERANCE), "high_up");
        }
    }
}
