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
    /// The squares of the panels on the true faces of the leaves (docs/modio_spec.md 13.5; TASK-112).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafPanelsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>How much of air is left over the highest box inside the range of the tree (m).</summary>
        const int ABOVE = 3;

        /// <summary>The tolerance for a number of a corner.</summary>
        const float NEAR = 0.0005f;

        /// <summary>A floor 4 m across, 1 m high and 4 m ahead.</summary>
        static readonly float[,] FLOOR = { { 0f, 0f, 2f, 4f, 1f, 4f } };

        /// <summary>A floor that ends at 2.5 across, and a small box in the air over its end, so the cell from 2 to 3 is cut into leaves of 0.5.</summary>
        static readonly float[,] CUT_FLOOR = { { 0.25f, 0f, 2f, 4.5f, 1f, 4f }, { 2.75f, 1.5f, 0.75f, 0.5f, 0.5f, 0.5f } };

        /// <summary>The floor and a block of 1 m on it, next to the cell from 0 to 1.</summary>
        static readonly float[,] BLOCK = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 1.5f, 1f, 0.5f, 1f, 1f, 1f } };

        /// <summary>The floor and a block of 2 m on it.</summary>
        static readonly float[,] WALL = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 1.5f, 1f, 0.5f, 1f, 2f, 1f } };

        /// <summary>The floor and a block of 2 m that is 3 m away from the cell from 0 to 1, so there is no climb to it.</summary>
        static readonly float[,] FAR = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 5.5f, 0f, 0.5f, 1f, 2f, 1f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The top squares

        [Test]
        public void Build_ASeenFloorLeaf_GivesOneTopSquareInFromTheSides() {
            LeafKnown know = Make(boxes: FLOOR);
            int leaf = know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f);
            Assert.That(know.Truth.Floor(leaf: leaf), Is.True);
            know.Seen.Mark(leaf: leaf);
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(1));
            float[] box = Bounds(panels: panels, square: 0);
            Assert.That(box, Is.EqualTo(new[] { 0.05f, 1.02f, 0.05f, 0.95f, 1.02f, 0.95f }).Within(NEAR));
            Assert.That(panels.InView(square: 0), Is.False);
        }

        [Test]
        public void Build_ALeafInView_GivesTheSquareHigherAndInView() {
            LeafKnown know = Make(boxes: FLOOR);
            int leaf = know.Truth.Find(x: 0.5f, y: 1.2f, z: 0.5f);
            know.Seen.Mark(leaf: leaf);
            know.Seen.MarkView(leaf: leaf);
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(1));
            Assert.That(Bounds(panels: panels, square: 0)[1], Is.EqualTo(1.03f).Within(NEAR));
            Assert.That(panels.InView(square: 0), Is.True);
        }

        [Test]
        public void Build_ALeafThatIsNotSeen_GivesNoSquare() {
            LeafKnown know = Make(boxes: FLOOR);
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(0));
        }

        [Test]
        public void Build_AFloorLeafOfHalfAMetre_GivesTheMarginOfHalfAHundredth() {
            LeafKnown know = Make(boxes: CUT_FLOOR);
            int leaf = know.Truth.Find(x: 2.25f, y: 1.1f, z: 0.25f);
            Assert.That(know.Truth.Size(leaf: leaf), Is.EqualTo(0.5f));
            Assert.That(know.Truth.Floor(leaf: leaf), Is.True);
            know.Seen.Mark(leaf: leaf);
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            float low_across = know.Truth.LowAcross(leaf: leaf), low_ahead = know.Truth.LowAhead(leaf: leaf);
            Assert.That(panels.Count, Is.EqualTo(1));
            Assert.That(Bounds(panels: panels, square: 0), Is.EqualTo(new[] { low_across + 0.025f, 1.02f, low_ahead + 0.025f, low_across + 0.475f, 1.02f, low_ahead + 0.475f }).Within(NEAR));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The side squares

        [Test]
        public void Build_ABlockOfOneMetre_WithTheLeavesSeen_GivesASquareOnTheTrueFace() {
            LeafKnown know = Make(boxes: BLOCK);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 1.5f, 0.5f, 1.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(3));
            int side = FindSide(panels: panels);
            Assert.That(side, Is.GreaterThanOrEqualTo(0));
            Assert.That(Bounds(panels: panels, square: side), Is.EqualTo(new[] { 0.98f, 1.05f, 0.05f, 0.98f, 1.95f, 0.95f }).Within(NEAR));
        }

        [Test]
        public void Build_ABlockOfTwoMetres_GivesTwoSquaresOneOverTheOther() {
            LeafKnown know = Make(boxes: WALL);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 1.5f, 0.5f, 1.5f, 2.5f, 0.5f, 1.5f, 3.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            int sides = 0;
            for (int square = 0; square < panels.Count; square++) {
                float[] box = Bounds(panels: panels, square: square);
                if (Math.Abs(box[0] - box[3]) < NEAR) {
                    sides++;
                    Assert.That(box[0], Is.EqualTo(0.98f).Within(NEAR));
                }
            }
            Assert.That(sides, Is.EqualTo(2));
        }

        [Test]
        public void Build_AWallLeafThatIsNotSeen_GivesNoSideSquare() {
            LeafKnown know = Make(boxes: BLOCK);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(2));
            Assert.That(FindSide(panels: panels), Is.EqualTo(-1));
        }

        [Test]
        public void Build_ABlockWithNoClimbToIt_GivesNoSideSquare() {
            LeafKnown know = Make(boxes: FAR);
            markSeen(know: know, points: new[] { 1.5f, 1.2f, 0.5f, 5.5f, 1.5f, 0.5f, 5.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            Assert.That(FindSide(panels: panels), Is.EqualTo(-1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The room and the garbage

        [Test]
        public void Build_Twice_GivesTheSameSquares() {
            LeafKnown know = Make(boxes: BLOCK);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 1.5f, 0.5f, 1.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            panels.Build();
            int first = panels.Count;
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(first));
            Assert.That(first, Is.GreaterThan(0));
        }

        [Test]
        public void Build_WithNoRoomForAllTheSquares_FillsTheRoomAndSaysFull() {
            LeafKnown know = Make(boxes: BLOCK);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 1.5f, 0.5f, 1.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 2);
            panels.Build();
            Assert.That(panels.Count, Is.EqualTo(2));
            Assert.That(panels.Full, Is.True);
            var roomy = new LeafPanels(know: know, room: 64);
            roomy.Build();
            Assert.That(roomy.Full, Is.False);
        }

        [Test]
        public void Build_ManyCalls_MakeNoGarbage() {
            LeafKnown know = Make(boxes: BLOCK);
            markSeen(know: know, points: new[] { 0.5f, 1.2f, 0.5f, 1.5f, 1.5f, 0.5f, 1.5f, 2.2f, 0.5f });
            var panels = new LeafPanels(know: know, room: 64);
            for (int warm = 0; warm < 20; warm++) {
                panels.Build();
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 200; call++) {
                panels.Build();
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Marks the true leaf at each point (three numbers a point) as seen.</summary>
        static void markSeen(LeafKnown know, float[] points) {
            for (int at = 0; at < points.Length; at += 3) {
                int leaf = know.Truth.Find(x: points[at], y: points[at + 1], z: points[at + 2]);
                Assert.That(leaf, Is.Not.EqualTo(CellTree.NO_LEAF));
                know.Seen.Mark(leaf: leaf);
            }
        }

        /// <summary>The least and the most of a square: low x, low y, low z, high x, high y, high z.</summary>
        static float[] Bounds(LeafPanels panels, int square) {
            var box = new[] { float.MaxValue, float.MaxValue, float.MaxValue, float.MinValue, float.MinValue, float.MinValue };
            for (int corner = 0; corner < 4; corner++) {
                for (int axis = 0; axis < 3; axis++) {
                    float value = panels.Corners[(square * LeafPanels.NUMBERS) + (corner * 3) + axis];
                    box[axis] = Math.Min(box[axis], value);
                    box[axis + 3] = Math.Max(box[axis + 3], value);
                }
            }
            return box;
        }

        /// <summary>The first square that stands up (its x or its z does not change), or -1.</summary>
        static int FindSide(LeafPanels panels) {
            for (int square = 0; square < panels.Count; square++) {
                float[] box = Bounds(panels: panels, square: square);
                if (Math.Abs(box[0] - box[3]) < NEAR || Math.Abs(box[2] - box[5]) < NEAR) {
                    return square;
                }
            }
            return -1;
        }

        /// <summary>Makes the true tree over the boxes and the known tree with none, over the same range of roots.</summary>
        static LeafKnown Make(float[,] boxes) {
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
            var truth = new CellTree(boxes: boxes, low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            var known = new CellTree(boxes: new float[0, 6], low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            return new LeafKnown(truth: truth, known: known, world: boxes, low_up: lu, high_up: hu);
        }
    }
}
