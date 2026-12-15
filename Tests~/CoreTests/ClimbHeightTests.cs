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
    /// A climb has no top height, and its cost grows with the rise (TASK-103, §11.2.2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ClimbHeightTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor with its top at 1.0, and a wall of the size given on it, over the cells from i 2 to 4.
        static CellMap mapOf(float size) {
            return new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, size, 2f }
            });
        }

        // The floor and two pieces, one on the other, that meet.
        static CellMap stacked() {
            return new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, 1f, 2f },
                { 3.5f, 2f, 0.5f, 2f, 1f, 2f }
            });
        }

        // True when the steps from the cell (1, 1, 0) have a climb to the cell, and gives its cost.
        static bool climbs(CellMap map, int to_i, int to_k, int to_j, out double cost) {
            var steps = new CellStep[CellWay.MOST_STEPS];
            var costs = new double[CellWay.MOST_STEPS];
            int count = CellWay.Steps(map: map, i: 1, k: 1, j: 0, steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Climb && steps[n].I == to_i && steps[n].K == to_k && steps[n].J == to_j) {
                    cost = costs[n];
                    return true;
                }
            }
            cost = 0;
            return false;
        }

        // True when the steps from the cell (1, 1, 0) have any climb.
        static bool hasAnyClimb(CellMap map) {
            var steps = new CellStep[CellWay.MOST_STEPS];
            var costs = new double[CellWay.MOST_STEPS];
            int count = CellWay.Steps(map: map, i: 1, k: 1, j: 0, steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Climb) {
                    return true;
                }
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A wall 1 high: a climb that costs 1.6")]
        public void Steps_WallOneHigh_ClimbCostIs1_6() {
            Assert.That(climbs(map: mapOf(size: 1f), to_i: 2, to_k: 2, to_j: 0, cost: out double cost), Is.True);
            Assert.That(cost, Is.EqualTo(1.6).Within(0.001));
        }

        [Test, Description("A wall 2 high: a climb to k 3 that costs 2.2667")]
        public void Steps_WallTwoHigh_ClimbsToK3() {
            Assert.That(climbs(map: mapOf(size: 2f), to_i: 2, to_k: 3, to_j: 0, cost: out double cost), Is.True);
            Assert.That(cost, Is.EqualTo(2.2667).Within(0.001));
        }

        [Test, Description("A wall 3 high: a climb to k 4 that costs 2.9333")]
        public void Steps_WallThreeHigh_ClimbsToK4() {
            Assert.That(climbs(map: mapOf(size: 3f), to_i: 2, to_k: 4, to_j: 0, cost: out double cost), Is.True);
            Assert.That(cost, Is.EqualTo(2.9333).Within(0.001));
        }

        [Test, Description("Two pieces, one on the other, that meet: a climb to k 3")]
        public void Steps_TwoPiecesOneOnTheOther_ClimbsToK3() {
            Assert.That(climbs(map: stacked(), to_i: 2, to_k: 3, to_j: 0, cost: out double cost), Is.True);
            Assert.That(cost, Is.EqualTo(2.2667).Within(0.001));
        }

        [Test, Description("A rise of 1.4, over the old limit: now a climb that costs 1.8667")]
        public void Steps_RiseOverTheOldLimit_NowClimbs() {
            Assert.That(climbs(map: mapOf(size: 1.4f), to_i: 2, to_k: 2, to_j: 0, cost: out double cost), Is.True);
            Assert.That(cost, Is.EqualTo(1.8667).Within(0.001));
        }

        [Test, Description("A roof over the start cell: no room, no climb")]
        public void Steps_RoofOverTheStart_HasNoClimb() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, 2f, 2f },
                { 1.5f, 3f, 0.5f, 1f, 0.5f, 1f }
            });
            Assert.That(climbs(map: map, to_i: 2, to_k: 3, to_j: 0, cost: out _), Is.False);
        }

        [Test, Description("A wall on a corner way only: no climb")]
        public void Steps_WallOnACornerWay_HasNoClimb() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 2.5f, 1f, 1.5f, 1f, 2f, 1f }
            });
            Assert.That(climbs(map: map, to_i: 2, to_k: 3, to_j: 1, cost: out _), Is.False);
        }

        [Test, Description("A wall solid to the top of the map: no climb at all")]
        public void Steps_WallSolidToTheTopOfTheMap_HasNoClimb() {
            var map = new CellMap(low_across: 0, high_across: 6, low_up: 0, high_up: 4, low_ahead: -2, high_ahead: 4);
            map.Learn(box: new float[] { 0.5f, 0f, 0.5f, 6f, 1f, 6f });
            map.Learn(box: new float[] { 3.5f, 1f, 0.5f, 2f, 100f, 2f });
            Assert.That(hasAnyClimb(map: map), Is.False);
        }

        [Test, Description("The first piece is over the RayBox: no climb at all")]
        public void Steps_FirstPieceOverTheRayBox_HasNoClimb() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1.5f, 0.5f, 2f, 1.5f, 2f }
            });
            Assert.That(hasAnyClimb(map: map), Is.False);
        }

        [Test, Description("A roof close over the top of the wall: no climb to k 3 and none to k 4")]
        public void Steps_RoofCloseOverTheTop_HasNoClimb() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, 2f, 2f },
                { 3.5f, 3.2f, 0.5f, 2f, 1f, 2f }
            });
            Assert.That(climbs(map: map, to_i: 2, to_k: 3, to_j: 0, cost: out _), Is.False);
            Assert.That(climbs(map: map, to_i: 2, to_k: 4, to_j: 0, cost: out _), Is.False);
        }

        [Test, Description("Climbs gives the top cell 3 and the rise 2.0 for a wall 2 high")]
        public void Climbs_Wall2High_GivesTopAndRise() {
            bool climbs = CellWay.Climbs(map: mapOf(size: 2f), i: 1, k: 1, j: 0, next_i: 2, next_j: 0, height: 1f, top_k: out int top_k, rise: out float rise);
            Assert.That(climbs, Is.True);
            Assert.That(top_k, Is.EqualTo(3));
            Assert.That(rise, Is.EqualTo(2f).Within(0.001));
        }

        [Test, Description("Climbs with no wall: false, with k kept and the rise 0")]
        public void Climbs_NoWall_IsFalseWithK() {
            bool climbs = CellWay.Climbs(map: mapOf(size: 1f), i: 1, k: 1, j: 5, next_i: 2, next_j: 5, height: 1f, top_k: out int top_k, rise: out float rise);
            Assert.That(climbs, Is.False);
            Assert.That(top_k, Is.EqualTo(1));
            Assert.That(rise, Is.EqualTo(0f));
        }

        [Test, Description("RayClimbs is true, true and false for the three pieces of the old test")]
        public void RayClimbs_OnePiece_IsAsRayReaches() {
            Assert.That(mapOfPiece(bottom: 1f, size: 1f).RayClimbs(i: 2, j: 0, feet: 1f, top: 2f), Is.True);
            Assert.That(mapOfPiece(bottom: 1.45f, size: 0.5f).RayClimbs(i: 2, j: 0, feet: 1f, top: 1.95f), Is.True);
            Assert.That(mapOfPiece(bottom: 1.5f, size: 0.5f).RayClimbs(i: 2, j: 0, feet: 1f, top: 2f), Is.False);
        }

        [Test, Description("Two pieces that meet: RayClimbs is true up to 3.0")]
        public void RayClimbs_TwoPiecesThatMeet_IsTrue() {
            Assert.That(stacked().RayClimbs(i: 2, j: 0, feet: 1f, top: 3f), Is.True);
        }

        [Test, Description("Two pieces with a gap of 0.2: RayClimbs is false")]
        public void RayClimbs_TwoPiecesWithAGap_IsFalse() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, 1f, 2f },
                { 3.5f, 2.2f, 0.5f, 2f, 1f, 2f }
            });
            Assert.That(map.RayClimbs(i: 2, j: 0, feet: 1f, top: 3.2f), Is.False);
        }

        [Test, Description("Two pieces with a gap within NEAR: RayClimbs is true")]
        public void RayClimbs_TwoPiecesThatMeetWithinNear_IsTrue() {
            var map = new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, 1f, 0.5f, 2f, 1f, 2f },
                { 3.5f, 2.005f, 0.5f, 2f, 1f, 2f }
            });
            Assert.That(map.RayClimbs(i: 2, j: 0, feet: 1f, top: 3.005f), Is.True);
        }

        [Test, Description("Climbs makes no garbage")]
        public void Climbs_ManyCalls_MakeNoGarbage() {
            var map = mapOf(size: 2f);
            CellWay.Climbs(map: map, i: 1, k: 1, j: 0, next_i: 2, next_j: 0, height: 1f, top_k: out _, rise: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                CellWay.Climbs(map: map, i: 1, k: 1, j: 0, next_i: 2, next_j: 0, height: 1f, top_k: out _, rise: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor with its top at 1.0, and a piece beside it with the bottom and the size given.
        static CellMap mapOfPiece(float bottom, float size) {
            return new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, bottom, 0.5f, 2f, size, 2f }
            });
        }
    }
}
