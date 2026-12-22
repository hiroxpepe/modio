// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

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
    /// The way to a top leaf and not to a point (docs/modio_spec.md 13.43): a block of 1 m on a floor is a top that is reached with a run and a climb.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LeafWayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 20f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test]
        public void FindLeaf_ToTheTopOfABlockOnTheFloor_GivesAClimbAndThenOnTheTop() {
            using var rig = new Rig();
            var way = new List<Step>();
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.BlockTop, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(2));
            Assert.That(way[0].Move, Is.EqualTo(CellMove.Climb));
            Assert.That(way[way.Count - 1].Leaf, Is.EqualTo(rig.BlockTop));
            Assert.That(rig.Search.WayCost, Is.GreaterThan(0f));
        }

        [Test]
        public void FindLeaf_ToTheLeafOfTheStart_IsTrueWithNoStep() {
            using var rig = new Rig();
            var way = new List<Step>();
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Body, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(0));
        }

        [Test]
        public void FindLeaf_ToALeafThatCannotBeReached_IsFalse() {
            using var rig = new Rig();
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Far, way: null), Is.False);
        }

        [Test]
        public void FindLeaf_WhenThereIsNoWay_ClearsTheListThatWasGiven() {
            using var rig = new Rig();
            var way = new List<Step> { new Step(move: CellMove.Run, leaf: rig.Body, length: 0f) };
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Far, way: way), Is.False);
            Assert.That(way.Count, Is.EqualTo(0));
        }

        [Test]
        public void FindLeaf_WhenThereIsNoWay_AfterAWay_GivesACostOfZero() {
            using var rig = new Rig();
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.BlockTop, way: null), Is.True);
            Assert.That(rig.Search.WayCost, Is.GreaterThan(0f));
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Far, way: null), Is.False);
            Assert.That(rig.Search.WayCost, Is.EqualTo(0f));
        }

        [Test]
        public void FindLeaf_ToNoLeaf_IsFalseAndClearsTheList() {
            using var rig = new Rig();
            var way = new List<Step> { new Step(move: CellMove.Run, leaf: rig.Body, length: 0f) };
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: Tree.NO_LEAF, way: way), Is.False);
            Assert.That(way.Count, Is.EqualTo(0));
        }

        [Test]
        public void Find_ToTheTopOfTheBlock_WhenTheBlockIsTheOnlyTop_IsAStopWithAWay() {
            using var rig = new Rig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.TopKey(leaf: goal), Is.EqualTo(rig.Tree.TopKey(leaf: rig.BlockTop)));
            Assert.That(rig.Trail.ViewWay.Count, Is.GreaterThan(0));
        }

        [Test]
        public void Find_WithNoOtherTopThanTheOneOfTheBody_IsFalse() {
            using var rig = new Rig(block: false);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A floor of 5 m with a block of 1 m on it, all seen, and a floor 30 m away that is not joined.</summary>
        sealed class Rig : System.IDisposable {
            public Tree Tree { get; }
            public Trail Trail { get; }
            public Search Search { get; }
            public Tops Tops { get; }
            public int Body { get; }
            public int BlockTop { get; }
            public int Far { get; }

            public Rig(bool block = true) {
                float[,] boxes = block
                    ? new float[,] { { 0f, 1f, 2.5f, 6f, 0.5f, 5f }, { 0f, 1.5f, 4f, 1f, 1f, 1f }, { 0f, 1f, 40f, 6f, 0.5f, 5f } }
                    : new float[,] { { 0f, 1f, 2.5f, 6f, 0.5f, 5f }, { 0f, 1f, 40f, 6f, 0.5f, 5f } };
                Known know = GuideMindTests.Make(boxes: boxes);
                know.Look(eye_x: 0f, eye_y: 3.155f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                know.Look(eye_x: 0f, eye_y: 3.155f, eye_z: 40f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                Tree = know.Truth;
                var joins = new Joins(tree: Tree);
                Search = new Search(tree: Tree, table: new StepTable(tree: Tree, ways: new Ways(tree: Tree, joins: joins)), seen: know.Seen);
                Trail = new Trail(tree: Tree, known: know);
                Tops = new Tops(trail: Trail, tree: Tree, search: Search);
                Body = joins.NearFloor(x: 0f, feet: 1.5f, z: 3.3f);
                BlockTop = block ? joins.NearFloor(x: 0f, feet: 2.5f, z: 4f) : Tree.NO_LEAF;
                Far = joins.NearFloor(x: 0f, feet: 1.5f, z: 40f);
            }

            public void Dispose() {
            }
        }
    }
}
