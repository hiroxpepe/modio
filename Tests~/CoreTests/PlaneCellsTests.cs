// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cells of the planes of a world of boxes (a trial that is not in the spec yet).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PlaneCellsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The planes

        [Test]
        public void New_OneFloorOfFiveByFive_MakesTwentyFiveCellsOfOne() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f } });
            Assert.That(cells.Planes, Is.EqualTo(1));
            Assert.That(cells.Count, Is.EqualTo(25));
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(25));
            Assert.That(cells.Top(cell: 0), Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void New_TwoFloorsThatTouchAtTheSameHeight_AreOnePlane() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 7.5f, 0f, 2.5f, 5f, 0.5f, 5f } });
            Assert.That(cells.Planes, Is.EqualTo(1));
            Assert.That(cells.Count, Is.EqualTo(50));
        }

        [Test]
        public void New_TwoFloorsAtTwoHeights_AreTwoPlanes() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 7.5f, 1f, 2.5f, 5f, 0.5f, 5f } });
            Assert.That(cells.Planes, Is.EqualTo(2));
            Assert.That(cells.Count, Is.EqualTo(50));
        }

        [Test]
        public void New_AFloorOfTwoAndAHalfByOne_PutsAStripOfQuartersAtEachEnd() {
            var cells = new PlaneCells(boxes: new float[,] { { 1.25f, 0f, 0.5f, 2.5f, 0.5f, 1f } });
            Assert.That(cells.Count, Is.EqualTo(10));
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(2));
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(8));
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Size(cell: cell) < 1f) {
                    float x = cells.X(cell: cell);
                    Assert.That(x < 0.001f || System.Math.Abs(x - 2.25f) < 0.001f, Is.True);
                } else {
                    Assert.That(cells.X(cell: cell), Is.EqualTo(0.25f).Within(0.001f).Or.EqualTo(1.25f).Within(0.001f));
                }
            }
        }

        [Test]
        public void New_AFloorOfTwoAndAHalfSquare_MakesFourOfOneAndThirtySixOfQuarter() {
            var cells = new PlaneCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 0.5f, 2.5f } });
            Assert.That(cells.Count, Is.EqualTo(40));
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(4));
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(36));
            Assert.That(count(cells: cells, size: 0.5f), Is.EqualTo(0));
        }

        [Test]
        public void New_AFloorOfTwoAndAHalfSquare_IsTheSameOnTheTwoSidesOfTheMiddle() {
            var cells = new PlaneCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 0.5f, 2.5f } });
            Assert.That(coverArea(cells: cells, from: 0f, to: 1.25f), Is.EqualTo(coverArea(cells: cells, from: 1.25f, to: 2.5f)).Within(0.001f));
            float low = 100f, high = -100f;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Size(cell: cell) >= 1f) {
                    low = System.Math.Min(low, cells.X(cell: cell));
                    high = System.Math.Max(high, cells.X(cell: cell) + 1f);
                }
            }
            Assert.That(low, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(high, Is.EqualTo(2.25f).Within(0.001f));
        }

        [Test]
        public void New_AFloorOfHalfSquare_MakesOneOfHalf() {
            var cells = new PlaneCells(boxes: new float[,] { { 0.25f, 0f, 0.25f, 0.5f, 0.5f, 0.5f } });
            Assert.That(cells.Count, Is.EqualTo(1));
            Assert.That(count(cells: cells, size: 0.5f), Is.EqualTo(1));
        }

        [Test]
        public void New_AFloorOfThreeQuartersSquare_MakesOneOfHalfAndFiveOfQuarter() {
            var cells = new PlaneCells(boxes: new float[,] { { 0.375f, 0f, 0.375f, 0.75f, 0.5f, 0.75f } });
            Assert.That(cells.Count, Is.EqualTo(6));
            Assert.That(count(cells: cells, size: 0.5f), Is.EqualTo(1));
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(5));
        }

        [Test]
        public void New_AThinFloorOfFiveByHalf_MakesTenOfHalf() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 0.25f, 5f, 0.5f, 0.5f } });
            Assert.That(cells.Count, Is.EqualTo(10));
            Assert.That(count(cells: cells, size: 0.5f), Is.EqualTo(10));
        }

        [Test]
        public void New_AFloorOfThreeAndAQuarter_PutsTheOddQuarterAtTheHighEnd() {
            var cells = new PlaneCells(boxes: new float[,] { { 1.625f, 0f, 0.5f, 3.25f, 0.5f, 1f } });
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(3));
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(4));
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Size(cell: cell) < 1f) {
                    Assert.That(cells.X(cell: cell), Is.EqualTo(3f).Within(0.001f));
                } else {
                    Assert.That(cells.X(cell: cell), Is.EqualTo(0f).Within(0.001f).Or.EqualTo(1f).Within(0.001f).Or.EqualTo(2f).Within(0.001f));
                }
            }
        }

        [Test]
        public void New_AFloorOfOneAndThreeQuarters_PutsAQuarterAtTheLowEndAndAHalfAtTheHighEnd() {
            var cells = new PlaneCells(boxes: new float[,] { { 0.875f, 0f, 0.5f, 1.75f, 0.5f, 1f } });
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(1));
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(12));
            Assert.That(covers(cells: cells, plane: 0, x: 0.1f, z: 0.5f), Is.True);
            Assert.That(covers(cells: cells, plane: 0, x: 1.7f, z: 0.5f), Is.True);
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Size(cell: cell) >= 1f) {
                    Assert.That(cells.X(cell: cell), Is.EqualTo(0.25f).Within(0.001f));
                }
            }
        }

        [Test]
        public void New_TwoFloorsOfFiveThatTouch_MakeNoRingBetweenThem() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 7.5f, 0f, 2.5f, 5f, 0.5f, 5f } });
            Assert.That(count(cells: cells, size: 0.25f), Is.EqualTo(0));
            Assert.That(count(cells: cells, size: 1f), Is.EqualTo(50));
        }

        [Test]
        public void Read_ManyCells_MakesNoGarbage() {
            var cells = new PlaneCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 0.5f, 2.5f } });
            float sum = read(cells: cells);
            long before = System.GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                sum += read(cells: cells);
            }
            Assert.That(System.GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(sum, Is.GreaterThan(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The holes

        [Test]
        public void New_ABoxThatStandsOnTheLines_MakesAHoleOfOneCell() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 1.5f, 0.5f, 1.5f, 1f, 1f, 1f } });
            Assert.That(cells.Planes, Is.EqualTo(2));
            Assert.That(count(cells: cells, plane: 0), Is.EqualTo(24));
            Assert.That(covers(cells: cells, plane: 0, x: 1.5f, z: 1.5f), Is.False);
            Assert.That(covers(cells: cells, plane: 0, x: 0.5f, z: 0.5f), Is.True);
        }

        [Test]
        public void New_ABoxThatStandsOffTheLines_CutsTheCellsRoundItToHalf() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 2f, 0.5f, 2f, 1f, 1f, 1f } });
            Assert.That(count(cells: cells, plane: 0), Is.EqualTo(33));
            Assert.That(count(cells: cells, size: 0.5f), Is.EqualTo(12));
            Assert.That(covers(cells: cells, plane: 0, x: 2f, z: 2f), Is.False);
            Assert.That(covers(cells: cells, plane: 0, x: 1.25f, z: 1.25f), Is.True);
        }

        [Test]
        public void New_ABoxThatIsHighAboveTheFloor_MakesNoHole() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 2.5f, 2f, 2.5f, 5f, 0.5f, 5f } });
            Assert.That(count(cells: cells, plane: 0), Is.EqualTo(25));
            Assert.That(count(cells: cells, plane: 1), Is.EqualTo(25));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The numbers

        [Test]
        public void New_AFloorThatIsOffTheLinesByAHair_IsTakenToTheNearestStep() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.503f, 0f, 2.499f, 5f, 0.5f, 5f } });
            Assert.That(cells.Count, Is.EqualTo(25));
            float low = 100f;
            for (int cell = 0; cell < cells.Count; cell++) {
                low = System.Math.Min(low, cells.X(cell: cell));
            }
            Assert.That(low, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void New_WithTooLittleRoom_KeepsWhatFitsAndSaysFull() {
            var cells = new PlaneCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f } }, room: 3);
            Assert.That(cells.Count, Is.EqualTo(3));
            Assert.That(cells.Full, Is.True);
        }

        [Test]
        public void New_WithNoBox_MakesNothing() {
            var cells = new PlaneCells(boxes: new float[0, 6]);
            Assert.That(cells.Count, Is.EqualTo(0));
            Assert.That(cells.Planes, Is.EqualTo(0));
            Assert.That(cells.Full, Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Helpers

        // The cells of a size.
        static int count(PlaneCells cells, float size) {
            int total = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (System.Math.Abs(cells.Size(cell: cell) - size) < 0.001f) {
                    total++;
                }
            }
            return total;
        }

        // The cells of a plane.
        static int count(PlaneCells cells, int plane) {
            int total = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Plane(cell: cell) == plane) {
                    total++;
                }
            }
            return total;
        }

        // The sum of the sides and heights of all the cells, read one by one.
        static float read(PlaneCells cells) {
            float sum = 0f;
            for (int cell = 0; cell < cells.Count; cell++) {
                sum += cells.X(cell: cell) + cells.Z(cell: cell) + cells.Size(cell: cell) + cells.Top(cell: cell) + cells.Plane(cell: cell);
            }
            return sum;
        }

        // The area of the cells that are across, from one edge to another.
        static float coverArea(PlaneCells cells, float from, float to) {
            float area = 0f;
            for (int cell = 0; cell < cells.Count; cell++) {
                float size = cells.Size(cell: cell);
                float low = System.Math.Max(from, cells.X(cell: cell));
                float high = System.Math.Min(to, cells.X(cell: cell) + size);
                if (high > low) {
                    area += (high - low) * size;
                }
            }
            return area;
        }

        // True when a cell of the plane has the point in it.
        static bool covers(PlaneCells cells, int plane, float x, float z) {
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Plane(cell: cell) != plane) {
                    continue;
                }
                float size = cells.Size(cell: cell);
                if (x >= cells.X(cell: cell) && x < cells.X(cell: cell) + size && z >= cells.Z(cell: cell) && z < cells.Z(cell: cell) + size) {
                    return true;
                }
            }
            return false;
        }
    }
}
