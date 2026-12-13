// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map that takes a box only when it is given, and the cells that are seen (TASK-069, §11.7.4).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellMapLearnTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The block that holds every box of the three levels, with room.
        static CellMap block() {
            return new CellMap(-32, 32, -16, 16, -16, 80);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Learn_GivesAStandOnlyAfterTheFloorIsGiven() {
            CellMap map = block();
            Assert.That(map.StandHeight(0, 0, 10), Is.Null, "before the floor is given");
            map.Learn(new float[] { 0f, -1f, 10f, 4f, 1f, 20f });
            Assert.That(map.StandHeight(0, 0, 10), Is.Not.Null, "after the floor is given");
            Assert.That(map.StandHeight(0, 0, 10)!.Value, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void Learn_DoesNotChangeACellThatTheBoxDoesNotCover() {
            CellMap map = block();
            Assert.That(map.StandHeight(20, 0, 10), Is.Null, "before the floor is given");
            map.Learn(new float[] { 0f, -1f, 10f, 4f, 1f, 20f });
            Assert.That(map.StandHeight(20, 0, 10), Is.Null, "after the floor is given");
        }

        [Test]
        public void MarkSeen_IsKeptForThatCellOnly() {
            CellMap map = block();
            map.MarkSeen(0, 0, 3);
            Assert.That(map.IsSeen(0, 0, 3), Is.True);
            Assert.That(map.IsSeen(0, 0, 4), Is.False);
        }
    }
}
