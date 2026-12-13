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

        // The block that holds the three levels; with the wall of the task, or without it.
        static CellMap block(bool wall) {
            CellMap map = new CellMap(-32, 32, -16, 16, -16, 80);
            if (wall) {
                map.Learn(new float[] { 0.5f, 0f, 3.5f, 3f, 3f, 1f });
            }
            return map;
        }

        static bool sees(CellMap map, int i, int k, int j) {
            return SeenCells.Sees(map, 0.5f, 1.6f, 0.5f, 0f, 10f, 60f, 45f, i, k, j);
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

        [Test]
        public void Sees_SaysYesWhenNothingIsInTheWay() {
            Assert.That(sees(block(wall: false), 0, 1, 6), Is.True);
        }

        [Test]
        public void Sees_SaysNoForACellBehindASolidBox() {
            Assert.That(sees(block(wall: true), 0, 1, 6), Is.False);
        }

        [Test]
        public void Sees_SaysYesForTheFaceOfTheBox() {
            Assert.That(sees(block(wall: true), 0, 1, 3), Is.True);
        }

        [Test]
        public void Mark_MarksACellThatIsSeenAndHasNoBox() {
            CellMap map = block(wall: false);
            SeenCells.Mark(map, 0.5f, 1.6f, 0.5f, 0f, 10f, 60f, 45f);
            Assert.That(map.IsSeen(0, 0, 3), Is.True);
        }

        [Test]
        public void Mark_MarksNothingBehindTheWallOrOutOfSight() {
            CellMap map = block(wall: true);
            SeenCells.Mark(map, 0.5f, 1.6f, 0.5f, 0f, 10f, 60f, 45f);
            Assert.That(map.IsSeen(0, 1, 3), Is.True, "the face of the wall");
            Assert.That(map.IsSeen(0, 1, 6), Is.False, "behind the wall");
            Assert.That(map.IsSeen(0, 0, -3), Is.False, "behind the eye");
        }
    }
}
