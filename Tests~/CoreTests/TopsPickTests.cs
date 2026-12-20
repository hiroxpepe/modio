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
    /// The pick of the stop by the seed among the near tops (docs/modio_spec.md 13.38.8 and 13.38.9).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TopsPickTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many seeds are tried.</summary>
        const uint SEEDS = 60u;

        /// <summary>A floor level with the start on the other side, a jump away (across 4.5 to 7.5).</summary>
        static readonly float[] SIDE = { 6f, 0f, 2.5f, 3f, 1f, 5f };

        /// <summary>A floor level with the start, the first leaf of it at a cost between 1.5 and 2 times the cost of the block.</summary>
        static readonly float[] FAR_LEVEL = { 0f, 0f, 8f, 6f, 1f, 3f };

        /// <summary>A block of 1 m near the edge of the start, whose climb costs a part of the level top that the band holds (13.47).</summary>
        static readonly float[] BLOCK_EDGE = { 1.5f, 1f, 5.75f, 1f, 1f, 1f };

        /// <summary>A block of 1 m at the far side of the start, so that a climb to it costs near the level top (13.44).</summary>
        static readonly float[] BLOCK_FAR = { 1.5f, 1f, 4.5f, 1f, 1f, 1f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 1, 2, 3 and 4: which tops can be the stop

        [Test, Description("13.38.9 row 1: one near top, with many leaves, is the same stop top for every seed")]
        public void Find_OneNearTop_IsTheSameTopForEverySeed() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL), see: true);
            HashSet<int> tops = stops(rig: rig);
            Assert.That(tops.Count, Is.EqualTo(1));
        }

        [Test, Description("13.38.9 row 2: two near tops of a like cost are both a stop for some seed")]
        public void Find_TwoNearTopsOfALikeCost_AreBothAStop() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, BLOCK_EDGE, FAR_LEVEL), see: true);
            rig.Search.Seed = 0u;
            rig.Tops.Find(leaf: rig.Body, goal: out int near);
            float near_cost = rig.Search.WayCost;
            rig.Search.Find(leaf: rig.Body, goal_x: 0.5f, goal_z: 7.25f, way: null);
            float ratio = rig.Search.WayCost / near_cost;
            Assert.That(ratio, Is.GreaterThan(1f + Search.BAND).And.LessThan(Tops.NEAR_BAND), "the premise: the cost of the level top is over what the jitter of the seed can reach and in the band");
            Dictionary<int, int> times = stopTimes(rig: rig);
            Assert.That(times.Count, Is.EqualTo(2), "the tops that were the stop");
            foreach (int count in times.Values) {
                Assert.That(count, Is.GreaterThanOrEqualTo((int)(SEEDS * 4u / 10u)), "each of the two is the stop for 4 in 10 seeds at least");
            }
        }

        [Test, Description("13.38.9 row 3: Several keeps the goals of a cost over the band out (the level top, a jump of 5 m, costs 2.45 and the block 2.63: a band of 1 gives one, a band of 2 gives two)")]
        public void Several_AGoalOverTheBand_IsNotInTheList() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.BLOCK, TopsNearTests.LEVEL), see: true);
            rig.Search.Seed = 0u;
            var list = new int[Tops.NEAR_MOST];
            Assert.That(rig.Search.Several(leaf: rig.Body, goal: new NewTop(rig: rig), band: 1f, goals: list, count: out int narrow), Is.True);
            Assert.That(narrow, Is.EqualTo(1));
            Assert.That(rig.Search.Several(leaf: rig.Body, goal: new NewTop(rig: rig), band: 2f, goals: list, count: out int wide), Is.True);
            Assert.That(wide, Is.EqualTo(2));
        }

        [Test, Description("13.38.9 row 4: more near tops than NEAR_MOST: no error, and at most NEAR_MOST tops are a stop")]
        public void Find_MoreNearTopsThanTheList_GivesAtMostTheListOfStops() {
            var floors = new List<float[]> { TopsNearTests.START };
            foreach (float ahead in new[] { 0.5f, 3.5f, 4.5f }) {
                for (int across = 0; across < 6; across++) {
                    floors.Add(new[] { -2.5f + across, 1f, ahead, 1f, 1f, 1f });
                }
            }
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(floors.ToArray()), see: true);
            HashSet<int> tops = stops(rig: rig);
            Assert.That(tops.Count, Is.GreaterThan(2));
            Assert.That(tops.Count, Is.LessThanOrEqualTo(Tops.NEAR_MOST));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 5, 6 and 7: the seed and the number of stops

        [Test, Description("13.38.9 row 5: the same seed, the same level, the same number of stops give the same stop")]
        public void Find_TheSameSeedOnTheSameLevel_GivesTheSameStop() {
            using var one = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            using var two = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                one.Search.Seed = seed;
                two.Search.Seed = seed;
                one.Tops.Find(leaf: one.Body, goal: out int first);
                two.Tops.Find(leaf: two.Body, goal: out int second);
                Assert.That(second, Is.EqualTo(first), "seed " + seed);
            }
        }

        [Test, Description("13.38.9 row 6: one more stop moves the pick, so the stop may differ for the same seed")]
        public void Find_OneMoreStop_MovesThePick() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            bool moved = false;
            for (uint seed = 1u; seed <= SEEDS && !moved; seed++) {
                using var more = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
                rig.Search.Seed = seed;
                more.Search.Seed = seed;
                rig.Tops.Find(leaf: rig.Body, goal: out int first);
                more.Tops.Choose(goal: first);
                more.Tops.Reset();
                Assert.That(more.Tops.Stops, Is.EqualTo(1), "Choose counts a stop");
                more.Tops.Find(leaf: more.Body, goal: out int second);
                moved = rig.Tree.TopKey(leaf: first) != more.Tree.TopKey(leaf: second);
            }
            Assert.That(moved, Is.True);
        }

        [Test, Description("13.38.9 row 7: seed 0 gives the nearest top (the first of Several), as step 1")]
        public void Find_SeedZero_IsTheNearestTop() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.BLOCK, TopsNearTests.LEVEL), see: true);
            rig.Search.Seed = 0u;
            var list = new int[Tops.NEAR_MOST];
            Assert.That(rig.Search.Several(leaf: rig.Body, goal: new NewTop(rig: rig), band: 2f, goals: list, count: out int count), Is.True);
            Assert.That(count, Is.EqualTo(2), "the level top and the block are near");
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.TopKey(leaf: goal), Is.EqualTo(rig.Tree.TopKey(leaf: list[0])), "the cheapest of the two");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Rows 8, 9 and 10: the marks, with a seed

        [Test, Description("13.38.9 row 8: with a seed, a leaf that is stood in, done or blocked is never the stop")]
        public void Find_WithASeed_MarkedLeavesAreNeverTheStop() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            rig.Search.Seed = 7u;
            rig.Tops.Find(leaf: rig.Body, goal: out int first);
            rig.Trail.Stood.Set(leaf: first);
            rig.Trail.Done.Set(leaf: first);
            rig.Trail.Blocked.Set(leaf: first);
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                rig.Search.Seed = seed;
                rig.Tops.Find(leaf: rig.Body, goal: out int goal);
                Assert.That(goal, Is.Not.EqualTo(first), "seed " + seed);
            }
        }

        [Test, Description("13.38.9 row 9: with a seed, the top of the body is never the stop")]
        public void Find_WithASeed_TheTopOfTheBodyIsNeverTheStop() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            int own = rig.Tree.TopKey(leaf: rig.Body);
            foreach (int key in stops(rig: rig)) {
                Assert.That(key, Is.Not.EqualTo(own));
            }
        }

        [Test, Description("13.38.9 row 10: the leaf of a way that failed is blocked, and the next call picks another top")]
        public void Fail_AfterATripWithASeed_TheNextCallGivesAnotherLeaf() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            rig.Search.Seed = 5u;
            var way = new List<Modio.Core.Route.Step>();
            Assert.That(rig.Tops.Trip(leaf: rig.Body, way: way), Is.True);
            int top = rig.Tops.Leaf;
            rig.Tops.Fail();
            Assert.That(rig.Trail.Blocked.Has(leaf: top), Is.True);
            rig.Tops.Reset();
            rig.Tops.Find(leaf: rig.Body, goal: out int next);
            Assert.That(next, Is.Not.EqualTo(top));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Row 11: no memory

        [Test, Description("13.38.9 row 11: Find with a seed makes no garbage after the first calls")]
        public void Find_WithASeed_AfterTheFirstCalls_MakesNoGarbage() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, SIDE), see: true);
            for (uint call = 1u; call <= 5u; call++) {
                rig.Search.Seed = call;
                rig.Tops.Find(leaf: rig.Body, goal: out _);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (uint call = 1u; call <= 100u; call++) {
                rig.Search.Seed = call;
                rig.Tops.Find(leaf: rig.Body, goal: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A goal for the test of Several: a seen floor leaf of a top that has not been taken, other than the top of the body.</summary>
        sealed class NewTop : Modio.Core.Route.IGoal {
            readonly TopsNearTests.Rig _rig;
            readonly HashSet<int> _taken = new HashSet<int>();

            public NewTop(TopsNearTests.Rig rig) {
                _rig = rig;
                _taken.Add(rig.Tree.TopKey(leaf: rig.Body));
            }

            public bool IsGoal(int leaf) {
                return _rig.Tree.Floor(leaf: leaf) && _rig.Trail.SeenMiddle(leaf: leaf) && _taken.Add(_rig.Tree.TopKey(leaf: leaf));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The top numbers of the stops that the seeds from 1 up give.
        static HashSet<int> stops(TopsNearTests.Rig rig) {
            return new HashSet<int>(stopTimes(rig: rig).Keys);
        }

        // For each top number, for how many of the seeds from 1 up it is the stop.
        static Dictionary<int, int> stopTimes(TopsNearTests.Rig rig) {
            var times = new Dictionary<int, int>();
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                rig.Search.Seed = seed;
                if (rig.Tops.Find(leaf: rig.Body, goal: out int goal)) {
                    int key = rig.Tree.TopKey(leaf: goal);
                    times[key] = times.TryGetValue(key, out int have) ? have + 1 : 1;
                }
            }
            return times;
        }
    }
}
