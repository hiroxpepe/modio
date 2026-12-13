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
    /// The search takes the goal cell with the least score (TASK-088, docs/route_points_spec.md 5, Edge-2 to Edge-5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellSearchBestTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The near goal cell and the far goal cell of the floor.</summary>
        const int NEAR_J = 2, FAR_J = 6;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor of one cell across and seven ahead, with the body at the first cell.
        static CellMap floor() {
            return new CellMap(boxes: new float[,] {
                { 0.5f, -0.5f, 3.5f, 1f, 0.5f, 7f }
            });
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        // The goal: the near cell and the far cell.
        sealed class TwoGoal : ICellGoal {
            public bool IsGoal(int i, int k, int j) {
                return i == 0 && (j == NEAR_J || j == FAR_J);
            }
        }

        // The goal: no cell.
        sealed class NoGoal : ICellGoal {
            public bool IsGoal(int i, int k, int j) {
                return false;
            }
        }

        // The score is the cost: the nearest cell is the least.
        sealed class CostScore : ICellScore {
            public double Of(int i, int k, int j, double cost) {
                return cost;
            }
        }

        // The score is the cost turned the other way round: the far cell is the least.
        sealed class FarScore : ICellScore {
            public double Of(int i, int k, int j, double cost) {
                return -cost;
            }
        }

        // The same score for all cells.
        sealed class FlatScore : ICellScore {
            public double Of(int i, int k, int j, double cost) {
                return 0.0;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With the cost as the score the near goal cell is taken")]
        public void Best_WithTheCostAsTheScore_TakesTheNearCell() {
            var search = new CellSearch(map: floor());
            Assert.That(search.Best(i: 0, k: 0, j: 0, goal: new TwoGoal(), score: new CostScore(), goal_i: out int gi, goal_j: out int gj), Is.True);
            Assert.That(gi, Is.EqualTo(0));
            Assert.That(gj, Is.EqualTo(NEAR_J));
        }

        [Test, Description("With the cost turned the other way round as the score the far goal cell is taken")]
        public void Best_WithTheCostTurnedRound_TakesTheFarCell() {
            var search = new CellSearch(map: floor());
            Assert.That(search.Best(i: 0, k: 0, j: 0, goal: new TwoGoal(), score: new FarScore(), goal_i: out int gi, goal_j: out int gj), Is.True);
            Assert.That(gi, Is.EqualTo(0));
            Assert.That(gj, Is.EqualTo(FAR_J));
        }

        [Test, Description("With the same score for all the cells the nearest is taken")]
        public void Best_WithTheSameScore_TakesTheNearestCell() {
            var search = new CellSearch(map: floor());
            Assert.That(search.Best(i: 0, k: 0, j: 0, goal: new TwoGoal(), score: new FlatScore(), goal_i: out int gi, goal_j: out int gj), Is.True);
            Assert.That(gj, Is.EqualTo(NEAR_J));
        }

        [Test, Description("With no goal cell the answer is false")]
        public void Best_WithNoGoalCell_IsFalse() {
            var search = new CellSearch(map: floor());
            Assert.That(search.Best(i: 0, k: 0, j: 0, goal: new NoGoal(), score: new CostScore(), goal_i: out int gi, goal_j: out int gj), Is.False);
        }

        [Test, Description("The search for the best cell makes no garbage after the first call")]
        public void Best_AfterTheFirstCall_MakesNoGarbage() {
            var search = new CellSearch(map: floor());
            var goal = new TwoGoal();
            var score = new FarScore();
            int gi = 0, gj = 0;
            for (int n = 0; n < 50; n++) {
                search.Best(i: 0, k: 0, j: 0, goal: goal, score: score, goal_i: out gi, goal_j: out gj);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 200; n++) {
                search.Best(i: 0, k: 0, j: 0, goal: goal, score: score, goal_i: out gi, goal_j: out gj);
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
