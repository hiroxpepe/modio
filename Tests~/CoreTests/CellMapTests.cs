// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map of 1 m cubes, made from the boxes of a level (TASK-056, §11.1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellMapTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Level_1

        [Test, Description("The start: the body stands on the ground at height 0")]
        public void StandHeight_TheStartOfLevel1_IsTheGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 0), Is.EqualTo(0f));
        }

        [Test, Description("The block is a solid cell, and the body stands on its top")]
        public void Solid_TheBlockOfLevel1_IsSolidAndStoodOn() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.Solid(i: 2, k: 0, j: 3), Is.True);
            Assert.That(map.StandHeight(i: 2, k: 1, j: 3), Is.EqualTo(1f));
        }

        [Test, Description("The gap has no ground; the small ground after it is at -0.25")]
        public void StandHeight_TheGapOfLevel1_HasNoGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 9), Is.Null);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 10), Is.Null);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 12), Is.EqualTo(-0.25f));
        }

        [Test, Description("Home (z 28.75) is on the ground at height 0")]
        public void StandHeight_TheHomeOfLevel1_IsTheGround() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandHeight(i: 0, k: 0, j: 28), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Level_3

        [Test, Description("The top of the block is 1; the high ground is 1.5")]
        public void StandHeight_TheBlockAndTheHighGroundOfLevel3() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            Assert.That(map.StandHeight(i: -1, k: 1, j: 2), Is.EqualTo(1f));
            Assert.That(map.StandHeight(i: -3, k: 2, j: 5), Is.EqualTo(1.5f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // A small error on the boxes (TASK-060)

        [Test, Description("A box read from a scene may be off by 0.000002: the body still stands at the start of Level_2")]
        public void StandHeight_WithASmallErrorOnTheBoxes_IsTheSame() {
            foreach (float error in new[] { -0.000002f, 0.000002f }) {
                var map = new CellMap(boxes: withError(boxes: DeskLevel.Of(number: 2).Boxes, error: error));
                float? height = map.StandHeight(i: 0, k: 0, j: 0);
                Assert.That(height, Is.Not.Null, "error " + error);
                Assert.That(height!.Value, Is.EqualTo(0f).Within(0.001f), "error " + error);
            }
        }

        [TestCase(-0.000002f), TestCase(0.000002f), Description("With the same small error, the way through Level_2 has the same number of steps")]
        public void Find_WithASmallErrorOnTheBoxes_FindsTheSameWay(float error) {
            int steps = CellWay.Find(map: new CellMap(boxes: DeskLevel.Of(number: 2).Boxes), i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28).Count;
            Assert.That(steps, Is.GreaterThan(0));
            var map = new CellMap(boxes: withError(boxes: DeskLevel.Of(number: 2).Boxes, error: error));
            Assert.That(CellWay.Find(map: map, i: 0, k: 0, j: 0, goal_i: 0, goal_j: 28).Count, Is.EqualTo(steps));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The edge of a box (found on the PC, 2026-12-12)

        [Test, Description("With the middle of a cell on the edge of a ground, the place to stand at is 0.25 in from the edge: the body came down on the edge and fell off")]
        public void StandPlace_WithTheMiddleOnTheEdgeOfABox_IsInFromTheEdge() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.StandPlace(i: -1, k: 0, j: 12, x: out float x, z: out float z), Is.EqualTo(-0.25f));
            Assert.That(x, Is.EqualTo(-0.25f).Within(0.001f));
            Assert.That(z, Is.EqualTo(12.5f).Within(0.001f));
            Assert.That(map.StandPlace(i: 0, k: 0, j: 12, x: out x, z: out z), Is.EqualTo(-0.25f));
            Assert.That(x, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(map.StandPlace(i: -2, k: 0, j: 12, x: out x, z: out z), Is.Null);
        }

        [Test, Description("A cell with its middle on the edge of a block is solid; over it, the place to stand at is in from the edge")]
        public void Solid_WithTheMiddleOnTheEdgeOfABox_IsSolid() {
            var map = new CellMap(boxes: new float[,] { { 0f, -0.5f, 0f, 9f, 0.5f, 9f }, { 1f, 0f, 0.5f, 1f, 1f, 1f } });
            Assert.That(map.Solid(i: 0, k: 0, j: 0), Is.True);
            Assert.That(map.Solid(i: 1, k: 0, j: 0), Is.True);
            Assert.That(map.StandPlace(i: 0, k: 1, j: 0, x: out float x, z: out float z), Is.EqualTo(1f));
            Assert.That(x, Is.EqualTo(0.75f).Within(0.001f));
            Assert.That(map.StandPlace(i: 1, k: 1, j: 0, x: out x, z: out z), Is.EqualTo(1f));
            Assert.That(x, Is.EqualTo(1.25f).Within(0.001f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // A straight run (TASK-063)

        [Test, Description("On one ground a straight line is open; over the gap of Level_1 it is not")]
        public void Open_OnAGroundAndOverAGap() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.Open(from_x: 0.5f, from_z: 0.5f, from_height: 0f, to_x: 0.5f, to_z: 1.5f, step: 0.3f), Is.True);
            Assert.That(map.Open(from_x: 0.5f, from_z: 8.5f, from_height: 0f, to_x: 0.5f, to_z: 9.5f, step: 0.3f), Is.False);
        }

        [Test, Description("A corner way over a place with no ground under it is not open")]
        public void Open_ACornerWayOverNoGround_IsNotOpen() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            Assert.That(map.Open(from_x: 1.5f, from_z: 8.5f, from_height: 0f, to_x: 2.5f, to_z: 9.5f, step: 0.3f), Is.False);
            Assert.That(map.Open(from_x: 2.5f, from_z: 8.5f, from_height: 0f, to_x: 2.5f, to_z: 9.5f, step: 0.3f), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The boxes, with the error added to every number.
        static float[,] withError(float[,] boxes, float error) {
            var with = (float[,])boxes.Clone();
            for (int n = 0; n < with.GetLength(0); n++) {
                for (int part = 0; part < with.GetLength(1); part++) {
                    with[n, part] += error;
                }
            }
            return with;
        }
    }
}
