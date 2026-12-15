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
    /// The cover of a panel over a face of a box (docs/modio_spec.md 12.3; TASK-105).
    /// The face is always [0, 1] by [0, 1] here.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PanelCoverTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float TOLERANCE = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("The area of a shape of two ranges; an empty range gives 0")]
        public void Area_OfAShape() {
            Assert.That(PanelCover.Area(low_first: 0f, high_first: 2f, low_second: 0f, high_second: 3f), Is.EqualTo(6f).Within(TOLERANCE));
            Assert.That(PanelCover.Area(low_first: 2f, high_first: 0f, low_second: 0f, high_second: 3f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("A panel inside the face has its own area in common")]
        public void Common_PanelInsideTheFace_IsTheAreaOfThePanel() {
            Assert.That(common(panel_low_first: 0.05f, panel_high_first: 0.95f, panel_low_second: 0.05f, panel_high_second: 0.95f), Is.EqualTo(0.81f).Within(TOLERANCE));
        }

        [Test, Description("A panel partly out has only the part inside in common")]
        public void Common_PanelPartlyOut_IsThePartInside() {
            Assert.That(common(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f), Is.EqualTo(0.5f).Within(TOLERANCE));
        }

        [Test, Description("A face inside the panel has its own area in common")]
        public void Common_FaceInsideThePanel_IsTheAreaOfTheFace() {
            Assert.That(common(panel_low_first: -1f, panel_high_first: 2f, panel_low_second: -1f, panel_high_second: 2f), Is.EqualTo(1f).Within(TOLERANCE));
        }

        [Test, Description("A panel apart from the face has nothing in common")]
        public void Common_Apart_IsZero() {
            Assert.That(common(panel_low_first: 3f, panel_high_first: 4f, panel_low_second: 0f, panel_high_second: 1f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("A panel that only touches the face has nothing in common")]
        public void Common_Touching_IsZero() {
            Assert.That(common(panel_low_first: 1f, panel_high_first: 2f, panel_low_second: 0f, panel_high_second: 1f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("A panel inside the face goes out nowhere")]
        public void Out_Inside_IsZero() {
            Assert.That(outOf(panel_low_first: 0.05f, panel_high_first: 0.95f, panel_low_second: 0.05f, panel_high_second: 0.95f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("A panel that goes out on one side gives the part out")]
        public void Out_OnOneSide_IsThePartOut() {
            Assert.That(outOf(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f), Is.EqualTo(0.5f).Within(TOLERANCE));
        }

        [Test, Description("A panel that goes out on two sides gives the longer part")]
        public void Out_OnTwoSides_IsTheLonger() {
            Assert.That(outOf(panel_low_first: -0.2f, panel_high_first: 1.1f, panel_low_second: 0f, panel_high_second: 1.4f), Is.EqualTo(0.4f).Within(TOLERANCE));
        }

        [Test, Description("A panel apart from the face gives the far side")]
        public void Out_Apart_IsTheFar() {
            Assert.That(outOf(panel_low_first: 3f, panel_high_first: 4f, panel_low_second: 0f, panel_high_second: 1f), Is.EqualTo(3f).Within(TOLERANCE));
        }

        [Test, Description("Many calls make no garbage")]
        public void Common_ManyCalls_MakeNoGarbage() {
            common(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f);
            outOf(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                common(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f);
                outOf(panel_low_first: 0.5f, panel_high_first: 1.5f, panel_low_second: 0f, panel_high_second: 1f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The common area of the panel given and the face [0, 1] by [0, 1].
        static float common(float panel_low_first, float panel_high_first, float panel_low_second, float panel_high_second) {
            return PanelCover.Common(panel_low_first: panel_low_first, panel_high_first: panel_high_first, panel_low_second: panel_low_second, panel_high_second: panel_high_second, face_low_first: 0f, face_high_first: 1f, face_low_second: 0f, face_high_second: 1f);
        }

        // The longest that the panel given goes out over the face [0, 1] by [0, 1].
        static float outOf(float panel_low_first, float panel_high_first, float panel_low_second, float panel_high_second) {
            return PanelCover.Out(panel_low_first: panel_low_first, panel_high_first: panel_high_first, panel_low_second: panel_low_second, panel_high_second: panel_high_second, face_low_first: 0f, face_high_first: 1f, face_low_second: 0f, face_high_second: 1f);
        }
    }
}
