// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cells of the four sides of each box (a trial of 13.15).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WallCellsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The cut

        [Test]
        public void New_ABlockOfOneAlone_MakesOneCellOfOneOnEachFace() {
            var cells = new WallCells(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } });
            Assert.That(cells.Count, Is.EqualTo(4));
            for (int face = 0; face < 4; face++) {
                Assert.That(count(cells: cells, face: face, size: 1f), Is.EqualTo(1));
            }
        }

        [Test]
        public void New_AFloorOfTwoAndAHalfByHalf_MakesFiveCellsOfHalfOnEachFace() {
            var cells = new WallCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 0.5f, 2.5f } });
            for (int face = 0; face < 4; face++) {
                Assert.That(count(cells: cells, face: face, size: 0.5f), Is.EqualTo(5));
                Assert.That(count(cells: cells, face: face, size: 0.25f), Is.EqualTo(0));
                Assert.That(count(cells: cells, face: face, size: 1f), Is.EqualTo(0));
            }
        }

        [Test]
        public void New_ABlockOfTwoAndAHalfByOne_MakesTwoOfOneAndEightOfAQuarterOnEachFace() {
            var cells = new WallCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 1f, 2.5f } });
            Assert.That(cells.Count, Is.EqualTo(40));
            for (int face = 0; face < 4; face++) {
                Assert.That(count(cells: cells, face: face, size: 1f), Is.EqualTo(2));
                Assert.That(count(cells: cells, face: face, size: 0.25f), Is.EqualTo(8));
            }
        }

        [Test]
        public void New_AFace_PutsTheCellsAtTheTrueEdges() {
            var cells = new WallCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 1f, 2.5f } });
            Assert.That(place(cells: cells, face: 0), Is.EqualTo(0f).Within(0.001f));
            Assert.That(place(cells: cells, face: 1), Is.EqualTo(2.5f).Within(0.001f));
            Assert.That(place(cells: cells, face: 2), Is.EqualTo(0f).Within(0.001f));
            Assert.That(place(cells: cells, face: 3), Is.EqualTo(2.5f).Within(0.001f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The holes

        [Test]
        public void New_ABlockAgainstTheSideOfAFloor_TakesItsPartOutOfTheFloor() {
            var cells = new WallCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 5.5f, 0f, 2.5f, 1f, 1f, 1f } });
            Assert.That(count(cells: cells, face: 1, size: 0.5f, place: 5f), Is.EqualTo(8));
        }

        [Test]
        public void New_ABlockAgainstTheSideOfAFloor_LosesTheLowerHalfOfItsFace() {
            var cells = new WallCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 5.5f, 0f, 2.5f, 1f, 1f, 1f } });
            Assert.That(count(cells: cells, face: 0, size: 0.5f, place: 5f), Is.EqualTo(2));
            Assert.That(count(cells: cells, face: 0, size: 1f, place: 5f), Is.EqualTo(0));
        }

        [Test]
        public void New_ABlockOnAFloor_KeepsItsWholeFaces() {
            var cells = new WallCells(boxes: new float[,] { { 2.5f, 0f, 2.5f, 5f, 0.5f, 5f }, { 2.5f, 0.5f, 2.5f, 1f, 1f, 1f } });
            Assert.That(count(cells: cells, face: 0, size: 1f), Is.EqualTo(1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The room, and no garbage

        [Test]
        public void New_ASmallRoom_SetsTheSignThatItWasFull() {
            var cells = new WallCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 1f, 2.5f } }, room: 5);
            Assert.That(cells.Full, Is.True);
            Assert.That(cells.Count, Is.EqualTo(5));
        }

        [Test]
        public void Read_ManyCells_MakesNoGarbage() {
            var cells = new WallCells(boxes: new float[,] { { 1.25f, 0f, 1.25f, 2.5f, 1f, 2.5f } });
            float sum = read(cells: cells);
            long before = System.GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                sum += read(cells: cells);
            }
            Assert.That(System.GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(sum, Is.GreaterThan(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The cells of a face that are of a size.
        static int count(WallCells cells, int face, float size) {
            int found = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Face(cell: cell) == face && System.Math.Abs(cells.Size(cell: cell) - size) < 0.001f) {
                    found++;
                }
            }
            return found;
        }

        // The cells of a face that are of a size and are on the place.
        static int count(WallCells cells, int face, float size, float place) {
            int found = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Face(cell: cell) == face && System.Math.Abs(cells.Size(cell: cell) - size) < 0.001f && System.Math.Abs(cells.Place(cell: cell) - place) < 0.001f) {
                    found++;
                }
            }
            return found;
        }

        // The place of the face of the first cell of a face.
        static float place(WallCells cells, int face) {
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Face(cell: cell) == face) {
                    return cells.Place(cell: cell);
                }
            }
            return -1f;
        }

        // Reads every cell.
        static float read(WallCells cells) {
            float sum = 0f;
            for (int cell = 0; cell < cells.Count; cell++) {
                sum += cells.Size(cell: cell) + cells.Along(cell: cell) + cells.Up(cell: cell) + cells.Place(cell: cell) + cells.Face(cell: cell);
            }
            return sum;
        }

        [Test, Description("Each cell tells the row of the box that its face belongs to")]
        public void Box_OfACell_IsTheRowOfItsBox() {
            var boxes = new float[,] { { 0f, 0f, 2f, 4f, 1f, 4f }, { 8.5f, 0f, 0.5f, 1f, 1f, 1f } };
            var walls = new WallCells(boxes: boxes);
            int of_block = 0;
            for (int cell = 0; cell < walls.Count; cell++) {
                bool of_x = walls.Face(cell: cell) < 2;
                float across = of_x ? walls.Place(cell: cell) : walls.Along(cell: cell);
                Assert.That(walls.Box(cell: cell), Is.EqualTo(across > 7f ? 1 : 0));
                if (walls.Box(cell: cell) == 1) {
                    of_block++;
                }
            }
            Assert.That(of_block, Is.EqualTo(4));
        }
    }
}
