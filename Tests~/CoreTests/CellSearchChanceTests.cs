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
    /// The search takes one way of a band by the seed of the run (docs/route_points_spec.md 5, rules D and F; TASK-085).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellSearchChanceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The goal of the maps: the cell at the far end of the straight line.</summary>
        const int GOAL_J = 14;

        /// <summary>The base cost of the least way of the two-way map (a jump); the way round costs 5.079.</summary>
        const double LEAST = 5.0;

        /// <summary>How many seeds the tests over many seeds use: a search takes about 2 ms, and a test is under 0.1 second.</summary>
        const uint SEEDS = 30u;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two ways of CellSearchDoorsTests: a jump over a gap of 3 m (cost 5.000), or a way round (cost 5.079).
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

        static int jumpsOf(IReadOnlyList<CellStep> way) {
            int jumps = 0;
            foreach (var step in way) {
                if (step.Move == CellMove.Jump) {
                    jumps++;
                }
            }
            return jumps;
        }

        // The base cost of a way from (0, 0, 0): each step is looked for in the steps of CellWay from the cell.
        static double baseCostOf(CellMap map, IReadOnlyList<CellStep> way) {
            var steps = new CellStep[CellWay.MOST_STEPS];
            var costs = new double[CellWay.MOST_STEPS];
            int i = 0, k = 0, j = 0;
            double sum = 0.0;
            foreach (var step in way) {
                int count = CellWay.Steps(map: map, i: i, k: k, j: j, steps: steps, costs: costs);
                int at = 0;
                while (at < count && !(steps[at].Move == step.Move && steps[at].I == step.I && steps[at].K == step.K && steps[at].J == step.J)) {
                    at++;
                }
                Assert.That(at, Is.LessThan(count), "a step of the way is not a step of CellWay");
                sum += costs[at];
                i = step.I;
                k = step.K;
                j = step.J;
            }
            return sum;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With a seed of 0 there is no chance: the way is the way of CellWay, step for step")]
        public void Find_WithSeedZero_IsTheWayOfBefore() {
            var map = twoWayMap();
            IReadOnlyList<CellStep> old = CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J);
            var search = new CellSearch(map: map);
            search.Seed = 0u;
            var way = new List<CellStep>();
            Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(11));
            Assert.That(jumpsOf(way: way), Is.EqualTo(1));
            for (int n = 0; n < old.Count; n++) {
                Assert.That((way[n].Move, way[n].I, way[n].K, way[n].J), Is.EqualTo((old[n].Move, old[n].I, old[n].K, old[n].J)), "step " + n);
            }
        }

        [Test, Description("The same seed gives the same way")]
        public void Find_WithTheSameSeed_GivesTheSameWay() {
            var search = new CellSearch(map: twoWayMap());
            var first = new List<CellStep>();
            var second = new List<CellStep>();
            search.Seed = 12345u;
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: first);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: second);
            Assert.That(second.Count, Is.EqualTo(first.Count));
            for (int n = 0; n < first.Count; n++) {
                Assert.That((second[n].Move, second[n].I, second[n].K, second[n].J), Is.EqualTo((first[n].Move, first[n].I, first[n].K, first[n].J)), "step " + n);
            }
        }

        [Test, Description("Over thirty seeds both ways are taken: the jump and the way round")]
        public void Find_OverThirtySeeds_TakesBothWays() {
            var search = new CellSearch(map: twoWayMap());
            var way = new List<CellStep>();
            int jump = 0, round = 0;
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                search.Seed = seed;
                Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True, $"seed {seed}");
                if (jumpsOf(way: way) == 1) {
                    jump++;
                } else {
                    round++;
                }
            }
            Assert.That(jump, Is.GreaterThanOrEqualTo(4), "ways with a jump");
            Assert.That(round, Is.GreaterThanOrEqualTo(4), "ways round");
        }

        [Test, Description("The base cost of the way is at most 1.5 times the least, for thirty seeds")]
        public void Find_WithASeed_StaysInTheBand() {
            var map = twoWayMap();
            var search = new CellSearch(map: map);
            var way = new List<CellStep>();
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                search.Seed = seed;
                search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
                Assert.That(baseCostOf(map: map, way: way), Is.LessThanOrEqualTo(LEAST * (1.0 + CellSearch.BAND) + 0.001), $"seed {seed}");
            }
        }

        [Test, Description("After one call, 3 calls with a seed make no garbage")]
        public void Find_WithASeed_MakesNoGarbage() {
            var search = new CellSearch(map: twoWayMap());
            search.Seed = 12345u;
            var way = new List<CellStep>(64);
            search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 3; n++) {
                search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(way, Is.Not.Empty);
        }

        [Test, Description("The nearest cell for a goal is found with a seed, for ten seeds")]
        public void Nearest_WithASeed_ReachesTheGoal() {
            var search = new CellSearch(map: twoWayMap());
            for (uint seed = 1u; seed <= 10u; seed++) {
                search.Seed = seed;
                Assert.That(search.Nearest(i: 0, k: 0, j: 0, goal: new ColumnGoal(j: GOAL_J), goal_i: out int goal_i, goal_j: out int goal_j), Is.True, $"seed {seed}");
                Assert.That(goal_j, Is.EqualTo(GOAL_J));
            }
        }

        [Test, Description("With a fear over the line and a seed, the only way left, a jump, is still found (rule B with TASK-084)")]
        public void Find_WithASeedAndTheLine_StillReachesTheGoal() {
            var search = new CellSearch(map: jumpOnlyMap());
            search.Doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            var way = new List<CellStep>();
            for (uint seed = 1u; seed <= 10u; seed++) {
                search.Seed = seed;
                Assert.That(search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way), Is.True, $"seed {seed}");
                Assert.That(jumpsOf(way: way), Is.EqualTo(1), $"seed {seed}");
            }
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
