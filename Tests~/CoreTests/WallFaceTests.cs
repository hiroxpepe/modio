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

        const float LIFT = 0.03f, TOLERANCE = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("From the low across side the panel is on the plane, a lift under it")]
        public void Corners_FromTheLowAcrossSide_IsOnThePlaneUnderThePlane() {
            assertCorners(i: -2, j: 2, from_i: -3, from_j: 2, plane: -1.5f, low_along: 2.2f, high_along: 2.8f, expected: new[] { -1.53f, 0.05f, 2.2f, -1.53f, 0.05f, 2.8f, -1.53f, 0.95f, 2.8f, -1.53f, 0.95f, 2.2f });
        }

        [Test, Description("From the high across side the panel is on the plane, a lift over it")]
        public void Corners_FromTheHighAcrossSide_IsOnThePlaneOverThePlane() {
            assertCorners(i: -1, j: 2, from_i: 0, from_j: 2, plane: -0.5f, low_along: 2.2f, high_along: 2.8f, expected: new[] { -0.47f, 0.05f, 2.2f, -0.47f, 0.05f, 2.8f, -0.47f, 0.95f, 2.8f, -0.47f, 0.95f, 2.2f });
        }

        [Test, Description("From the low ahead side the panel is on the plane, a lift under it")]
        public void Corners_FromTheLowAheadSide_IsOnThePlaneUnderThePlane() {
            assertCorners(i: -2, j: 2, from_i: -2, from_j: 1, plane: 2.0f, low_along: -1.5f, high_along: -1.2f, expected: new[] { -1.5f, 0.05f, 1.97f, -1.2f, 0.05f, 1.97f, -1.2f, 0.95f, 1.97f, -1.5f, 0.95f, 1.97f });
        }

        [Test, Description("From the high ahead side the panel is on the plane, a lift over it")]
        public void Corners_FromTheHighAheadSide_IsOnThePlaneOverThePlane() {
            assertCorners(i: -1, j: 2, from_i: -1, from_j: 3, plane: 3.0f, low_along: -0.8f, high_along: -0.5f, expected: new[] { -0.8f, 0.05f, 3.03f, -0.5f, 0.05f, 3.03f, -0.5f, 0.95f, 3.03f, -0.8f, 0.95f, 3.03f });
        }

        [Test, Description("From a corner cell there is no face, so all 12 are NaN")]
        public void Corners_FromACorner_IsAllNaN() {
            var corners = new float[12];
            WallFace.Corners(i: -2, j: 2, from_i: -3, from_j: 1, plane: -1.5f, low_along: 2.2f, high_along: 2.8f, low_up: 0.05f, high_up: 0.95f, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(float.IsNaN(corners[n]), Is.True, $"number {n}");
            }
        }

        [Test, Description("From the same cell there is no face, so all 12 are NaN")]
        public void Corners_FromTheSameCell_IsAllNaN() {
            var corners = new float[12];
            WallFace.Corners(i: -2, j: 2, from_i: -2, from_j: 2, plane: -1.5f, low_along: 2.2f, high_along: 2.8f, low_up: 0.05f, high_up: 0.95f, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(float.IsNaN(corners[n]), Is.True, $"number {n}");
            }
        }

        [Test, Description("A thousand calls make no garbage")]
        public void Corners_ManyCalls_MakeNoGarbage() {
            var corners = new float[12];
            WallFace.Corners(i: -2, j: 2, from_i: -3, from_j: 2, plane: -1.5f, low_along: 2.2f, high_along: 2.8f, low_up: 0.05f, high_up: 0.95f, lift: LIFT, corners: corners);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                WallFace.Corners(i: -2, j: 2, from_i: -3, from_j: 2, plane: -1.5f, low_along: 2.2f, high_along: 2.8f, low_up: 0.05f, high_up: 0.95f, lift: LIFT, corners: corners);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Makes the corners of a face and checks each of the 12 numbers.
        static void assertCorners(int i, int j, int from_i, int from_j, float plane, float low_along, float high_along, float[] expected) {
            var corners = new float[12];
            WallFace.Corners(i: i, j: j, from_i: from_i, from_j: from_j, plane: plane, low_along: low_along, high_along: high_along, low_up: 0.05f, high_up: 0.95f, lift: LIFT, corners: corners);
            for (int n = 0; n < 12; n++) {
                Assert.That(corners[n], Is.EqualTo(expected[n]).Within(TOLERANCE), $"number {n}");
            }
        }
    }
}
