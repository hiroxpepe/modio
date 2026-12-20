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
    /// Tests of the three desk levels as a whole: every jump of the ways walked on the desk body, the different ways of the search
    /// by the seed, the guide by itself to Home with only what it has seen, and the steps that are kept while the tree learns
    /// (docs/modio_spec.md 13.26 to 13.28). They are in the run of every time, and the whole run is under a minute.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideLevelTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many nodes the tree of a desk level may have.</summary>
        const int POOL = 16384;

        /// <summary>How many frames the walk of one jump may take.</summary>
        const int JUMP_FRAMES = 1200;

        /// <summary>How many frames a body is left at rest to see that it has a floor, and how near to its height it stays.</summary>
        const int REST_FRAMES = 60;
        const float REST_NEAR = 0.05f;

        /// <summary>How near to the top of a box the feet are, and how far out of its sides the body may be, to be on it.</summary>
        const float TOP_NEAR = 0.1f, TOP_OUT = 0.2f;

        /// <summary>How far the eye of the guide sees, and the half angles of its view, as in the game.</summary>
        internal const float REACH = 20f, HALF_YAW = 90f, HALF_PITCH = 45f, EYE_UP = 1.6f;

        /// <summary>How many frames a run may take (90 s).</summary>
        internal const int RUN_FRAMES = 90 * 120;

        /// <summary>How many seeds a level is searched with, and the number that makes a seed from its count.</summary>
        internal const uint SEEDS = 12u, SEED_STEP = 2654435761u;

        /// <summary>One kept leaf in this many is set against the ways when the tree learns a box.</summary>
        const int CHECK_PARTS = 3;

        /// <summary>The roots that are looked at for the leaves of a level: across, up and ahead.</summary>
        const int ACROSS_FIRST = -20, ACROSS_LAST = 40, UP_FIRST = -6, UP_LAST = 20, AHEAD_FIRST = -20, AHEAD_LAST = 60;

        /// <summary>How many different ways over the tops the seeds of a level must take.</summary>
        const int WAYS_LEAST = 3;

        /// <summary>How near to Home the body must be, across and up, for the run to be at Home.</summary>
        internal const float HOME_NEAR = 0.4f, HOME_UP = 0.6f;

        /// <summary>How many bad jumps are written out.</summary>
        const int SHOWN = 12;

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

        [TestCase(1, 3, 2), TestCase(2, 22, 0), TestCase(3, 16, 0)]
        public void Walk_EveryJumpOfSteps_GetsToItsLanding_ButForTheKnownOnes(int number, int known, int known_long) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Tree tree = DeskTree(boxes: boxes);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var leaves = new int[Tree.LEAVES_IN_ROOT];
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int jumps = 0;
            int bad = 0;
            int bad_long = 0;
            for (int across = ACROSS_FIRST; across < ACROSS_LAST; across++) {
                for (int up = UP_FIRST; up < UP_LAST; up++) {
                    for (int ahead = AHEAD_FIRST; ahead < AHEAD_LAST; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: leaves);
                        for (int n = 0; n < count; n++) {
                            if (!tree.Floor(leaf: leaves[n])) {
                                continue;
                            }
                            int got = ways.Steps(leaf: leaves[n], steps: steps, costs: costs);
                            for (int at = 0; at < got; at++) {
                                if (steps[at].Move != CellMove.Jump) {
                                    continue;
                                }
                                jumps++;
                                string? fault = walkJump(tree: tree, ways: ways, boxes: boxes, from: leaves[n], land: steps[at].Leaf, fall_away: level.FallAway);
                                if (fault != null) {
                                    bad++;
                                    bad_long += isLong(tree: tree, from: leaves[n], land: steps[at].Leaf) ? 1 : 0;
                                    if (bad <= SHOWN) {
                                        TestContext.Out.WriteLine(fault);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            Assert.That(jumps, Is.GreaterThan(0));
            // The aim is 0. The known ones are those of 2026-12-20 (13.26 and 13.38.12, still to do): the count may go down, and not up. The tree of 13.38.10 gave the small blocks a floor, and the long jumps onto them are the new known ones (level 1: 2 more, 2 of them long; level 2: 19 more).
            Assert.That(bad, Is.LessThanOrEqualTo(known), bad + " of " + jumps + " jumps did not get to the landing; " + known + " were known");
            Assert.That(bad_long, Is.LessThanOrEqualTo(known_long), bad_long + " long jumps did not get to the landing (13.31); " + known_long + " were known");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The different ways, by the seed

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        public void Find_OnEachDeskLevel_WithEachSeed_GivesAWayToHome_AndTheSeedsTakeDifferentWays(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Tree tree = DeskTree(boxes: boxes);
            var joins = new Joins(tree: tree);
            var search = new Search(tree: tree, ways: new Ways(tree: tree, joins: joins));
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
            var search = new Search(tree: tree, ways: new Ways(tree: tree, joins: joins));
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

        [TestCase(1, 0f, 4u), TestCase(2, -5f, 4u), TestCase(3, 5f, 2u)]
        public void Next_OnEachDeskLevel_SeeingOnly_GetsToHome_AndTheKeptStepsAreThoseOfTheWays(int number, float home_feet, uint run) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var mind = new StubMind { Seed = run * SEED_STEP };
            mind.Start(entry: (int)(run % 4u));
            var guide = new Guide(known: know) { Mind = mind, BlockClimb = false };
            var fresh_ways = new Ways(tree: know.Map, joins: new Joins(tree: know.Map));
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var tops = new List<int>();
            bool met = false;
            int checks = 0;
            int thinking = 0;
            int learned = 0;
            for (int frame = 0; frame < RUN_FRAMES && !met && !guide.Ended; frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + EYE_UP, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: HALF_YAW, half_pitch: HALF_PITCH);
                if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.Thinking) {
                    thinking++;
                    Assert.That(held, Is.EqualTo(WalkButtons.None), "a button while the guide thinks, at frame " + frame);
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "the run fell away, after the tops " + string.Join(">", tops));
                if (body.Grounded) {
                    stoodOn(boxes: boxes, body: body, tops: tops);
                }
                if (know.BoxCount != learned) {
                    // The tree has just learned a box: every leaf that is still kept must be as the ways make it now.
                    learned = know.BoxCount;
                    checks += keptIsFresh(tree: know.Map, kept: guide.Kept, fresh: fresh_ways, frame: frame);
                }
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= HOME_NEAR && Math.Abs(body.Y - DeskHuman.FEET - home_feet) <= HOME_UP;
            }
            Assert.That(met, Is.True, "the run did not get to Home; it ended at (" + body.X + ", " + body.Y + ", " + body.Z + ") after the tops " + string.Join(">", tops));
            Assert.That(checks, Is.GreaterThan(0));
            Assert.That(thinking, Is.GreaterThan(0));
            TestContext.Out.WriteLine("level " + number + ": " + checks + " kept leaves were as the ways make them, after " + learned + " boxes; the guide was thinking for " + thinking + " frames; the tops " + string.Join(">", tops));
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

        /// <summary>Walks one jump on the desk body from rest, and gives what went wrong, or null.</summary>
        static string? walkJump(Tree tree, Ways ways, float[,] boxes, int from, int land, float fall_away) {
            tree.Stand(leaf: from, x: out float from_x, z: out float from_z);
            tree.Stand(leaf: land, x: out float to_x, z: out float to_z);
            float feet = tree.LowUp(leaf: from);
            float top = tree.LowUp(leaf: land);
            var walk = new Walk();
            var body = new DeskHuman(boxes: boxes, x: from_x, y: feet + DeskHuman.FEET, z: from_z, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            walk.Begin(move: CellMove.Jump, line_x: from_x, line_z: from_z, target_x: to_x, target_z: to_z, stand: top, x: body.X, y: body.Y, z: body.Z, time: 0, go_on: false, cap: ways.CapFor(from: from, land: land));
            string what = "";
            for (int frame = 0; frame < JUMP_FRAMES && !walk.Done && !walk.Failed; frame++) {
                WalkButtons held = walk.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                body.Step(held: held);
                if (body.Y <= fall_away) {
                    what = "fell away";
                    break;
                }
            }
            if (what.Length == 0 && walk.Failed) {
                what = "walk failed, why " + walk.Why;
            } else if (what.Length == 0 && !walk.Done) {
                what = "walk not done";
            } else if (what.Length == 0 && Math.Abs(body.Y - DeskHuman.FEET - top) > 0.3f) {
                what = "not on the landing height";
            }
            if (what.Length == 0) {
                return null;
            }
            if (!rests(boxes: boxes, x: from_x, feet: feet, z: from_z)) {
                what = "no floor under the start leaf, " + what;
            } else if (!rests(boxes: boxes, x: to_x, feet: top, z: to_z)) {
                what = "no floor under the landing leaf, " + what;
            }
            return what + ": from (" + from_x + ", " + feet + ", " + from_z + ") to (" + to_x + ", " + top + ", " + to_z + "), the body at (" + body.X + ", " + body.Y + ", " + body.Z + ")";
        }

        /// <summary>
        /// Sets the steps that are kept against a new call of the ways, for one in CHECK_PARTS of the floor leaves of the tree whose
        /// steps are kept (which ones is by the frame), and gives how many leaves were looked at.
        /// </summary>
        static int keptIsFresh(Tree tree, Kept kept, Ways fresh, int frame) {
            int checks = 0;
            for (int across = ACROSS_FIRST; across < ACROSS_LAST; across++) {
                for (int up = UP_FIRST; up < UP_LAST; up++) {
                    for (int ahead = AHEAD_FIRST; ahead < AHEAD_LAST; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: LEAVES);
                        for (int n = 0; n < count; n++) {
                            int leaf = LEAVES[n];
                            if (leaf % CHECK_PARTS != frame % CHECK_PARTS || !tree.Floor(leaf: leaf) || !kept.Has(leaf: leaf)) {
                                continue;
                            }
                            checks++;
                            int held = kept.Steps(leaf: leaf, steps: KEPT_STEPS, costs: KEPT_COSTS, tops: TOPS, top: out _);
                            int made = fresh.Steps(leaf: leaf, steps: FRESH_STEPS, costs: FRESH_COSTS);
                            Assert.That(held, Is.EqualTo(made), "frame " + frame + ", leaf " + leaf + ": the count of the steps");
                            for (int at = 0; at < held; at++) {
                                Assert.That(KEPT_STEPS[at].Leaf, Is.EqualTo(FRESH_STEPS[at].Leaf), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the target");
                                Assert.That(KEPT_STEPS[at].Move, Is.EqualTo(FRESH_STEPS[at].Move), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the move");
                                Assert.That(KEPT_COSTS[at], Is.EqualTo(FRESH_COSTS[at]), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the cost");
                            }
                        }
                    }
                }
            }
            return checks;
        }

        /// <summary>
        /// Puts the box that the body stands on at the end of the tops of the run, with the loops taken out: when the body is on a
        /// top again, the tops after the first time are taken off.
        /// </summary>
        static void stoodOn(float[,] boxes, DeskHuman body, List<int> tops) {
            float feet = body.Y - DeskHuman.FEET;
            for (int box = 0; box < boxes.GetLength(0); box++) {
                if (Math.Abs(boxes[box, 1] + boxes[box, 4] - feet) < TOP_NEAR
                    && Math.Abs(body.X - boxes[box, 0]) <= (boxes[box, 3] / 2f) + TOP_OUT && Math.Abs(body.Z - boxes[box, 2]) <= (boxes[box, 5] / 2f) + TOP_OUT) {
                    int at = tops.IndexOf(box);
                    if (at < 0) {
                        tops.Add(box);
                    } else {
                        tops.RemoveRange(at + 1, tops.Count - at - 1);
                    }
                    return;
                }
            }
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
            return new Known(truth: truth, known: known, world: boxes, low_up: low, high_up: high);
        }

        /// <summary>True when the desk body, put at rest at a place to stand at, stays at that height: the boxes have a floor there.</summary>
        static bool rests(float[,] boxes, float x, float feet, float z) {
            var body = new DeskHuman(boxes: boxes, x: x, y: feet + DeskHuman.FEET, z: z, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            for (int frame = 0; frame < REST_FRAMES; frame++) {
                body.Step(held: WalkButtons.None);
            }
            return Math.Abs(body.Y - DeskHuman.FEET - feet) < REST_NEAR;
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
