// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The squares of the panels of the NPC, on the cells of the laying that it has seen (docs/modio_spec.md 13.18; TASK-119).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PanelsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>How much of air is left over the highest box inside the range of the tree (m).</summary>
        const int ABOVE = 3;

        /// <summary>The tolerance for a number of a corner.</summary>
        const float NEAR = 0.0005f;

        /// <summary>A floor 4 m across, 1 m high and 4 m ahead.</summary>
        static readonly float[,] FLOOR = { { 0f, 0f, 2f, 4f, 1f, 4f } };

        /// <summary>A floor that ends at 2.5 across, and a small box in the air beyond its end, so the cell from 2 to 3 is cut into leaves of 0.5.</summary>
        static readonly float[,] CUT_FLOOR = { { 0.25f, 0f, 2f, 4.5f, 1f, 4f }, { 2.75f, 1.5f, 0.75f, 0.5f, 0.5f, 0.5f } };

        /// <summary>The floor and a block of 1 m on it, next to the cell from 0 to 1.</summary>
        static readonly float[,] BLOCK = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 1.5f, 1f, 0.5f, 1f, 1f, 1f } };

        /// <summary>The floor and a block of 2 m that is 3 m away from the cell from 0 to 1, so there is no climb to it.</summary>
        static readonly float[,] FAR = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 5.5f, 0f, 0.5f, 1f, 2f, 1f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The top squares

        [Test]
        public void Build_NothingSeen_GivesNoSquare() {
            Known know = Make(boxes: FLOOR);
            var panels = new Panels(know: know, boxes: FLOOR, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(0));
            Assert.That(panels.Full, Is.False);
        }

        [Test]
        public void Build_ASeenCell_GivesOneTopSquareInFromTheSides() {
            Known know = Make(boxes: FLOOR);
            int leaf = know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f);
            Assert.That(know.Truth.Floor(leaf: leaf), Is.True);
            know.Seen.Mark(leaf: leaf);
            var panels = new Panels(know: know, boxes: FLOOR, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(1));
            Assert.That(Bounds(panels: panels, square: 0), Is.EqualTo(new[] { 0.05f, 1.02f, 0.05f, 0.95f, 1.02f, 0.95f }).Within(NEAR));
            Assert.That(panels.InView(square: 0), Is.False);
        }

        [Test]
        public void Build_ACellInView_StandsOffMoreAndIsInView() {
            Known know = Make(boxes: FLOOR);
            int leaf = know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f);
            know.Seen.Mark(leaf: leaf);
            know.Seen.MarkView(leaf: leaf);
            var panels = new Panels(know: know, boxes: FLOOR, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(1));
            Assert.That(Bounds(panels: panels, square: 0), Is.EqualTo(new[] { 0.05f, 1.03f, 0.05f, 0.95f, 1.03f, 0.95f }).Within(NEAR));
            Assert.That(panels.InView(square: 0), Is.True);
        }

        [Test, Description("The cells are cut from the middle of the plane, so leaves cut finer by the tree do not make the squares smaller")]
        public void Build_FloorCutByLeaves_StillGivesSquaresOfOneMetre() {
            Known know = Make(boxes: CUT_FLOOR);
            markEverything(know: know);
            var cells = new PlaneCells(boxes: CUT_FLOOR);
            int ones = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Size(cell: cell) > 0.99f) {
                    ones++;
                }
            }
            var panels = new Panels(know: know, boxes: CUT_FLOOR, room: 512);
            panels.Build();
            int squares = 0;
            for (int square = 0; square < panels.Count; square++) {
                float[] box = Bounds(panels: panels, square: square);
                if (Math.Abs(box[1] - box[4]) < NEAR && Math.Abs((box[3] - box[0]) - 0.9f) < NEAR) {
                    squares++;
                }
            }
            Assert.That(ones, Is.GreaterThan(0));
            Assert.That(squares, Is.EqualTo(ones));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The squares of the way

        [Test, Description("With no place of a way, no square is marked")]
        public void MarkWay_NoPlace_MarksNoSquare() {
            Panels panels = TwoSeenCells();
            Assert.That(panels.MarkWay(places: new float[3], count: 0), Is.EqualTo(0));
            Assert.That(panels.OnWay(square: 0), Is.False);
            Assert.That(panels.OnWay(square: 1), Is.False);
        }

        [Test, Description("A place over one seen cell marks the square of that cell and no other")]
        public void MarkWay_APlaceOverACell_MarksThatSquareOnly() {
            Panels panels = TwoSeenCells();
            Assert.That(panels.MarkWay(places: new[] { -1.5f, 1f, 0.5f }, count: 1), Is.EqualTo(1));
            int marked = panels.OnWay(square: 0) ? 0 : 1;
            Assert.That(panels.OnWay(square: marked), Is.True);
            Assert.That(panels.OnWay(square: 1 - marked), Is.False);
            Assert.That(Bounds(panels: panels, square: marked)[0], Is.EqualTo(-1.95f).Within(NEAR));
        }

        [Test, Description("A place at another height marks no square, and a new mark takes the old one off")]
        public void MarkWay_AnotherHeight_MarksNoSquareAndTakesTheOldMarkOff() {
            Panels panels = TwoSeenCells();
            panels.MarkWay(places: new[] { -1.5f, 1f, 0.5f }, count: 1);
            Assert.That(panels.MarkWay(places: new[] { -1.5f, 2f, 0.5f }, count: 1), Is.EqualTo(0));
            Assert.That(panels.OnWay(square: 0) || panels.OnWay(square: 1), Is.False);
        }

        [Test, Description("A side square is never marked, and squares made again have no mark")]
        public void MarkWay_ASideSquare_IsNeverMarked() {
            Known know = Make(boxes: BLOCK);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: BLOCK, room: 512);
            panels.Build();
            int side = FindSide(panels: panels);
            float[] box = Bounds(panels: panels, square: side);
            var place = new[] { (box[0] + box[3]) / 2f, box[1], (box[2] + box[5]) / 2f, 0.5f, 1f, 0.5f };
            Assert.That(panels.MarkWay(places: place, count: 2), Is.GreaterThanOrEqualTo(1));
            Assert.That(panels.OnWay(square: side), Is.False);
            panels.Build();
            for (int square = 0; square < panels.Count; square++) {
                Assert.That(panels.OnWay(square: square), Is.False);
            }
        }

        [Test, Description("To mark the way takes no memory")]
        public void MarkWay_TakesNoMemory() {
            Panels panels = TwoSeenCells();
            var places = new[] { -1.5f, 1f, 0.5f, 0.5f, 1f, 0.5f };
            panels.MarkWay(places: places, count: 2);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                panels.MarkWay(places: places, count: 2);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The side squares

        [Test]
        public void Build_ASeenSide_GivesASquareOnTheFace() {
            Known know = Make(boxes: BLOCK);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: BLOCK, room: 512);
            panels.Build();
            Assert.That(FindSide(panels: panels), Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void Build_OnlyTheTopSeen_GivesNoSideSquare() {
            Known know = Make(boxes: BLOCK);
            know.Seen.Mark(leaf: know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f));
            var panels = new Panels(know: know, boxes: BLOCK, room: 512);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(1));
            Assert.That(FindSide(panels: panels), Is.EqualTo(-1));
        }

        [Test, Description("A seen side gets a square whether or not the NPC can climb it (13.18)")]
        public void Build_ASeenSideThatCannotBeClimbed_GivesASquare() {
            Known know = Make(boxes: FAR);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: FAR, room: 512);
            panels.Build();
            bool far_side = false;
            for (int square = 0; square < panels.Count; square++) {
                float[] box = Bounds(panels: panels, square: square);
                if (box[0] > 4.9f && Math.Abs(box[1] - box[4]) > 0.1f) {
                    far_side = true;
                }
            }
            Assert.That(far_side, Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The whole

        [Test, Description("When all is seen, there is a square for each cell of the tops and of the sides")]
        public void Build_AllSeen_GivesASquareForEachCell() {
            Known know = Make(boxes: FLOOR);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: FLOOR, room: 512);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(new PlaneCells(boxes: FLOOR).Count + new WallCells(boxes: FLOOR).Count));
        }

        [Test]
        public void Build_WhenTheRoomIsUsed_IsFullAndKeepsTheRoom() {
            Known know = Make(boxes: FLOOR);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: FLOOR, room: 2);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(2));
            Assert.That(panels.Full, Is.True);
            var roomy = new Panels(know: know, boxes: FLOOR, room: 512);
            roomy.Build();
            Assert.That(roomy.Full, Is.False);
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        [Description("On the three levels, with all seen, the squares fit in the room of the panels of the world")]
        public void Build_OnTheLevels_FitsInTheRoom(int number) {
            float[,] boxes = DeskLevel.Of(number: number).Boxes;
            Known know = Make(boxes: boxes);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: boxes, room: LeafWorld.PANEL_ROOM);
            panels.Build();
            Assert.That(panels.Count, Is.GreaterThan(100));
            Assert.That(panels.Full, Is.False);
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        [Description("On the three levels, with all seen, a cell of 0.5 m and of 0.25 m at the edge of a top gets a square like the cells of 1 m")]
        public void Build_OnTheLevels_AllSeen_GivesASquareForEachCell(int number) {
            float[,] boxes = DeskLevel.Of(number: number).Boxes;
            Known know = Make(boxes: boxes);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: boxes, room: LeafWorld.PANEL_ROOM);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(new PlaneCells(boxes: boxes).Count + new WallCells(boxes: boxes).Count));
        }

        [Test]
        public void Build_ManyTimes_MakesNoGarbage() {
            Known know = Make(boxes: BLOCK);
            markEverything(know: know);
            var panels = new Panels(know: know, boxes: BLOCK, room: 512);
            panels.Build();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                panels.Build();
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Marks every leaf of the true tree as seen.</summary>
        internal static void markEverything(Known know) {
            Tree tree = know.Truth;
            var scan = new int[Tree.LEAVES_IN_ROOT];
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int many = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: scan);
                        for (int at = 0; at < many; at++) {
                            know.Seen.Mark(leaf: scan[at]);
                        }
                    }
                }
            }
        }

        /// <summary>The least and the most of a square: low x, low y, low z, high x, high y, high z.</summary>
        internal static float[] Bounds(Panels panels, int square) {
            var box = new[] { float.MaxValue, float.MaxValue, float.MaxValue, float.MinValue, float.MinValue, float.MinValue };
            for (int corner = 0; corner < 4; corner++) {
                for (int axis = 0; axis < 3; axis++) {
                    float value = panels.Corners[(square * Panels.NUMBERS) + (corner * 3) + axis];
                    box[axis] = Math.Min(box[axis], value);
                    box[axis + 3] = Math.Max(box[axis + 3], value);
                }
            }
            return box;
        }

        /// <summary>The floor with two cells seen, at 0 to 1 and at -2 to -1 across, and their squares made.</summary>
        static Panels TwoSeenCells() {
            Known know = Make(boxes: FLOOR);
            know.Seen.Mark(leaf: know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f));
            know.Seen.Mark(leaf: know.Truth.Find(x: -1.5f, y: 1.2f, z: 0.5f));
            var panels = new Panels(know: know, boxes: FLOOR, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(2));
            return panels;
        }

        /// <summary>The first square that stands up (its x or its z does not change), or -1.</summary>
        static int FindSide(Panels panels) {
            for (int square = 0; square < panels.Count; square++) {
                float[] box = Bounds(panels: panels, square: square);
                if (Math.Abs(box[0] - box[3]) < NEAR || Math.Abs(box[2] - box[5]) < NEAR) {
                    return square;
                }
            }
            return -1;
        }

        /// <summary>Makes the true tree over the boxes and the known tree with none, over the same range of roots.</summary>
        internal static Known Make(float[,] boxes) {
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            int la = (int)Math.Floor(low_across), ha = (int)Math.Ceiling(high_across);
            int lu = (int)Math.Floor(low_up), hu = (int)Math.Ceiling(high_up) + ABOVE;
            int lh = (int)Math.Floor(low_ahead), hh = (int)Math.Ceiling(high_ahead);
            var truth = new Tree(boxes: boxes, low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            var known = new Tree(boxes: new float[0, 6], low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            return new Known(truth: truth, known: known, world: boxes, low_up: lu, high_up: hu);
        }
    }
}
