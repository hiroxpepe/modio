// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The table of the steps of every floor leaf, made once at the start (docs/modio_spec.md 13.60; TASK-155).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StepTableTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("13.60.4 row 2: each floor leaf is made once at the start, and none after it")]
        public void New_MakesEachFloorLeafOnce_AndNoneAfterIt([Values(1, 2, 3)] int level) {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: level).Boxes).Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            List<int> leaves = floorsOf(tree: tree);
            Assert.That(leaves.Count, Is.GreaterThan(300));
            Assert.That(table.Leaves, Is.EqualTo(leaves.Count));
            Assert.That(ways.Calls, Is.EqualTo(leaves.Count));
        }

        [Test, Description("13.60 rule 2: the table gives the steps, the marks of room and the tops that the ways give")]
        public void Steps_OfEveryLeaf_AreTheStepsOfTheWays() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            var steps = new Step[Ways.MOST_STEPS];
            var rooms = new bool[Ways.MOST_STEPS];
            int all = 0;
            foreach (int leaf in floorsOf(tree: tree)) {
                int count = ways.Steps(leaf: leaf, steps: steps, rooms: rooms), row = table.RowOf(leaf: leaf), from = table.From(row: row);
                Assert.That(table.LeafOfRow(row: row), Is.EqualTo(leaf));
                Assert.That(table.KeyOf(top: table.TopOfRow(row: row)), Is.EqualTo(tree.TopKey(leaf: leaf)));
                Assert.That(table.From(row: row + 1) - from, Is.EqualTo(count));
                for (int at = 0; at < count; at++) {
                    Step given = table.StepAt(at: from + at);
                    Assert.That((given.Leaf, given.Move, given.Length, table.RoomAt(at: from + at)), Is.EqualTo((steps[at].Leaf, steps[at].Move, steps[at].Length, rooms[at])));
                    Assert.That(table.KeyOf(top: table.TopAt(at: from + at)), Is.EqualTo(tree.TopKey(leaf: steps[at].Leaf)));
                    all++;
                }
            }
            Assert.That(all, Is.GreaterThan(3000));
        }

        [Test, Description("13.4.6: the rows of a top are read one after the other, each floor leaf of it one time and no other")]
        public void Rows_OfEachTop_AreTheFloorLeavesOfIt() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            int rows = 0;
            for (int top = 0; top < table.Tops; top++) {
                Assert.That(table.TopIndex(key: table.KeyOf(top: top)), Is.EqualTo(top));
                for (int row = table.FirstRow(top: top); row >= 0; row = table.NextRow(row: row)) {
                    Assert.That(table.TopOfRow(row: row), Is.EqualTo(top));
                    rows++;
                }
            }
            Assert.That(rows, Is.EqualTo(table.Leaves));
            Assert.That(table.Tops, Is.LessThanOrEqualTo(TopSet.ROOM), "the sets of tops have room for them all");
        }

        [Test, Description("13.60.6 row 3: a leaf that is no floor leaf, and a number out of the tree, have no row")]
        public void RowOf_NoFloorLeaf_IsNone() {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: 1).Boxes).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            foreach (int leaf in new[] { Tree.NO_LEAF, tree.LeafRoom, tree.Find(x: 0f, y: -0.25f, z: 2f) }) {
                Assert.That(table.RowOf(leaf: leaf), Is.EqualTo(-1), "leaf " + leaf);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Every floor leaf of the tree.</summary>
        static List<int> floorsOf(Tree tree) {
            var room = new int[Tree.LEAVES_IN_ROOT];
            var floors = new List<int>();
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: room);
                        for (int at = 0; at < count; at++) {
                            if (tree.Floor(leaf: room[at])) {
                                floors.Add(room[at]);
                            }
                        }
                    }
                }
            }
            return floors;
        }
    }
}
