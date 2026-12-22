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
    /// The near top (docs/modio_spec.md 13.38.4 and 13.38.5): a seen floor leaf of another top, near the body, that the search reaches with any step.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TopsNearTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The reach of the eye in these runs.</summary>
        const float REACH = 20f;

        /// <summary>The floor of the body: 6 m across, 1 m high, ahead 0 to 5.</summary>
        internal static readonly float[] START = { 0f, 0f, 2.5f, 6f, 1f, 5f };

        /// <summary>A floor level with the start, with a gap of 1.5 m: a jump away (ahead 6.5 to 9.5).</summary>
        internal static readonly float[] LEVEL = { 0f, 0f, 8f, 6f, 1f, 3f };

        /// <summary>A floor 1 m under the start, with a gap of 1.5 m: a drop away.</summary>
        static readonly float[] LOWER = { 0f, -1f, 8f, 6f, 1f, 3f };

        /// <summary>A long floor for the body, ahead 0 to 10.</summary>
        static readonly float[] LONG_START = { 0f, 0f, 5f, 6f, 1f, 10f };

        /// <summary>A floor level with the long start, with a gap of 1.5 m: 9 m from the body.</summary>
        static readonly float[] FAR = { 0f, 0f, 14f, 6f, 1f, 4f };

        /// <summary>A block of 1 m on the start: a top that is climbed to.</summary>
        internal static readonly float[] BLOCK = { 1.5f, 1f, 3.5f, 1f, 1f, 1f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 1, 2, 3, 4 and 9: which tops are stops

        [Test, Description("13.38.5 row 1: nothing seen gives no top")]
        public void Find_NothingSeen_IsFalse() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: false);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.False);
            Assert.That(goal, Is.EqualTo(Tree.NO_LEAF));
        }

        [Test, Description("13.38.5 row 2: a top level with the body, a jump away, is a stop")]
        public void Find_ALevelTopAJumpAway_IsAStop() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.TopKey(leaf: goal), Is.Not.EqualTo(rig.Tree.TopKey(leaf: rig.Body)));
            Assert.That(rig.Trail.ViewWay.Count, Is.GreaterThan(0));
        }

        [Test, Description("13.57: the way of a trip takes the place of the steps that were in the way")]
        public void Trip_WithStepsInTheWay_PutsTheWayToTheTopInTheirPlace() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            var way = new List<Step> { new Step(move: CellMove.Drop, leaf: rig.Body, length: 0f) };
            Assert.That(rig.Tops.Trip(leaf: rig.Body, way: way), Is.True);
            Assert.That(way.Count, Is.EqualTo(rig.Trail.ViewWay.Count));
            Assert.That(way[0].Move, Is.EqualTo(rig.Trail.ViewWay[0].Move));
            Assert.That(way[0].Leaf, Is.EqualTo(rig.Trail.ViewWay[0].Leaf));
        }

        [Test, Description("13.38.5 row 3: a lower top that the search reaches by a drop is a stop, with no new drop limit")]
        public void Find_ALowerTopByADrop_IsAStop() {
            using var rig = new Rig(boxes: Of(START, LOWER), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.LowUp(leaf: goal), Is.LessThan(rig.Tree.LowUp(leaf: rig.Body)));
        }

        [Test, Description("13.38.5 row 4: leaves of the top of the body are not a stop")]
        public void Find_OnlyTheTopOfTheBody_IsFalse() {
            using var rig = new Rig(boxes: Of(LONG_START), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        [Test, Description("13.38.5 row 9: a top over NEAR_TOP from the body is not a stop, though the search reaches it")]
        public void Find_ATopFartherThanNear_IsFalse() {
            using var rig = new Rig(boxes: Of(LONG_START, FAR), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        [Test, Description("13.38.5 row 9: the stop is never farther than NEAR_TOP across and ahead")]
        public void Find_AStop_IsNotFartherThanNear() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            rig.Tree.Stand(leaf: rig.Body, x: out float body_x, z: out float body_z);
            rig.Tree.Stand(leaf: goal, x: out float top_x, z: out float top_z);
            float far = (float)Math.Sqrt(((top_x - body_x) * (top_x - body_x)) + ((top_z - body_z) * (top_z - body_z)));
            Assert.That(far, Is.LessThanOrEqualTo(Tops.NEAR_TOP));
        }

        [Test, Description("a top with a climb step is still a stop (as before)")]
        public void Find_ABlockToClimb_IsAStop() {
            using var rig = new Rig(boxes: Of(START, BLOCK), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.LowUp(leaf: goal), Is.GreaterThan(rig.Tree.LowUp(leaf: rig.Body)));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 5 and 6: the marks

        [Test, Description("13.38.5 row 5: a top that is stood in is not a stop again")]
        public void Find_AStoodTop_IsNotTheStopAgain() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int first), Is.True);
            rig.Trail.Stood.Set(leaf: first);
            rig.Tops.Find(leaf: rig.Body, goal: out int second);
            Assert.That(second, Is.Not.EqualTo(first));
        }

        [Test, Description("13.38.5 row 5: a top that is done is not a stop again")]
        public void Find_ADoneTop_IsNotTheStopAgain() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int first), Is.True);
            rig.Trail.Done.Set(leaf: first);
            rig.Tops.Find(leaf: rig.Body, goal: out int second);
            Assert.That(second, Is.Not.EqualTo(first));
        }

        [Test, Description("13.38.5 row 5: a top that is blocked is not a stop again")]
        public void Find_ABlockedTop_IsNotTheStopAgain() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int first), Is.True);
            rig.Trail.Blocked.Set(leaf: first);
            rig.Tops.Find(leaf: rig.Body, goal: out int second);
            Assert.That(second, Is.Not.EqualTo(first));
        }

        [Test, Description("13.38.5 row 6: when the way to the stop fails, the leaf is blocked for the run")]
        public void Fail_AfterATrip_BlocksTheTopLeaf() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            var way = new List<Step>();
            Assert.That(rig.Tops.Trip(leaf: rig.Body, way: way), Is.True);
            Assert.That(way.Count, Is.GreaterThan(0));
            int top = rig.Tops.Leaf;
            rig.Tops.Fail();
            Assert.That(rig.Trail.Blocked.Has(leaf: top), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 7 and 8: the guide

        [Test, Description("13.38.5 row 7: with no want, no top is taken")]
        public void Next_NotWanting_ALevelTopIsNotTaken() {
            Guide guide = GuideMindTests.Build(boxes: Of(START, LEVEL), mind: new StubMind(), home_known: false);
            GuideMindTests.first(guide: guide);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test, Description("13.38.5 row 8: with Home seen, the want and a level top off the line, the top is taken")]
        public void Next_WantingWithHomeSeen_ALevelTopOffTheLineIsTaken() {
            Guide guide = GuideMindTests.Build(boxes: Of(LONG_START, new float[] { 6f, 0f, 3f, 3f, 1f, 4f }), mind: GuideMindTests.wanting(), home_known: true);
            GuideMindTests.first(guide: guide);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 10 and 11: the same, and no memory

        [Test, Description("13.38.5 row 10: the same level gives the same stop")]
        public void Find_TheSameLevelTwice_GivesTheSameStop() {
            using var one = new Rig(boxes: Of(START, LEVEL), see: true);
            using var two = new Rig(boxes: Of(START, LEVEL), see: true);
            one.Tops.Find(leaf: one.Body, goal: out int first);
            two.Tops.Find(leaf: two.Body, goal: out int second);
            Assert.That(first, Is.Not.EqualTo(Tree.NO_LEAF));
            Assert.That(second, Is.EqualTo(first));
        }

        [Test, Description("13.38.5 row 11: Find makes no garbage after the first calls")]
        public void Find_AfterTheFirstCalls_MakesNoGarbage() {
            using var rig = new Rig(boxes: Of(START, LEVEL), see: true);
            for (int call = 0; call < 5; call++) {
                rig.Tops.Find(leaf: rig.Body, goal: out _);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 100; call++) {
                rig.Tops.Find(leaf: rig.Body, goal: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The boxes of the world, from the floors that are given.
        internal static float[,] Of(params float[][] floors) {
            var boxes = new float[floors.Length, 6];
            for (int at = 0; at < floors.Length; at++) {
                for (int part = 0; part < 6; part++) {
                    boxes[at, part] = floors[at][part];
                }
            }
            return boxes;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The tops over a known tree, with a body at (0.5, 1, 2.5) on the start floor.</summary>
        internal sealed class Rig : IDisposable {
            public Tree Tree { get; }
            public Trail Trail { get; }
            public Tops Tops { get; }
            public Search Search { get; }
            public int Body { get; }

            public Rig(float[,] boxes, bool see) {
                Known know = GuideMindTests.Make(boxes: boxes);
                if (see) {
                    know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                }
                Tree = know.Truth;
                var joins = new Joins(tree: Tree);
                var ways = new Ways(tree: Tree, joins: joins);
                Search = new Search(tree: Tree, table: new StepTable(tree: Tree, ways: ways), seen: know.Seen);
                var search = Search;
                Trail = new Trail(tree: Tree, known: know);
                Tops = new Tops(trail: Trail, tree: Tree, search: search);
                Body = joins.NearFloor(x: 0.5f, feet: 1f, z: 2.5f);
            }

            public void Dispose() {
            }
        }
    }
}
