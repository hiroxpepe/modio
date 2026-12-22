// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The rules that the tops and the edges have in one place, on the trail (docs/modio_spec.md 13.57; TASK-154): a leaf that is
    /// closed is no goal, and the way that was tried takes the place of the way that is taken.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TrailTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Closed

        [Test, Description("A leaf with no mark is not closed")]
        public void Closed_NoMark_IsFalse() {
            Trail trail = trailOf(leaf: out int leaf);
            Assert.That(trail.Closed(leaf: leaf), Is.False);
        }

        [Test, Description("A leaf that is done is closed")]
        public void Closed_Done_IsTrue() {
            Trail trail = trailOf(leaf: out int leaf);
            trail.Done.Set(leaf: leaf);
            Assert.That(trail.Closed(leaf: leaf), Is.True);
        }

        [Test, Description("A leaf that is blocked is closed")]
        public void Closed_Blocked_IsTrue() {
            Trail trail = trailOf(leaf: out int leaf);
            trail.Blocked.Set(leaf: leaf);
            Assert.That(trail.Closed(leaf: leaf), Is.True);
        }

        [Test, Description("A leaf that is only stood in or looked round is not closed: the tops and the edges ask that in their own way")]
        public void Closed_StoodInAndLookedRound_IsFalse() {
            Trail trail = trailOf(leaf: out int leaf);
            trail.Stood.Set(leaf: leaf);
            trail.Looked.Set(leaf: leaf);
            Assert.That(trail.Closed(leaf: leaf), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // TakeView

        [Test, Description("The steps that were in the way are gone, the steps of the view way are there in their order, and the view way is as it was")]
        public void TakeView_AWayWithSteps_HasTheStepsOfTheViewWayOnly() {
            Trail trail = trailOf(leaf: out _);
            trail.ViewWay.Add(new Step(move: CellMove.Run, leaf: 11, length: 0f));
            trail.ViewWay.Add(new Step(move: CellMove.Climb, leaf: 12, length: 0f));
            var way = new List<Step> { new Step(move: CellMove.Drop, leaf: 1, length: 0f), new Step(move: CellMove.Drop, leaf: 2, length: 0f), new Step(move: CellMove.Drop, leaf: 3, length: 0f) };
            trail.TakeView(way: way);
            Assert.That(way.Count, Is.EqualTo(2));
            Assert.That(way[0].Leaf, Is.EqualTo(11));
            Assert.That(way[1].Leaf, Is.EqualTo(12));
            Assert.That(way[1].Move, Is.EqualTo(CellMove.Climb));
            Assert.That(trail.ViewWay.Count, Is.EqualTo(2));
        }

        [Test, Description("An empty view way empties the way")]
        public void TakeView_AnEmptyViewWay_EmptiesTheWay() {
            Trail trail = trailOf(leaf: out _);
            var way = new List<Step> { new Step(move: CellMove.Drop, leaf: 1, length: 0f) };
            trail.TakeView(way: way);
            Assert.That(way.Count, Is.EqualTo(0));
        }

        [Test, Description("100 calls of both, after the first, make no garbage")]
        public void ClosedAndTakeView_100Times_MakeNoGarbage() {
            Trail trail = trailOf(leaf: out int leaf);
            trail.ViewWay.Add(new Step(move: CellMove.Run, leaf: 11, length: 0f));
            var way = new List<Step>(8);
            trail.Closed(leaf: leaf);
            trail.TakeView(way: way);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                trail.Closed(leaf: leaf);
                trail.TakeView(way: way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(way.Count, Is.EqualTo(1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A trail over one floor, and the floor leaf in its middle.</summary>
        static Trail trailOf(out int leaf) {
            Known know = GuideMindTests.Make(boxes: new float[,] { { 0f, 0f, 0f, 6f, 1f, 6f } });
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 0.5f, heading_degrees: 0f, reach: 20f, half_yaw: 180f, half_pitch: 80f);
            Tree tree = know.Truth;
            leaf = new Joins(tree: tree).NearFloor(x: 0.5f, feet: 1f, z: 0.5f);
            Assert.That(leaf, Is.Not.EqualTo(Tree.NO_LEAF));
            return new Trail(tree: tree, known: know);
        }
    }
}
