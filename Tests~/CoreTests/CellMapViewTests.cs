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
    /// The set of the cells in view now is kept apart from the seen cells (TASK-101, §11.7.15).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellMapViewTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void IsInView_BeforeAnyMark_IsFalse() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            Assert.That(map.IsInView(0, 0, 10), Is.False);
        }

        [Test]
        public void MarkView_PutsTheCellInView() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.MarkView(0, 0, 10);
            Assert.That(map.IsInView(0, 0, 10), Is.True);
            Assert.That(map.IsInView(0, 0, 11), Is.False);
        }

        [Test]
        public void MarkView_DoesNotMarkTheCellSeen() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.MarkView(0, 0, 10);
            Assert.That(map.IsSeen(0, 0, 10), Is.False);
        }

        [Test]
        public void ClearView_TakesOutEveryCell_AndKeepsTheSeenOnes() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.MarkSeen(0, 0, 10);
            map.MarkView(0, 0, 10);
            map.ClearView();
            Assert.That(map.IsInView(0, 0, 10), Is.False);
            Assert.That(map.IsSeen(0, 0, 10), Is.True);
        }

        [Test]
        public void MarkView_OutOfTheBlock_IsPassedOver() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            Assert.DoesNotThrow(() => map.MarkView(500, 0, 0));
            Assert.That(map.IsInView(500, 0, 0), Is.False);
        }
    }
}
