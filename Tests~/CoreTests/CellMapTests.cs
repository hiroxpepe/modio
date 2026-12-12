// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map of 1 m cubes, made from the boxes of a level (TASK-056, §11.1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellMapTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Level_1

        [Test, Description("The start: the body stands on the ground at height 0")]
        public void StandHeight_TheStartOfLevel1_IsTheGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 0), Is.EqualTo(0f));
        }

        [Test, Description("The block is a solid cell, and the body stands on its top")]
        public void Solid_TheBlockOfLevel1_IsSolidAndStoodOn() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.Solid(i: 2, k: 0, j: 3), Is.True);
            Assert.That(map.StandHeight(i: 2, k: 1, j: 3), Is.EqualTo(1f));
        }

        [Test, Description("The gap has no ground; the small ground after it is at -0.25")]
        public void StandHeight_TheGapOfLevel1_HasNoGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 9), Is.Null);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 10), Is.Null);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 12), Is.EqualTo(-0.25f));
        }

        [Test, Description("Home (z 28.75) is on the ground at height 0")]
        public void StandHeight_TheHomeOfLevel1_IsTheGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 28), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Level_3

        [Test, Description("The top of the block is 1; the high ground is 1.5")]
        public void StandHeight_TheBlockAndTheHighGroundOfLevel3() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            Assert.That(map.StandHeight(i: -1, k: 1, j: 2), Is.EqualTo(1f));
            Assert.That(map.StandHeight(i: -3, k: 2, j: 5), Is.EqualTo(1.5f));
        }
    }
}
