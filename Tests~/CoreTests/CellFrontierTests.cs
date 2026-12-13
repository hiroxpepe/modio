// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The edge of the known (TASK-072, §11.7.5): the start is the cell (0, 0, 5) over a floor.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellFrontierTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        static CellMap block(bool floor) {
            CellMap map = new CellMap(-32, 32, -16, 16, -16, 80);
            if (floor) {
                map.Learn(new float[] { 0f, -1f, 10f, 4f, 1f, 20f });
            }
            return map;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Nearest_GivesFalseWhenNothingIsSeen() {
            Assert.That(CellFrontier.Nearest(block(floor: false), 0, 0, 5, out _, out _), Is.False);
        }

        [Test]
        public void Nearest_GivesTheCellThatTouchesAnUnseenCell() {
            CellMap map = block(floor: true);
            map.MarkSeen(0, 0, 8);
            Assert.That(CellFrontier.Nearest(map, 0, 0, 5, out int goal_i, out int goal_j), Is.True);
            Assert.That((goal_i, goal_j), Is.EqualTo((0, 8)));
        }

        [Test]
        public void Nearest_SkipsACellWhoseCellsNextToItAreAllSeen() {
            CellMap map = block(floor: true);
            for (int i = -1; i <= 1; i++) {
                for (int j = 7; j <= 9; j++) {
                    map.MarkSeen(i, 0, j);
                }
            }
            Assert.That(CellFrontier.Nearest(map, 0, 0, 5, out int goal_i, out int goal_j), Is.True);
            Assert.That((goal_i, goal_j), Is.EqualTo((0, 7)));
        }

        [Test]
        public void Nearest_LeavesOutACellThatIsDone() {
            CellMap map = block(floor: true);
            map.MarkSeen(0, 0, 8);
            Assert.That(CellFrontier.Nearest(map, 0, 0, 5, (i, k, j) => i == 0 && k == 0 && j == 8, out _, out _), Is.False);
        }
    }
}
