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
    /// Long tests of the desk levels. They are not in the run of every time: they are run by name before a push that changes
    /// the route or the mind, with the filter TestCategory=Long.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture, Explicit, Category("Long")]
    public class GuideLongTests {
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
        const float REACH = 20f, HALF_YAW = 90f, HALF_PITCH = 45f, EYE_UP = 1.6f;

        /// <summary>How many runs are made on a level, each with its own seed, and how many frames a run may take (90 s).</summary>
        const uint RUNS = 8u;
        const int RUN_FRAMES = 90 * 120;

        /// <summary>The frames between two checks of the steps that are kept.</summary>
        const int CHECK_EVERY = 120;

        /// <summary>How many different ways over the tops the runs of a level must take.</summary>
        const int WAYS_LEAST = 3;

        /// <summary>How near to Home the body must be, across and up, for the run to be at Home.</summary>
        const float HOME_NEAR = 0.4f, HOME_UP = 0.6f;

        /// <summary>How many bad jumps are written out.</summary>
        const int SHOWN = 12;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Every jump that the search may take

        [TestCase(1), TestCase(2), TestCase(3)]
        public void Walk_EveryJumpOfSteps_GetsToItsLanding(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Tree tree = DeskTree(boxes: boxes);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var leaves = new int[Tree.LEAVES_IN_ROOT];
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int jumps = 0;
            int bad = 0;
            for (int across = -20; across < 40; across++) {
                for (int up = -6; up < 20; up++) {
                    for (int ahead = -20; ahead < 60; ahead++) {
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
            Assert.That(bad, Is.EqualTo(0), bad + " of " + jumps + " jumps did not get to the landing");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide, by itself, with only what it has seen

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        public void Next_OnEachDeskLevel_WithEachSeed_GetsToHome_AndTheRunsTakeDifferentWays(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            var ways = new HashSet<string>();
            for (uint run = 1u; run <= RUNS; run++) {
                Known know = Make(boxes: boxes);
                var mind = new StubMind { Seed = run * 2654435761u };
                mind.Start(entry: (int)(run % 4u));
                var guide = new Guide(known: know) { Mind = mind };
                var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
                var tops = new List<int>();
                bool met = false;
                for (int frame = 0; frame < RUN_FRAMES && !met && !guide.Ended; frame++) {
                    know.Look(eye_x: body.X, eye_y: body.Y + EYE_UP, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: HALF_YAW, half_pitch: HALF_PITCH);
                    if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                        guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                    }
                    WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                    body.Step(held: held);
                    Assert.That(body.Y, Is.GreaterThan(level.FallAway), "run " + run + " fell away, after the tops " + string.Join(">", tops));
                    if (body.Grounded) {
                        stoodOn(boxes: boxes, body: body, tops: tops);
                    }
                    double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                    met = across <= HOME_NEAR && Math.Abs(body.Y - DeskHuman.FEET - home_feet) <= HOME_UP;
                }
                Assert.That(met, Is.True, "run " + run + " did not get to Home; it ended at (" + body.X + ", " + body.Y + ", " + body.Z + ") after the tops " + string.Join(">", tops));
                string way = string.Join(">", tops);
                ways.Add(way);
                TestContext.Out.WriteLine("level " + number + " run " + run + ": " + way);
            }
            Assert.That(ways.Count, Is.GreaterThanOrEqualTo(WAYS_LEAST), "the runs took " + ways.Count + " different ways over the tops");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The steps that are kept, while the tree learns

        [TestCase(2), TestCase(3)]
        public void Kept_WhileTheGuideWalksAndTheTreeLearns_HoldsTheStepsThatTheWaysGiveNow(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var mind = new StubMind { Seed = 2654435761u };
            mind.Start(entry: 1);
            var guide = new Guide(known: know) { Mind = mind };
            var fresh_ways = new Ways(tree: know.Map, joins: new Joins(tree: know.Map));
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var leaves = new int[Tree.LEAVES_IN_ROOT];
            var kept_steps = new Step[Ways.MOST_STEPS];
            var fresh_steps = new Step[Ways.MOST_STEPS];
            var kept_costs = new float[Ways.MOST_STEPS];
            var fresh_costs = new float[Ways.MOST_STEPS];
            var tops = new int[Ways.MOST_STEPS];
            int checks = 0;
            for (int frame = 0; frame < RUN_FRAMES && !guide.Ended; frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + EYE_UP, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: HALF_YAW, half_pitch: HALF_PITCH);
                if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                body.Step(held: guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME));
                if (frame % CHECK_EVERY != CHECK_EVERY - 1) {
                    continue;
                }
                for (int across = -20; across < 40; across++) {
                    for (int up = -6; up < 20; up++) {
                        for (int ahead = -20; ahead < 60; ahead++) {
                            int count = know.Map.LeavesIn(across: across, up: up, ahead: ahead, leaves: leaves);
                            for (int n = 0; n < count; n++) {
                                int leaf = leaves[n];
                                if (!know.Map.Floor(leaf: leaf) || !guide.Kept.Has(leaf: leaf)) {
                                    continue;
                                }
                                checks++;
                                int kept = guide.Kept.Steps(leaf: leaf, steps: kept_steps, costs: kept_costs, tops: tops, top: out _);
                                int fresh = fresh_ways.Steps(leaf: leaf, steps: fresh_steps, costs: fresh_costs);
                                Assert.That(kept, Is.EqualTo(fresh), "frame " + frame + ", leaf " + leaf + ": the count of the steps");
                                for (int at = 0; at < kept; at++) {
                                    Assert.That(kept_steps[at].Leaf, Is.EqualTo(fresh_steps[at].Leaf), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the target");
                                    Assert.That(kept_steps[at].Move, Is.EqualTo(fresh_steps[at].Move), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the move");
                                    Assert.That(kept_costs[at], Is.EqualTo(fresh_costs[at]), "frame " + frame + ", leaf " + leaf + ", step " + at + ": the cost");
                                }
                            }
                        }
                    }
                }
            }
            Assert.That(checks, Is.GreaterThan(0));
            TestContext.Out.WriteLine("level " + number + ": " + checks + " kept leaves were the same as the ways");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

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
        static Known Make(float[,] boxes) {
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
