// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The search that makes no garbage gives the same answer as CellWay (TASK-078, §11.7.10).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellSearchTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The goal of the tests: the cells over one place.</summary>
        sealed class ColumnGoal : ICellGoal {
            readonly int _i, _j;

            public ColumnGoal(int i, int j) {
                _i = i;
                _j = j;
            }

            public bool IsGoal(int i, int k, int j) {
                return i == _i && j == _j;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("The way of each of the three levels is the way of CellWay, step for step")]
        public void Find_GivesTheSameWayAsCellWay([Values(1, 2, 3)] int number) {
            var map = new CellMap(boxes: DeskLevel.Of(number: number).Boxes);
            IReadOnlyList<CellStep> old = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28);
            var way = new List<CellStep>();
            bool found = new CellSearch(map: map).Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: way);
            Assert.That(found, Is.True);
            Assert.That(way.Count, Is.EqualTo(old.Count));
            for (int n = 0; n < old.Count; n++) {
                Assert.That((way[n].Move, way[n].I, way[n].K, way[n].J, way[n].Cells), Is.EqualTo((old[n].Move, old[n].I, old[n].K, old[n].J, old[n].Cells)), "step " + n);
            }
        }

        [Test, Description("From a cell that cannot be stood on there is no way: false, and the list is empty")]
        public void Find_FromACellWithNoFloor_GivesFalseAndAnEmptyList() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            var way = new List<CellStep> { new CellStep(move: CellMove.Run, i: 9, k: 9, j: 9, cells: 0) };
            bool found = new CellSearch(map: map).Find(i: 0, k: 3, j: 0, goal_i: 0, goal_j: 28, way: way);
            Assert.That(found, Is.False);
            Assert.That(way, Is.Empty);
        }

        [Test, Description("With no list given, Find only says if there is a way")]
        public void Find_WithNoList_SaysIfThereIsAWay() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            var search = new CellSearch(map: map);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: null), Is.True);
            Assert.That(search.Find(i: 0, k: 3, j: 0, goal_i: 0, goal_j: 28, way: null), Is.False);
        }

        [Test, Description("The nearest cell of a goal is the one CellWay gives")]
        public void Nearest_GivesTheSameCellAsCellWay([Values(1, 2, 3)] int number) {
            var map = new CellMap(boxes: DeskLevel.Of(number: number).Boxes);
            bool old = CellWay.Nearest(map: map, i: 0, k: 0, j: 0, is_goal: (i, k, j) => i == 0 && j == 28, goal_i: out int old_i, goal_j: out int old_j);
            bool found = new CellSearch(map: map).Nearest(i: 0, k: 0, j: 0, goal: new ColumnGoal(i: 0, j: 28), goal_i: out int goal_i, goal_j: out int goal_j);
            Assert.That(old, Is.True);
            Assert.That(found, Is.True);
            Assert.That((goal_i, goal_j), Is.EqualTo((old_i, old_j)));
        }

        [Test, Description("After one call, 3 calls of Find make no garbage")]
        public void Find_MakesNoGarbage() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 2).Boxes);
            var search = new CellSearch(map: map);
            var way = new List<CellStep>(512);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 3; n++) {
                search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(way, Is.Not.Empty);
        }

        [Test, Description("After one call, 3 calls of Nearest make no garbage")]
        public void Nearest_MakesNoGarbage() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            var search = new CellSearch(map: map);
            var goal = new ColumnGoal(i: 0, j: 28);
            search.Nearest(i: 0, k: 0, j: 0, goal: goal, goal_i: out int warm_i, goal_j: out int warm_j);
            long before = GC.GetAllocatedBytesForCurrentThread();
            bool found = false;
            for (int n = 0; n < 3; n++) {
                found = search.Nearest(i: 0, k: 0, j: 0, goal: goal, goal_i: out int goal_i, goal_j: out int goal_j);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(found, Is.True);
        }

        [Test, Description("A start outside the block, over a floor that goes past it: the way is the same as that of CellWay")]
        public void Find_FromAStartOutsideTheBlock_GivesTheSameWayAsCellWay() {
            CellMap map = farFloorMap();
            var search = new CellSearch(map: map);
            var way = new List<CellStep>();
            bool found = search.Find(i: -2, k: 0, j: 5, goal_i: 5, goal_j: 5, way: way);
            IReadOnlyList<CellStep> old = CellWay.Find(map: map, i: -2, k: 0, j: 5, goal_i: 5, goal_j: 5);
            Assert.That(old, Is.Not.Empty);
            Assert.That(found, Is.True);
            Assert.That(way.Count, Is.EqualTo(old.Count));
            for (int n = 0; n < old.Count; n++) {
                Assert.That((way[n].Move, way[n].I, way[n].K, way[n].J, way[n].Cells), Is.EqualTo((old[n].Move, old[n].I, old[n].K, old[n].J, old[n].Cells)), "step " + n);
            }
        }

        [Test, Description("A start outside the block that is over the goal: there is a way, and the list is empty")]
        public void Find_FromAStartOutsideTheBlockOverTheGoal_GivesTrueAndAnEmptyList() {
            var search = new CellSearch(map: farFloorMap());
            var way = new List<CellStep>();
            Assert.That(search.Find(i: -2, k: 0, j: 5, goal_i: -2, goal_j: 5, way: way), Is.True);
            Assert.That(way, Is.Empty);
        }

        [Test, Description("A start outside the block: the nearest cell is the same as that of CellWay")]
        public void Nearest_FromAStartOutsideTheBlock_GivesTheSameCellAsCellWay() {
            CellMap map = farFloorMap();
            var search = new CellSearch(map: map);
            var goal = new ColumnGoal(i: 5, j: 5);
            bool found = search.Nearest(i: -2, k: 0, j: 5, goal: goal, goal_i: out int goal_i, goal_j: out int goal_j);
            bool old = CellWay.Nearest(map: map, i: -2, k: 0, j: 5, is_goal: goal.IsGoal, goal_i: out int old_i, goal_j: out int old_j);
            Assert.That(old, Is.True);
            Assert.That(found, Is.True);
            Assert.That((goal_i, goal_j), Is.EqualTo((old_i, old_j)));
        }

        [Test, Description("A start outside the block: after one call, 3 calls of Find and of Nearest make no garbage")]
        public void FromAStartOutsideTheBlock_MakesNoGarbage() {
            var search = new CellSearch(map: farFloorMap());
            var way = new List<CellStep>(512);
            var goal = new ColumnGoal(i: 5, j: 5);
            search.Find(i: -2, k: 0, j: 5, goal_i: 5, goal_j: 5, way: way);
            search.Nearest(i: -2, k: 0, j: 5, goal: goal, goal_i: out int warm_i, goal_j: out int warm_j);
            long before = GC.GetAllocatedBytesForCurrentThread();
            bool found = false;
            for (int n = 0; n < 3; n++) {
                found = search.Find(i: -2, k: 0, j: 5, goal_i: 5, goal_j: 5, way: way);
                found = search.Nearest(i: -2, k: 0, j: 5, goal: goal, goal_i: out int goal_i, goal_j: out int goal_j) && found;
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(found, Is.True);
            Assert.That(way, Is.Not.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A map of a small block, with a floor that goes past the block on every side: a start 2 cells across of the
        // block has steps into it.
        static CellMap farFloorMap() {
            var map = new CellMap(0, 10, 0, 4, 0, 10);
            map.Learn(box: new float[] { 2f, -1f, 5f, 24f, 1f, 24f });
            return map;
        }
    }
}
