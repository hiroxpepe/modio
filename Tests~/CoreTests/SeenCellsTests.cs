// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Which cells the eye sees (TASK-070, §11.7.3): the eye at 0.5, 1.6, 0.5, heading 0,
    /// reach 5, half_yaw 60, half_pitch 45.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SeenCellsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        static bool sees(int i, int k, int j) {
            return SeenCells.Contains(0.5f, 1.6f, 0.5f, 0f, 5f, 60f, 45f, i, k, j);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Contains_SaysYesForACellAhead() {
            Assert.That(sees(0, 0, 3), Is.True);
        }

        [Test]
        public void Contains_SaysNoForACellBehind() {
            Assert.That(sees(0, 0, -3), Is.False);
        }

        [Test]
        public void Contains_SaysNoForACellPastTheReach() {
            Assert.That(sees(0, 0, 7), Is.False);
        }

        [Test]
        public void Contains_SaysNoForACellTooFarToTheSide() {
            Assert.That(sees(4, 0, 2), Is.False);
        }
    }
}
