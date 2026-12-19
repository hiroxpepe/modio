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
    /// The floor on small tops: the leaves over the top of a box are cut to the edge of the top (docs/modio_spec.md 13.38.10 and 13.38.11).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TreeSmallTopTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 65536;

        /// <summary>The nodes and the leaves of the tree of the ground and a block on the lines of 1 m (measured before the change).</summary>
        const int NODES_ON_THE_LINES = 0, LEAVES_ON_THE_LINES = 1536;

        /// <summary>The most nodes that a desk level may use (set after the change from the numbers that are measured).</summary>
        const int POOL_NEEDED = 65536;

        /// <summary>How far over a top the probe points are, in metres.</summary>
        const float OVER = 0.05f;

        /// <summary>The ground under every test: 16 m across and ahead, 1 m high (its top is at 0).</summary>
        static readonly float[] GROUND = { 0f, -1f, 0f, 16f, 1f, 16f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 1, 2, 3 and 4: blocks that are not on the lines of 1 m

        [Test, Description("13.38.11 row 1: a block of 1 m, not on the lines of 1 m: all 16 probe points on its top are on floor leaves")]
        public void Floor_BlockOfOneMeterOffTheLines_CoversTheTop() {
            float[] block = { -1f, 0f, 2.5f, 1f, 1f, 1f };
            Tree tree = Make(block);
            Assert.That(floorPoints(tree: tree, box: block), Is.EqualTo(16));
        }

        [Test, Description("13.38.11 row 2: a block off the lines by 0.25 m: floor leaves are there, each 0.25 m or more in from the edge")]
        public void Floor_BlockOffTheLinesByAQuarter_HasFloorLeavesInsideTheTop() {
            float[] block = { -1.25f, 0f, 2.5f, 1f, 1f, 1f };
            Tree tree = Make(block);
            int floors = 0;
            for (float x = -1.75f + 0.125f; x < -0.75f; x += 0.25f) {
                for (float z = 2f + 0.125f; z < 3f; z += 0.25f) {
                    int leaf = tree.Find(x: x, y: 1f + OVER, z: z);
                    if (tree.Floor(leaf: leaf)) {
                        floors++;
                        tree.Stand(leaf: leaf, x: out float stand_x, z: out float stand_z);
                        Assert.That(stand_x, Is.GreaterThanOrEqualTo(-1.75f + Tree.INSET - 0.0001f));
                        Assert.That(stand_x, Is.LessThanOrEqualTo(-0.75f - Tree.INSET + 0.0001f));
                        Assert.That(stand_z, Is.GreaterThanOrEqualTo(2f + Tree.INSET - 0.0001f));
                        Assert.That(stand_z, Is.LessThanOrEqualTo(3f - Tree.INSET + 0.0001f));
                    }
                }
            }
            Assert.That(floors, Is.GreaterThanOrEqualTo(2));
        }

        [Test, Description("13.38.11 row 3: a block on the lines of 1 m gets the same leaves as before the change")]
        public void Learn_BlockOnTheLines_MakesNoMoreLeaves() {
            Tree tree = Make(new float[] { 0.5f, 0f, 2.5f, 1f, 1f, 1f });
            Assert.That(tree.Nodes, Is.EqualTo(NODES_ON_THE_LINES));
            Assert.That(tree.Leaves, Is.EqualTo(LEAVES_ON_THE_LINES));
        }

        [Test, Description("13.38.11 row 4: a block of 0.5 m that is off the lines by 0.25 m has no floor leaf (INSET of 13.2 keeps for a top of 0.5 m)")]
        public void Floor_HalfMeterBlockOffTheLines_HasNoFloorLeaf() {
            float[] block = { 1.5f, 0f, 3.25f, 0.5f, 0.5f, 0.5f };
            Tree tree = Make(block);
            Assert.That(floorPoints(tree: tree, box: block), Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 5, 6 and 6a: heights and the size of the top

        [Test, Description("13.38.11 row 5: a block with its top at 0.75 has floor leaves whose bottom is on the top")]
        public void Floor_BlockWithTopAtThreeQuarters_HasFloorLeavesOnTheTop() {
            float[] block = { 0.5f, 0f, 2.5f, 1f, 0.75f, 1f };
            Tree tree = Make(block);
            int leaf = tree.Find(x: 0.5f, y: 0.75f + OVER, z: 2.5f);
            Assert.That(tree.Floor(leaf: leaf), Is.True);
            Assert.That(tree.LowUp(leaf: leaf), Is.EqualTo(0.75f).Within(0.0001f));
        }

        [Test, Description("13.38.11 row 6: a cube of 0.25 m has a floor leaf of 0.25 m, with the place to stand at in the middle of the top")]
        public void Floor_CubeOfAQuarter_HasAFloorLeafInTheMiddleOfTheTop() {
            float[] cube = { 1.125f, 0f, 2.125f, 0.25f, 0.25f, 0.25f };
            Tree tree = Make(cube);
            int leaf = tree.Find(x: 1.125f, y: 0.25f + OVER, z: 2.125f);
            Assert.That(tree.Floor(leaf: leaf), Is.True);
            Assert.That(tree.Size(leaf: leaf), Is.EqualTo(0.25f).Within(0.0001f));
            tree.Stand(leaf: leaf, x: out float stand_x, z: out float stand_z);
            Assert.That(stand_x, Is.EqualTo(1.125f).Within(0.0001f));
            Assert.That(stand_z, Is.EqualTo(2.125f).Within(0.0001f));
        }

        [Test, Description("13.38.11 row 6a: a top 0.75 m across keeps INSET: a floor leaf of 0.5 m is there; the leaves at the edge are not floors")]
        public void Floor_TopOfThreeQuartersAcross_KeepsInset() {
            float[] block = { 1.375f, 0f, 2.25f, 0.75f, 0.5f, 0.5f };
            Tree tree = Make(block);
            Assert.That(tree.Floor(leaf: tree.Find(x: 1.25f, y: 0.5f + OVER, z: 2.25f)), Is.True, "the leaf of 0.5 m in the middle");
            Assert.That(tree.Floor(leaf: tree.Find(x: 1.7f, y: 0.5f + OVER, z: 2.25f)), Is.False, "the leaf of 0.25 m at the edge");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 7, 8 and 9: tops that meet, covered tops, the order of learning

        [Test, Description("13.38.11 row 7: two boxes with one top that meet: the leaves over the join are floors")]
        public void Floor_TwoBoxesWithOneTop_OverTheJoin_IsAFloor() {
            Tree tree = Make(new float[] { -1f, 0f, 2.5f, 1f, 1f, 1f }, new float[] { 0f, 0f, 2.5f, 1f, 1f, 1f });
            Assert.That(tree.Floor(leaf: tree.Find(x: -0.6f, y: 1f + OVER, z: 2.5f)), Is.True);
            Assert.That(tree.Floor(leaf: tree.Find(x: -0.4f, y: 1f + OVER, z: 2.5f)), Is.True);
        }

        [Test, Description("13.38.11 row 8: the top of a box under another box has no floor")]
        public void Floor_TopUnderAnotherBox_IsNotAFloor() {
            float[] block = { -1f, 0f, 2.5f, 1f, 1f, 1f };
            Tree tree = Make(block, new float[] { -1f, 1.5f, 2.5f, 3f, 0.5f, 3f });
            Assert.That(floorPoints(tree: tree, box: block), Is.EqualTo(0));
        }

        [Test, Description("13.38.11 row 9: the same boxes give the same floor leaves whether they are in the tree at the start or learned one by one in the other order")]
        public void Floor_BoxesAtTheStartOrLearned_GiveTheSameFloorLeaves() {
            float[] first = { -1f, 0f, 2.5f, 1f, 1f, 1f };
            float[] second = { 1.5f, 0f, 3.25f, 0.5f, 0.5f, 0.5f };
            float[] third = { 1.125f, 0f, 2.125f, 0.25f, 0.25f, 0.25f };
            Tree at_start = Make(first, second, third);
            Tree learned = Make();
            learned.Learn(third);
            learned.Learn(second);
            learned.Learn(first);
            Assert.That(learned.Leaves, Is.EqualTo(at_start.Leaves));
            for (float x = -3f; x < 3f; x += 0.125f) {
                for (float z = 1f; z < 4f; z += 0.125f) {
                    foreach (float y in new[] { 0.05f, 0.30f, 0.55f, 1.05f }) {
                        int one = at_start.Find(x: x, y: y, z: z), two = learned.Find(x: x, y: y, z: z);
                        Assert.That(learned.Floor(leaf: two), Is.EqualTo(at_start.Floor(leaf: one)), x + " " + y + " " + z);
                        Assert.That(learned.Size(leaf: two), Is.EqualTo(at_start.Size(leaf: one)), x + " " + y + " " + z);
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 10, 11 and 12: the desk levels and the memory

        [TestCase(1, 0), TestCase(2, 1), TestCase(3, 1)]
        [Description("13.38.11 row 10: the boxes of a desk level with no floor leaf on the top (the tops of 0.5 m that are off the lines are kept out by INSET)")]
        public void Floor_DeskLevel_BoxesWithNoFloorOnTheTop(int number, int none) {
            float[,] boxes = DeskLevel.Of(number: number).Boxes;
            Tree tree = Make(boxes: boxes);
            int count = 0;
            string which = "";
            for (int at = 0; at < boxes.GetLength(0); at++) {
                var box = new float[6];
                for (int part = 0; part < 6; part++) {
                    box[part] = boxes[at, part];
                }
                if (floorPoints(tree: tree, box: box) == 0) {
                    count++;
                    which += " " + at + " (across " + box[0] + " up " + box[1] + " ahead " + box[2] + " size " + box[3] + " " + box[4] + " " + box[5] + ")";
                }
            }
            Assert.That(count, Is.EqualTo(none), "the boxes with no floor:" + which);
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        [Description("13.38.11 row 11: the pool is not full for a desk level")]
        public void Learn_DeskLevel_DoesNotFillThePool(int number) {
            Tree tree = Make(boxes: DeskLevel.Of(number: number).Boxes);
            Assert.That(tree.Full, Is.False);
            Assert.That(tree.Nodes, Is.LessThanOrEqualTo(POOL_NEEDED));
        }

        [Test, Description("13.38.11 row 12: Learn makes no garbage")]
        public void Learn_AfterTheFirstBoxes_MakesNoGarbage() {
            Tree tree = Make();
            var box = new float[] { -1f, 0f, 2.5f, 1f, 1f, 1f };
            tree.Learn(box);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 50; call++) {
                box[0] = -3f + (call * 0.25f);
                tree.Learn(box);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The tree over the ground and the boxes that are given.
        static Tree Make(params float[][] given) {
            var boxes = new float[given.Length + 1, 6];
            for (int part = 0; part < 6; part++) {
                boxes[0, part] = GROUND[part];
            }
            for (int at = 0; at < given.Length; at++) {
                for (int part = 0; part < 6; part++) {
                    boxes[at + 1, part] = given[at][part];
                }
            }
            return new Tree(boxes: boxes, low_across: -8, high_across: 8, low_up: -2, high_up: 4, low_ahead: -8, high_ahead: 8, most_nodes: POOL);
        }

        // The tree over the boxes of a desk level: the range of roots is that of the boxes, with 3 m of air over the highest top.
        static Tree Make(float[,] boxes) {
            return GuideMindTests.Make(boxes: boxes).Truth;
        }

        // How many of the probe points over a box (on steps of 0.25 m, in the middle of each step) are on a floor leaf.
        static int floorPoints(Tree tree, float[] box) {
            int count = 0;
            float top = box[1] + box[4];
            for (float x = box[0] - (box[3] / 2f) + 0.125f; x < box[0] + (box[3] / 2f); x += 0.25f) {
                for (float z = box[2] - (box[5] / 2f) + 0.125f; z < box[2] + (box[5] / 2f); z += 0.25f) {
                    if (tree.Floor(leaf: tree.Find(x: x, y: top + OVER, z: z))) {
                        count++;
                    }
                }
            }
            return count;
        }
    }
}
