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
    /// The search feels the cost by the doors of the mind (docs/route_points_spec.md 5, rules A and B).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellSearchDoorsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The goal of the two-way map: the cell at the far end of the straight line.</summary>
        const int GOAL_J = 14;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Two ways from (0, 0) to (0, 14): a jump over a gap of 3 m (10 runs and 1 jump), or a way round the
        // gap by the floor on the right (14 runs). With the doors at the middle the jump is the cheaper way.
        static CellMap twoWayMap() {
            return new CellMap(boxes: new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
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

        [Test, Description("With the doors at the middle the way is the way of CellWay, step for step: a jump over the gap")]
        public void Find_AtTheMiddle_GivesTheWayOfCellWay() {
            var map = twoWayMap();
            IReadOnlyList<CellStep> old = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J);
            var way = new List<CellStep>();
            new CellSearch(map: map).Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            Assert.That(way.Count, Is.EqualTo(old.Count));
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
            for (int n = 0; n < old.Count; n++) {
                Assert.That((way[n].Move, way[n].I, way[n].K, way[n].J), Is.EqualTo((old[n].Move, old[n].I, old[n].K, old[n].J)), "step " + n);
            }
        }

        [Test, Description("With fear at the top the jump costs twice as much, so the NPC goes round the gap")]
        public void Find_WithFearAtTheTop_GoesRoundTheGap() {
            var search = new CellSearch(map: twoWayMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            var way = new List<CellStep>();
            bool found = search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            Assert.That(found, Is.True);
            Assert.That(jumpsOf(way: way), Is.EqualTo(0));
            Assert.That(way.Count, Is.GreaterThan(10));
        }

        [Test, Description("Fatigue does not change the choice of a jump or a drop")]
        public void Find_WithFatigueAtTheTop_StillJumps() {
            var search = new CellSearch(map: twoWayMap());
            search.Doors = new RouteDoors(fear: 0.5f, fatigue: 1f);
            var way = new List<CellStep>();
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
        }

        [Test, Description("For every pair of doors, on the two-way map, there is a way to the goal (rule B)")]
        public void Find_ForAnyDoors_ReachesTheGoal() {
            var search = new CellSearch(map: twoWayMap());
            foreach (var (fear, fatigue) in new[] { (0f, 0f), (0.5f, 0.5f), (1f, 0f), (0f, 1f), (1f, 1f) }) {
                search.Doors = new RouteDoors(fear: fear, fatigue: fatigue);
                Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: null), Is.True, $"fear {fear} fatigue {fatigue}");
            }
        }

        [Test, Description("On each of the three levels, with the doors at the top and at the bottom, there is a way to the goal (rule B)")]
        public void Find_OnTheLevelsWithDoorsAtTheEnds_ReachesTheGoal([Values(1, 2, 3)] int number) {
            var search = new CellSearch(map: new CellMap(boxes: DeskLevel.Of(number: number).Boxes));
            search.Doors = new RouteDoors(fear: 1f, fatigue: 1f);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: null), Is.True);
            search.Doors = new RouteDoors(fear: 0f, fatigue: 0f);
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: null), Is.True);
        }

        [Test, Description("After one call, 3 calls of Find with the doors at the top make no garbage")]
        public void Find_WithDoorsAtTheTop_MakesNoGarbage() {
            var search = new CellSearch(map: new CellMap(boxes: DeskLevel.Of(number: 2).Boxes));
            search.Doors = new RouteDoors(fear: 1f, fatigue: 1f);
            var way = new List<CellStep>(512);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 3; n++) {
                search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28, way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(way, Is.Not.Empty);
        }
    }
}
