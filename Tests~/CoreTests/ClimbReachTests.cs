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
    /// The map gives a climb only where the RayBox touches the piece (TASK-091, §11.1.2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ClimbReachTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor with its top at 1.0, and a piece beside it with the bottom and the top given.
        static CellMap mapOf(float bottom, float size) {
            return new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, 1f, 6f },
                { 3.5f, bottom, 0.5f, 2f, size, 2f }
            });
        }

        // True when the steps from the cell have a climb to the cell.
        static bool climbs(CellMap map, int i, int k, int j, int to_i, int to_k, int to_j) {
            var steps = new CellStep[CellWay.MOST_STEPS];
            var costs = new double[CellWay.MOST_STEPS];
            int count = CellWay.Steps(map: map, i: i, k: k, j: j, steps: steps, costs: costs);
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Climb && steps[n].I == to_i && steps[n].K == to_k && steps[n].J == to_j) {
                    return true;
                }
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A piece that stands on the floor, 1.0 high: a climb")]
        public void Steps_PieceOnTheFloor_HasAClimb() {
            Assert.That(climbs(map: mapOf(bottom: 1f, size: 1f), i: 1, k: 1, j: 0, to_i: 2, to_k: 2, to_j: 0), Is.True);
        }

        [Test, Description("A piece with its bottom at 1.45, under the RayBox top 1.4675: a climb")]
        public void Steps_PieceTheRayBoxTouches_HasAClimb() {
            Assert.That(climbs(map: mapOf(bottom: 1.45f, size: 0.5f), i: 1, k: 1, j: 0, to_i: 2, to_k: 2, to_j: 0), Is.True);
        }

        [Test, Description("A piece with its bottom at 1.5, over the RayBox top 1.4675: no climb")]
        public void Steps_PieceTheRayBoxMisses_HasNoClimb() {
            Assert.That(climbs(map: mapOf(bottom: 1.5f, size: 0.5f), i: 1, k: 1, j: 0, to_i: 2, to_k: 2, to_j: 0), Is.False);
        }

        [Test, Description("RayReaches is true, true and false for the three pieces")]
        public void RayReaches_ByTheBottomOfThePiece_IsAsTheRayBox() {
            Assert.That(mapOf(bottom: 1f, size: 1f).RayReaches(i: 2, j: 0, feet: 1f, top: 2f), Is.True, "on the floor");
            Assert.That(mapOf(bottom: 1.45f, size: 0.5f).RayReaches(i: 2, j: 0, feet: 1f, top: 1.95f), Is.True, "bottom 1.45");
            Assert.That(mapOf(bottom: 1.5f, size: 0.5f).RayReaches(i: 2, j: 0, feet: 1f, top: 2f), Is.False, "bottom 1.5");
        }

        [Test, Description("Level_3, the place of the fall on the PC: no climb from the floor to the platform over it")]
        public void Steps_Level3FloorToTheFloatingPlatform_HasNoClimb() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            Assert.That(climbs(map: map, i: -6, k: 2, j: 14, to_i: -5, to_k: 3, to_j: 14), Is.False);
        }

        [Test, Description("RayReaches makes no garbage")]
        public void RayReaches_ManyCalls_MakesNoGarbage() {
            var map = mapOf(bottom: 1.45f, size: 0.5f);
            map.RayReaches(i: 2, j: 0, feet: 1f, top: 1.95f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                map.RayReaches(i: 2, j: 0, feet: 1f, top: 1.95f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
