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
    /// The corners of a panel on the side face of a wall (docs/modio_spec.md 11.7.17; TASK-104).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WallFaceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float HALF = 0.3f, LIFT = 0.03f, TOLERANCE = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("From the low across side the panel is on the plane under i")]
        public void Corners_FromTheLowAcrossSide_IsOnThePlaneUnderI() {
            assertCorners(i: 2, k: 1, j: 0, from_i: 1, from_j: 0, expected: new[] { 1.97f, 1.2f, 0.2f, 1.97f, 1.2f, 0.8f, 1.97f, 1.8f, 0.8f, 1.97f, 1.8f, 0.2f });
        }

        [Test, Description("From the high across side the panel is on the plane over i")]
        public void Corners_FromTheHighAcrossSide_IsOnThePlaneOverI() {
            assertCorners(i: 2, k: 1, j: 0, from_i: 3, from_j: 0, expected: new[] { 3.03f, 1.2f, 0.2f, 3.03f, 1.2f, 0.8f, 3.03f, 1.8f, 0.8f, 3.03f, 1.8f, 0.2f });
        }

        [Test, Description("From the low ahead side the panel is on the plane under j")]
        public void Corners_FromTheLowAheadSide_IsOnThePlaneUnderJ() {
            assertCorners(i: 2, k: 1, j: 0, from_i: 2, from_j: -1, expected: new[] { 2.2f, 1.2f, -0.03f, 2.8f, 1.2f, -0.03f, 2.8f, 1.8f, -0.03f, 2.2f, 1.8f, -0.03f });
        }

        [Test, Description("From the high ahead side the panel is on the plane over j")]
        public void Corners_FromTheHighAheadSide_IsOnThePlaneOverJ() {
            assertCorners(i: 2, k: 1, j: 0, from_i: 2, from_j: 1, expected: new[] { 2.2f, 1.2f, 1.03f, 2.8f, 1.2f, 1.03f, 2.8f, 1.8f, 1.03f, 2.2f, 1.8f, 1.03f });
        }

        [Test, Description("From a corner cell there is no face, so all 12 are NaN")]
        public void Corners_FromACorner_IsAllNaN() {
            var corners = new float[12];
            WallFace.Corners(i: 2, k: 1, j: 0, from_i: 1, from_j: 1, half: HALF, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(float.IsNaN(corners[n]), Is.True, $"number {n}");
            }
        }

        [Test, Description("From the same cell there is no face, so all 12 are NaN")]
        public void Corners_FromTheSameCell_IsAllNaN() {
            var corners = new float[12];
            WallFace.Corners(i: 2, k: 1, j: 0, from_i: 2, from_j: 0, half: HALF, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(float.IsNaN(corners[n]), Is.True, $"number {n}");
            }
        }

        [Test, Description("A thousand calls make no garbage")]
        public void Corners_ManyCalls_MakeNoGarbage() {
            var corners = new float[12];
            WallFace.Corners(i: 2, k: 1, j: 0, from_i: 1, from_j: 0, half: HALF, lift: LIFT, corners: corners);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                WallFace.Corners(i: 2, k: 1, j: 0, from_i: 1, from_j: 0, half: HALF, lift: LIFT, corners: corners);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Makes the corners of a face and checks each of the 12 numbers.
        static void assertCorners(int i, int k, int j, int from_i, int from_j, float[] expected) {
            var corners = new float[12];
            WallFace.Corners(i: i, k: k, j: j, from_i: from_i, from_j: from_j, half: HALF, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(corners[n], Is.EqualTo(expected[n]).Within(TOLERANCE), $"number {n}");
            }
        }
    }
}
