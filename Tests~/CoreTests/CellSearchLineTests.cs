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
    /// The search puts out the moves that the doors say no to, and moves the line back when no way is left
    /// (docs/route_points_spec.md 5, rules E and B; TASK-084).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellSearchLineTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The goal of the maps: the cell at the far end of the straight line.</summary>
        const int GOAL_J = 14;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two ways of CellSearchDoorsTests: a jump over a gap of 3 m, or a way round by the floor on the right.
        static CellMap twoWayMap() {
            return new CellMap(boxes: new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
            });
        }

        // The same map without the way round: the only way to the goal is the jump.
        static CellMap jumpOnlyMap() {
            return new CellMap(boxes: new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f }
            });
        }

        // The first floor only: the goal is not over any floor, so there is no way at any give.
        static CellMap noWayMap() {
            return new CellMap(boxes: new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f }
            });
        }

        static int jumpsOf(IReadOnlyList<CellStep> way) {
            int jumps = 0;
            foreach (var step in way) {
                if (step.Move == CellMove.Jump) {
                    jumps++;
                }
            }
            return jumps;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With the doors at the middle no move is put out: no give, a jump, the way of CellWay")]
        public void Find_AtTheMiddle_NeedsNoGive() {
            var map = twoWayMap();
            IReadOnlyList<CellStep> old = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J);
            var search = new CellSearch(map: map);
            var way = new List<CellStep>();
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(search.Given, Is.EqualTo(0));
            Assert.That(way.Count, Is.EqualTo(11));
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
            Assert.That(way.Count, Is.EqualTo(old.Count));
        }

        [Test, Description("With a fear over the line the jump is put out and the way round is found with no give")]
        public void Find_WithFearOverTheLine_GoesRoundWithNoGive() {
            var search = new CellSearch(map: twoWayMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            var way = new List<CellStep>();
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(14));
            Assert.That(jumpsOf(way: way), Is.EqualTo(0));
            Assert.That(search.Given, Is.EqualTo(0));
        }

        [Test, Description("With a fear at the line the jump is let in: no give and one jump")]
        public void Find_WithFearUnderTheLine_NeedsNoGive() {
            var search = new CellSearch(map: jumpOnlyMap());
            search.Doors = new RouteDoors(fear: 0.8f, fatigue: 0.5f);
            var way = new List<CellStep>();
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(search.Given, Is.EqualTo(0));
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
        }

        [Test, Description("When only a jump is left, the line is moved back until the jump is let in (rule B)")]
        public void Find_WhenOnlyAJumpIsLeft_MovesTheLineBack() {
            var search = new CellSearch(map: jumpOnlyMap());
            var way = new List<CellStep>();
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(11));
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
            Assert.That(search.Given, Is.EqualTo(2));
            search.Doors = new RouteDoors(fear: 0.85f, fatigue: 0.5f);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
            Assert.That(search.Given, Is.EqualTo(1));
        }

        [Test, Description("The give is for the search only: the doors are not changed")]
        public void Find_DoesNotChangeTheDoors() {
            var search = new CellSearch(map: jumpOnlyMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: null);
            Assert.That(search.Doors.Fear, Is.EqualTo(1f));
            Assert.That(search.Doors.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("The nearest cell for a goal is found with the same moving back of the line")]
        public void Nearest_WhenOnlyAJumpIsLeft_MovesTheLineBack() {
            var search = new CellSearch(map: jumpOnlyMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            Assert.That(search.Nearest(i: 0, k: 0, j: 0, goal: new ColumnGoal(j: GOAL_J), goal_i: out int goal_i, goal_j: out int goal_j), Is.True);
            Assert.That(goal_j, Is.EqualTo(GOAL_J));
            Assert.That(search.Given, Is.EqualTo(2));
        }

        [Test, Description("When no way is found at any give, the call gives false and the last give")]
        public void Find_WithNoWayAtAnyGive_GivesFalseAndTheLastGive() {
            var search = new CellSearch(map: noWayMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 1f);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: null), Is.False);
            Assert.That(search.Given, Is.EqualTo(2));
        }

        [Test, Description("After one call, 3 calls with a fear at the top (three searches each) make no garbage")]
        public void Find_WithFearAtTheTop_MakesNoGarbage() {
            var search = new CellSearch(map: jumpOnlyMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            var way = new List<CellStep>(64);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 3; n++) {
                search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(way, Is.Not.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Classes

        /// <summary>A goal that is true for every cell of one column ahead.</summary>
        sealed class ColumnGoal : ICellGoal {
            readonly int _j;

            public ColumnGoal(int j) {
                _j = j;
            }

            public bool IsGoal(int i, int k, int j) {
                return j == _j;
            }
        }
    }
}
