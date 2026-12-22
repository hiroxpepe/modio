// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cost of a turn in the search (docs/modio_spec.md 13.22; TASK-125).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SearchTurnTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>The turn that costs nothing, in degrees, as the spec says (13.22 rule 1).</summary>
        const float FREE_TURN = 10f;

        /// <summary>The turn speed, in degrees a second, as the spec says (13.22 rule 1).</summary>
        const float SPEED = 120f;

        const float WITHIN = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Turn

        [TestCase(0f, 0f), TestCase(9f, 0f), TestCase(10f, 0f), TestCase(-10f, 0f), TestCase(45f, 0.375f), TestCase(-45f, 0.375f), TestCase(90f, 0.75f), TestCase(180f, 1.5f), TestCase(-180f, 1.5f)]
        [Description("Rule 1: a turn of 10 degrees or less costs 0, more costs the degrees over 120 a second")]
        public void Turn_GivesTheCostOfTheDegrees(float degrees, float cost) {
            Assert.That(Search.Turn(degrees: degrees), Is.EqualTo(cost).Within(WITHIN));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The cost of a way

        [Test, Description("Row 2: a straight way with the body facing along it has no turn in its cost, and no heading gives the same")]
        public void Best_OnAStraightWay_FacingAlongIt_CostsTheRunOnly() {
            var tree = Strip();
            var search = SearchOf(tree: tree);
            int goal = tree.Find(x: 5.5f, y: 1.5f, z: 0.5f);
            float faced = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: 90f);
            float none = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: float.NaN);
            Assert.That(faced, Is.EqualTo(5f * Ways.RUN_COST).Within(WITHIN));
            Assert.That(none, Is.EqualTo(faced).Within(WITHIN));
        }

        [Test, Description("Row 6: facing away from the only way the first step costs 1.5 more, and -90 and 270 cost the same")]
        public void Best_FacingAway_CostsAHalfTurnMore() {
            var tree = Strip();
            var search = SearchOf(tree: tree);
            int goal = tree.Find(x: 5.5f, y: 1.5f, z: 0.5f);
            float faced = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: 90f);
            float away = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: 270f);
            float away_minus = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: -90f);
            Assert.That(away - faced, Is.EqualTo(1.5f).Within(WITHIN));
            Assert.That(away_minus, Is.EqualTo(away).Within(WITHIN));
        }

        [TestCase(90f), TestCase(0f), TestCase(180f), TestCase(-90f)]
        [Description("Rows 3 and 7: the cost of the least cost way is the cost of its runs and its turns, read from the way that comes back")]
        public void Best_OnAnLFloor_CostsTheRunsAndTheTurnsOfTheWayThatComesBack(float heading) {
            var tree = LFloor();
            var search = SearchOf(tree: tree);
            int goal = tree.Find(x: 4.5f, y: 1.5f, z: 4.5f);
            float cost = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: heading);
            var way = new List<Step>();
            search.Heading = heading;
            Assert.That(search.Find(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), goal_x: 4.5f, goal_z: 4.5f, way: way), Is.True);
            Assert.That(CostOf(tree: tree, start: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), way: way, heading: heading), Is.EqualTo(cost).Within(WITHIN));
        }

        [Test, Description("Row 3: from the heading 90 the way round the corner costs at least a turn of 90 degrees more than the runs")]
        public void Best_OnAnLFloor_PaysForTheTurnOfTheCorner() {
            var tree = LFloor();
            var search = SearchOf(tree: tree);
            int goal = tree.Find(x: 4.5f, y: 1.5f, z: 4.5f);
            float cost = CostTo(search: search, tree: tree, start: 0.5f, goal: goal, heading: 90f);
            var way = new List<Step>();
            search.Heading = 90f;
            search.Find(leaf: tree.Find(x: 0.5f, y: 1.5f, z: 0.5f), goal_x: 4.5f, goal_z: 4.5f, way: way);
            float runs = 0f;
            int at = tree.Find(x: 0.5f, y: 1.5f, z: 0.5f);
            foreach (Step step in way) {
                runs += Ways.RUN_COST * Distance(tree: tree, from: at, to: step.Leaf);
                at = step.Leaf;
            }
            Assert.That(cost - runs, Is.GreaterThanOrEqualTo(0.75f - WITHIN));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The goal

        [Test, Description("Row 5: with the body heading to the goal 5 m ahead and a goal 4 m behind, the one ahead is taken; with no heading the nearer one behind, as today")]
        public void Nearest_WithAHeading_TakesTheGoalAhead() {
            var tree = Strip();
            var search = SearchOf(tree: tree);
            int ahead = tree.Find(x: 10.5f, y: 1.5f, z: 0.5f);
            int behind = tree.Find(x: 1.5f, y: 1.5f, z: 0.5f);
            int start = tree.Find(x: 5.5f, y: 1.5f, z: 0.5f);
            var goal = new AtLeaves(first: ahead, second: behind);
            search.Heading = 90f;
            Assert.That(search.Nearest(leaf: start, goal: goal, goal_leaf: out int with_heading), Is.True);
            search.Heading = float.NaN;
            Assert.That(search.Nearest(leaf: start, goal: goal, goal_leaf: out int with_none), Is.True);
            Assert.That(with_heading, Is.EqualTo(ahead));
            Assert.That(with_none, Is.EqualTo(behind));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test, Description("Row 8: 100 searches after the first one make no garbage")]
        public void Search_WithAHeading_AfterTheFirst_MakesNoGarbage() {
            var tree = LFloor();
            var search = SearchOf(tree: tree);
            int start = tree.Find(x: 0.5f, y: 1.5f, z: 0.5f);
            var way = new List<Step>();
            var goal = new AtLeaves(first: tree.Find(x: 4.5f, y: 1.5f, z: 4.5f), second: -1);
            var score = new RecordScore();
            search.Heading = 180f;
            search.Find(leaf: start, goal_x: 4.5f, goal_z: 4.5f, way: way);
            search.Nearest(leaf: start, goal: goal, goal_leaf: out _);
            search.Best(leaf: start, goal: goal, score: score, goal_leaf: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 34; n++) {
                search.Find(leaf: start, goal_x: 4.5f, goal_z: 4.5f, way: way);
                search.Nearest(leaf: start, goal: goal, goal_leaf: out _);
                search.Best(leaf: start, goal: goal, score: score, goal_leaf: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static Tree Make(float[,] boxes, int across, int up, int ahead) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }

        /// <summary>A floor 11 m along and 1 m wide: one way only.</summary>
        static Tree Strip() {
            return Make(boxes: new float[,] { { 5.5f, 0f, 0.5f, 11f, 1f, 1f } }, across: 11, up: 2, ahead: 1);
        }

        /// <summary>A floor along x from 0 to 5, and one along z from 0 to 5 at x 4 to 5: a way with a corner.</summary>
        static Tree LFloor() {
            return Make(boxes: new float[,] { { 2.5f, 0f, 0.5f, 5f, 1f, 1f }, { 4.5f, 0f, 2.5f, 1f, 1f, 5f } }, across: 5, up: 2, ahead: 5);
        }

        static Search SearchOf(Tree tree) {
            var joins = new Joins(tree: tree);
            return new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: joins)), seen: null);
        }

        /// <summary>The least cost to a leaf from the place at x along the first row, by Best, with a heading.</summary>
        static float CostTo(Search search, Tree tree, float start, int goal, float heading) {
            var score = new RecordScore();
            search.Heading = heading;
            Assert.That(search.Best(leaf: tree.Find(x: start, y: 1.5f, z: 0.5f), goal: new AtLeaves(first: goal, second: -1), score: score, goal_leaf: out _), Is.True);
            return score.Least;
        }

        static float Distance(Tree tree, int from, int to) {
            tree.Stand(leaf: from, x: out float from_x, z: out float from_z);
            tree.Stand(leaf: to, x: out float to_x, z: out float to_z);
            return Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
        }

        /// <summary>The cost of a way of runs, counted here from the spec: the runs, and each turn over 10 degrees at 120 degrees a second.</summary>
        static float CostOf(Tree tree, int start, List<Step> way, float heading) {
            float cost = 0f;
            float bearing = heading;
            int at = start;
            foreach (Step step in way) {
                tree.Stand(leaf: at, x: out float from_x, z: out float from_z);
                tree.Stand(leaf: step.Leaf, x: out float to_x, z: out float to_z);
                cost += Ways.RUN_COST * Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
                float next = Flat.Bearing(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
                if (!float.IsNaN(bearing)) {
                    float degrees = Math.Abs(Flat.Turn(from: bearing, to: next));
                    cost += degrees > FREE_TURN ? degrees / SPEED : 0f;
                }
                bearing = next;
                at = step.Leaf;
            }
            return cost;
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

        /// <summary>The score is the cost; the least cost seen is kept.</summary>
        sealed class RecordScore : IScore {
            public float Least { get; private set; } = float.MaxValue;

            public double Of(int leaf, double cost) {
                if (cost < Least) {
                    Least = (float)cost;
                }
                return cost;
            }
        }
    }
}
