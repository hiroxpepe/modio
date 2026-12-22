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
    /// Tests of the three desk levels as a whole: the different ways of the search by the seed, and what the guide keeps
    /// while the tree learns (docs/modio_spec.md 13.26 to 13.28).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideLevelTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many nodes the tree of a desk level may have.</summary>
        const int POOL = 16384;

        /// <summary>How far the eye of the guide sees, and the half angles of its view, as in the game.</summary>
        internal const float REACH = 20f, HALF_YAW = 90f, HALF_PITCH = 45f, EYE_UP = 1.6f;

        /// <summary>How many places the state is put at, how far apart along the floor (m), and how far the eye turns from one to the next (degrees).</summary>
        const int LOOK_FRAMES = 120;
        const float LOOK_STEP = 0.05f, LOOK_TURN = 15f;

        /// <summary>How many seeds a level is searched with, and the number that makes a seed from its count.</summary>
        internal const uint SEEDS = 12u, SEED_STEP = 2654435761u;

        /// <summary>One kept leaf in this many is set against the ways when the tree learns a box.</summary>
        const int CHECK_PARTS = 3;

        /// <summary>The roots that are looked at for the leaves of a level: across, up and ahead.</summary>
        const int ACROSS_FIRST = -20, ACROSS_LAST = 40, UP_FIRST = -6, UP_LAST = 20, AHEAD_FIRST = -20, AHEAD_LAST = 60;

        /// <summary>How many different ways over the tops the seeds of a level must take.</summary>
        const int WAYS_LEAST = 3;

        /// <summary>How near to the height of Home a way must end.</summary>
        const float HOME_UP = 0.6f;

        /// <summary>The block at the right of desk level 3, before Home: the height of its top and the place across that its leaves are over.</summary>
        const float BLOCK_TOP = 3.5f, BLOCK_LEFT = 1f;

        /// <summary>The height of the floor of Home of desk level 3, and how many of the seeds must go over the block.</summary>
        const float HOME_FLOOR = 5f;

        /// <summary>How many of the seeds must go over the block at the right.</summary>
        const int BLOCK_WAYS = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        static readonly int[] LEAVES = new int[Tree.LEAVES_IN_ROOT];
        static readonly Step[] KEPT_STEPS = new Step[Ways.MOST_STEPS];
        static readonly Step[] FRESH_STEPS = new Step[Ways.MOST_STEPS];
        static readonly float[] KEPT_COSTS = new float[Ways.MOST_STEPS];
        static readonly float[] FRESH_COSTS = new float[Ways.MOST_STEPS];
        static readonly int[] TOPS = new int[Ways.MOST_STEPS];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Every jump that the search may take

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The different ways, by the seed

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        public void Find_OnEachDeskLevel_WithEachSeed_GivesAWayToHome_AndTheSeedsTakeDifferentWays(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Tree tree = DeskTree(boxes: boxes);
            var joins = new Joins(tree: tree);
            var search = new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: joins)), seen: null);
            int start = joins.NearFloor(x: 0f, feet: 0f, z: 0f);
            var way = new List<Step>();
            var tops = new List<int>();
            var ways = new HashSet<string>();
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                search.Seed = seed * SEED_STEP;
                Assert.That(search.Find(leaf: start, goal_x: level.HomeX, goal_z: level.HomeZ, way: way), Is.True, "seed " + seed + " has no way to Home");
                tops.Clear();
                for (int at = 0; at < way.Count; at++) {
                    int top = tree.TopKey(leaf: way[at].Leaf);
                    if (top != 0 && (tops.Count == 0 || tops[tops.Count - 1] != top)) {
                        tops.Add(top);
                    }
                }
                Assert.That(tree.LowUp(leaf: way[way.Count - 1].Leaf), Is.EqualTo(home_feet).Within(HOME_UP), "seed " + seed + " does not end at the height of Home");
                ways.Add(string.Join(">", tops));
            }
            Assert.That(ways.Count, Is.GreaterThanOrEqualTo(WAYS_LEAST), "the seeds took " + ways.Count + " different ways over the tops");
        }

        [Test]
        public void Find_OnDeskLevelThree_WithSomeSeeds_GoesOverTheBlockAtTheRight_WithALongJumpToTheFloorOfHome() {
            DeskLevel level = DeskLevel.Of(number: 3);
            Tree tree = DeskTree(boxes: level.Boxes);
            var joins = new Joins(tree: tree);
            var search = new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: joins)), seen: null);
            int start = joins.NearFloor(x: 0f, feet: 0f, z: 0f);
            var way = new List<Step>();
            int over = 0;
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                search.Seed = seed * SEED_STEP;
                Assert.That(search.Find(leaf: start, goal_x: level.HomeX, goal_z: level.HomeZ, way: way), Is.True, "seed " + seed + " has no way to Home");
                for (int at = 1; at < way.Count; at++) {
                    tree.Stand(leaf: way[at - 1].Leaf, x: out float from_x, z: out _);
                    bool block = Math.Abs(tree.LowUp(leaf: way[at - 1].Leaf) - BLOCK_TOP) < HOME_UP && from_x > BLOCK_LEFT;
                    if (block && way[at].Move == CellMove.Jump && tree.LowUp(leaf: way[at].Leaf) > HOME_FLOOR - HOME_UP) {
                        Assert.That(isLong(tree: tree, from: way[at - 1].Leaf, land: way[at].Leaf), Is.True, "the jump from the block to the floor of Home is not a long one");
                        over++;
                        break;
                    }
                }
            }
            Assert.That(over, Is.GreaterThanOrEqualTo(BLOCK_WAYS), over + " of " + SEEDS + " seeds went over the block at the right");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide, by itself, with only what it has seen

        [TestCase(1), TestCase(2), TestCase(3)]
        [Description("13.60 rules 2 and 6: while the eye sees more and more the ways make no step, and the guide never stands still to think (G11)")]
        public void Next_WhileTheEyeSeesMore_MakesNoSteps_AndNeverThinks(int number) {
            Known know = Make(boxes: DeskLevel.Of(number: number).Boxes);
            var ways = new Ways(tree: know.Truth, joins: new Joins(tree: know.Truth));
            var guide = new Guide(known: know, table: new StepTable(tree: know.Truth, ways: ways)) { Mind = new StubMind { Seed = SEED_STEP } };
            int calls = ways.Calls, seen = 0, grew = 0;
            for (int frame = 0; frame < LOOK_FRAMES; frame++) {
                float z = frame * LOOK_STEP;
                know.Look(eye_x: 0f, eye_y: Guide.FEET + EYE_UP, eye_z: z, heading_degrees: frame * LOOK_TURN, reach: REACH, half_yaw: HALF_YAW, half_pitch: HALF_PITCH);
                guide.Next(x: 0f, y: Guide.FEET, z: z, heading: frame % 360, speed: 0f, speed_up: 0f, grounded: true, time: frame / 120.0);
                var record = new MoveRecord();
                guide.Fill(record: ref record);
                Assert.That(record.Part == 'G' && record.Code == 11, Is.False, "it thinks at frame " + frame);
                if (know.Seen.Count != seen) {
                    seen = know.Seen.Count;
                    grew++;
                }
            }
            Assert.That(ways.Calls, Is.EqualTo(calls));
            Assert.That(grew, Is.GreaterThan(5), "the eye saw more, again and again");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when the jump from a leaf to a landing is a long one (docs/modio_spec.md 13.31).</summary>
        static bool isLong(Tree tree, int from, int land) {
            tree.Stand(leaf: from, x: out float from_x, z: out float from_z);
            tree.Stand(leaf: land, x: out float to_x, z: out float to_z);
            float length = (float)Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
            return Ways.Fast(length: length, rise: tree.LowUp(leaf: land) - tree.LowUp(leaf: from));
        }

        /// <summary>What the guide knows at the start of a run: the true tree of the boxes, and a known tree with nothing in it.</summary>
        internal static Known Make(float[,] boxes) {
            Tree truth = DeskTree(boxes: boxes);
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            int low = (int)Math.Floor(low_up), high = (int)Math.Ceiling(high_up);
            var known = new Tree(
                boxes: new float[0, 6],
                low_across: (int)Math.Floor(low_across), high_across: (int)Math.Ceiling(high_across),
                low_up: low, high_up: high,
                low_ahead: (int)Math.Floor(low_ahead), high_ahead: (int)Math.Ceiling(high_ahead),
                most_nodes: POOL);
            return new Known(truth: truth, world: boxes);
        }

        /// <summary>The tree of the boxes of a desk level.</summary>
        static Tree DeskTree(float[,] boxes) {
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            return new Tree(
                boxes: boxes,
                low_across: (int)Math.Floor(low_across), high_across: (int)Math.Ceiling(high_across),
                low_up: (int)Math.Floor(low_up), high_up: (int)Math.Ceiling(high_up),
                low_ahead: (int)Math.Floor(low_ahead), high_ahead: (int)Math.Ceiling(high_ahead),
                most_nodes: POOL);
        }
    }
}
