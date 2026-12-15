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
    /// The set of the cells in view now is a part of the seen cells, and it follows the eye (TASK-101, §11.7.15).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SeenCellsViewTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void View_MarksASeenCellThatIsInSight() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            map.MarkSeen(0, 0, 10);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.True);
        }

        [Test]
        public void View_DoesNotMarkACellThatIsNotSeen() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.False);
        }

        [Test]
        public void View_DoesNotMarkASeenCellBehindTheEye() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            map.MarkSeen(0, 0, -5);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, -5), Is.False);
        }

        [Test]
        public void View_AfterTheBodyTurns_TakesTheCellOut_AndKeepsItSeen() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            map.MarkSeen(0, 0, 10);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.True);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 180f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.False);
            Assert.That(map.IsSeen(0, 0, 10), Is.True);
        }

        [Test]
        public void View_DoesNotMarkACellHiddenByAWall() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f }, { 0f, 0f, 5.5f, 4f, 3f, 1f } });
            map.MarkSeen(0, 0, 10);
            map.MarkSeen(0, 1, 5);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 1, 5), Is.True);
            Assert.That(map.IsInView(0, 0, 10), Is.False);
        }

        [Test]
        public void View_WithTheLookDown_MarksASeenCellUnderTheFeetThatIsBehind() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            map.MarkSeen(0, -1, 0);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 180f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, -1, 0), Is.False);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 180f, reach: 30f, half_yaw: 30f, half_pitch: 45f, look_down: true);
            Assert.That(map.IsInView(0, -1, 0), Is.True);
        }

        [Test]
        public void View_IsAlwaysAPartOfSeen() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            for (int i = 0; i <= 3; i++) {
                for (int j = 10; j <= 14; j++) {
                    map.MarkSeen(i, 0, j);
                }
            }
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            int inView = 0;
            for (int i = map.LowAcross; i <= map.HighAcross; i++) {
                for (int k = map.LowUp; k <= map.HighUp; k++) {
                    for (int j = map.LowAhead; j <= map.HighAhead; j++) {
                        if (map.IsInView(i, k, j)) {
                            inView++;
                            Assert.That(map.IsSeen(i, k, j), Is.True);
                        }
                    }
                }
            }
            Assert.That(inView, Is.GreaterThan(0));
        }

        [Test]
        public void View_MakesNoGarbage() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var truth = new CellMap(boxes: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            map.MarkSeen(0, 0, 10);
            SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 50; n++) {
                SeenCells.View(truth: truth, map: map, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
