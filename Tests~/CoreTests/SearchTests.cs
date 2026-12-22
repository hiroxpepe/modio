// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The search over the floor leaves (docs/modio_spec.md 13.4; TASK-110).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SearchTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Find

        [Test]
        public void Find_OnAFlatFloor_GoesByTheTwoCornerWays() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), goal_x: 2.5f, goal_z: 2.5f, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(2));
            Assert.That(way[0].Leaf, Is.EqualTo(tree.Find(x: 1.5f, y: 1.5f, z: 1.5f)));
            Assert.That(way[1].Leaf, Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 2.5f)));
            Assert.That(way[0].Move, Is.EqualTo(CellMove.Run));
            Assert.That(search.Given, Is.EqualTo(0));
        }

        [Test]
        public void Find_WhenTheStartHoldsThePoint_IsTrueWithNoSteps() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            var way = new List<Step> { new Step(move: CellMove.Run, leaf: 0, length: 0f) };
            Assert.That(search.Find(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f), goal_x: 1.2f, goal_z: 1.7f, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(0));
        }

        [Test]
        public void Find_WhenThePointIsNearTheEdgeOfAFloorLeaf_StopsAtThatLeaf() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), goal_x: 3.2f, goal_z: 0.5f, way: way), Is.True);
            Assert.That(way[way.Count - 1].Leaf, Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 0.5f)));
        }

        [Test]
        public void Find_OverAGapOfTwo_LandsWithRoomAndRunsTheRest() {
            // The jump of 4 m lands 0.5 m from the edge, short of the 1.1 m that its least speed needs (13.24): the jump of 3 m and a run costs less.
            var tree = GapWorld(gap_end: 5f, floor_end: 7f);
            var search = SearchOf(tree: tree);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal_x: 6.5f, goal_z: 1.5f, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(2));
            Assert.That(way[0].Move, Is.EqualTo(CellMove.Jump));
            Assert.That(way[0].Leaf, Is.EqualTo(tree.Find(x: 5.5f, y: 1.5f, z: 1.5f)));
            Assert.That(way[0].Length, Is.EqualTo(3f).Within(0.001f));
            Assert.That(way[1].Move, Is.EqualTo(CellMove.Run));
            Assert.That(way[1].Leaf, Is.EqualTo(tree.Find(x: 6.5f, y: 1.5f, z: 1.5f)));
        }

        [Test]
        public void Find_OverAGapOfTwo_JumpsThenRunsWhenTheGoalIsNotOnTheLanding() {
            var tree = GapWorld(gap_end: 5f, floor_end: 9f);
            var search = SearchOf(tree: tree);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal_x: 8.5f, goal_z: 1.5f, way: way), Is.True);
            Assert.That(way[0].Move, Is.EqualTo(CellMove.Jump));
            Assert.That(way[way.Count - 1].Move, Is.EqualTo(CellMove.Run));
            Assert.That(way[way.Count - 1].Leaf, Is.EqualTo(tree.Find(x: 8.5f, y: 1.5f, z: 1.5f)));
        }

        [Test]
        public void Find_WhenNoWayIsThere_IsFalseAtTheLastGive() {
            var tree = GapWorld(gap_end: 9f, floor_end: 12f);
            var search = SearchOf(tree: tree);
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal_x: 10.5f, goal_z: 1.5f, way: way), Is.False);
            Assert.That(search.Given, Is.EqualTo(Line.MOST_GIVE));
        }

        [Test]
        public void Find_WhenTheStartIsNotAFloorLeaf_IsFalse() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            Assert.That(search.Find(leaf: tree.Find(x: 1.5f, y: 0.5f, z: 1.5f), goal_x: 2.5f, goal_z: 2.5f, way: null), Is.False);
        }

        [Test]
        public void Find_WhenTheDoorsRefuseTheJump_NeedsAGive() {
            var tree = GapWorld(gap_end: 5f, floor_end: 8f);
            var search = SearchOf(tree: tree);
            search.Doors = new RouteDoors(fear: 0.85f, fatigue: 0.5f);
            Assert.That(search.Find(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal_x: 6.5f, goal_z: 1.5f, way: null), Is.True);
            Assert.That(search.Given, Is.EqualTo(1));
        }

        [Test]
        public void Find_WithASeed_StillFindsAWay() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            search.Seed = 12345u;
            var way = new List<Step>();
            Assert.That(search.Find(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), goal_x: 2.5f, goal_z: 2.5f, way: way), Is.True);
            Assert.That(way[way.Count - 1].Leaf, Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 2.5f)));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Nearest and Best

        [Test]
        public void Nearest_GivesTheLeafOfTheLeastCost() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            var goal = new AtLeaves(first: tree.Find(x: 2.5f, y: 1.5f, z: 0.5f), second: tree.Find(x: 0.5f, y: 1.5f, z: 2.5f));
            Assert.That(search.Nearest(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal: goal, goal_leaf: out int found), Is.True);
            Assert.That(found, Is.EqualTo(tree.Find(x: 2.5f, y: 1.5f, z: 0.5f)));
        }

        [Test]
        public void Nearest_WhenNoLeafIsAGoal_IsFalse() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            Assert.That(search.Nearest(leaf: tree.Find(x: 1.5f, y: 1.5f, z: 1.5f), goal: new AtLeaves(first: -5, second: -6), goal_leaf: out _), Is.False);
        }

        [Test]
        public void Best_GivesTheGoalOfTheLeastScore() {
            var tree = FlatFloor();
            var search = SearchOf(tree: tree);
            int near = tree.Find(x: 2.5f, y: 1.5f, z: 0.5f);
            int far = tree.Find(x: 0.5f, y: 1.5f, z: 2.5f);
            var goal = new AtLeaves(first: near, second: far);
            Assert.That(search.Best(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal: goal, score: new ScoreOfCost(sign: 1.0, bonus_leaf: far, bonus: 0.0), goal_leaf: out int by_cost), Is.True);
            Assert.That(by_cost, Is.EqualTo(near));
            Assert.That(search.Best(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), goal: goal, score: new ScoreOfCost(sign: 1.0, bonus_leaf: far, bonus: 10.0), goal_leaf: out int by_score), Is.True);
            Assert.That(by_score, Is.EqualTo(far));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test]
        public void Find_AfterTheStart_MakesNoGarbage() {
            var tree = GapWorld(gap_end: 5f, floor_end: 8f);
            var search = SearchOf(tree: tree);
            int start = tree.Find(x: 2.5f, y: 1.5f, z: 1.5f);
            var way = new List<Step>();
            var goal = new AtLeaves(first: tree.Find(x: 6.5f, y: 1.5f, z: 1.5f), second: -1);
            search.Find(leaf: start, goal_x: 6.5f, goal_z: 1.5f, way: way);
            search.Nearest(leaf: start, goal: goal, goal_leaf: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 20; n++) {
                search.Find(leaf: start, goal_x: 6.5f, goal_z: 1.5f, way: way);
                search.Nearest(leaf: start, goal: goal, goal_leaf: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static Tree Make(float[,] boxes, int across, int up, int ahead) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>A floor of 3 by 3 m, with its top at 1 m.</summary>
        static Tree FlatFloor() {
            return Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 2, ahead: 3);
        }

        /// <summary>A floor of x 0 to 3 and a floor from gap_end to floor_end, with a gap between them.</summary>
        static Tree GapWorld(float gap_end, float floor_end) {
            return Make(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { (gap_end + floor_end) / 2f, 0f, 1.5f, floor_end - gap_end, 1f, 3f } },
                across: (int)floor_end, up: 3, ahead: 3);
        }

        static Search SearchOf(Tree tree) {
            var joins = new Joins(tree: tree);
            return new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: joins)), seen: null);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A goal of two leaves.</summary>
        sealed class AtLeaves : IGoal {
            readonly int _first, _second;

            public AtLeaves(int first, int second) {
                _first = first;
                _second = second;
            }

            public bool IsGoal(int leaf) {
                return leaf == _first || leaf == _second;
            }
        }

        /// <summary>The score: the cost, less a bonus for one leaf.</summary>
        sealed class ScoreOfCost : IScore {
            readonly double _sign, _bonus;
            readonly int _bonus_leaf;

            public ScoreOfCost(double sign, int bonus_leaf, double bonus) {
                _sign = sign;
                _bonus_leaf = bonus_leaf;
                _bonus = bonus;
            }

            public double Of(int leaf, double cost) {
                return (_sign * cost) - (leaf == _bonus_leaf ? _bonus : 0.0);
            }
        }
    }
}
