// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The way over the cells from a start to the cell of Home (TASK-057, §11.3).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellWayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [Test, Description("Level_1: the way ends at Home, and has a jump over the gap")]
        public void Find_Level1_HasAWayWithAJumpOverTheGap() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            IReadOnlyList<CellStep> way = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28);
            Assert.That(way, Is.Not.Empty);
            Assert.That((way[^1].I, way[^1].K, way[^1].J), Is.EqualTo((0, 0, 28)));
            Assert.That(way.All(x => map.StandHeight(i: x.I, k: x.K, j: x.J) is not null), Is.True);
            bool over = false;
            for (int n = 1; n < way.Count; n++) {
                over |= way[n].Move == CellMove.Jump && way[n - 1].J <= 8 && way[n].J >= 11;
            }
            Assert.That(over, Is.True);
        }

        [Test, Description("Level_2: the way goes down to Home")]
        public void Find_Level2_GoesDownToHome() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 2).Boxes);
            IReadOnlyList<CellStep> way = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28);
            Assert.That(way, Is.Not.Empty);
            Assert.That((way[^1].I, way[^1].K, way[^1].J), Is.EqualTo((0, -5, 28)));
            Assert.That(way.All(x => map.StandHeight(i: x.I, k: x.K, j: x.J) is not null), Is.True);
            Assert.That(way.Any(x => x.Move == CellMove.Drop || x.Move == CellMove.Jump), Is.True);
        }

        [Test, Description("Level_3: the way goes up to Home, by a climb or a jump")]
        public void Find_Level3_GoesUpToHome() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            IReadOnlyList<CellStep> way = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28);
            Assert.That(way, Is.Not.Empty);
            Assert.That((way[^1].I, way[^1].K, way[^1].J), Is.EqualTo((0, 5, 28)));
            Assert.That(way.All(x => map.StandHeight(i: x.I, k: x.K, j: x.J) is not null), Is.True);
            Assert.That(way.Any(x => x.Move == CellMove.Climb || x.Move == CellMove.Jump), Is.True);
        }

        [Test, Description("With no way to the goal, the way is empty")]
        public void Find_NoWay_IsEmpty() {
            var map = new CellMap(boxes: new float[,] { { 0f, -0.5f, 0f, 3f, 0.5f, 3f } });
            Assert.That(CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28), Is.Empty);
        }
    }
}
