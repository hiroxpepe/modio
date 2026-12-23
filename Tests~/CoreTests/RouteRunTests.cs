// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.World;
using Modio.Simulator;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One run of the route simulator (docs/route_sim_spec.md 7). The worlds are of a few boxes. A move is a start and an end: no body is moved
    /// as Unity moves it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RouteRunTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A long floor of 4 m across, ahead 0 to 12, with its top at 1.</summary>
        static readonly float[] LONG = { 0f, 0f, 6f, 4f, 1f, 12f };

        /// <summary>A short floor, ahead 0 to 4, and one over a gap of 2 m, ahead 6 to 16.</summary>
        static readonly float[] NEAR = { 0f, 0f, 2f, 4f, 1f, 4f }, OVER = { 0f, 0f, 11f, 4f, 1f, 10f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The runs

        [Test, Description("test 3: Home in sight on the floor of the start is walked to in one move, of row 1")]
        public void Go_HomeOnThisFloor_IsOneMove() {
            RouteRun run = go(seed: 1u, goal: home(z: 10.5f), LONG);
            Assert.That(run.Reached, Is.True);
            Assert.That(run.Moves, Is.EqualTo(1));
            Assert.That(run.MoveAt(index: 0).Row, Is.EqualTo(NextMove.HOME));
        }

        [Test, Description("test 4: Home over a gap is got to by a jump, and the panels of both floors are gone over")]
        public void Go_HomeOverAGap_JumpsAndIsThere() {
            RouteWorld world = make(goal: home(z: 13.5f), NEAR, OVER);
            RouteRun run = go(seed: 1u, world: world);
            Assert.That(run.Reached, Is.True);
            Assert.That(run.MoveAt(index: 0).Step.Move, Is.EqualTo(CellMove.Jump));
            Assert.That(run.MoveAt(index: run.Moves - 1).Row, Is.EqualTo(NextMove.HOME));
            bool near = false, far = false;
            foreach (int cell in run.Path) {
                near |= world.Cells.Z(cell: cell) < 4f;
                far |= world.Cells.Z(cell: cell) >= 6f;
            }
            Assert.That(near && far, Is.True);
        }

        [Test, Description("test 5: with no way off the floor the run ends, and not at Home")]
        public void Go_NoWayOff_EndsNotAtHome() {
            RouteRun run = go(seed: 1u, goal: home(z: 40.5f), NEAR, new float[] { 0f, 0f, 40f, 4f, 1f, 4f });
            Assert.That(run.Reached, Is.False);
            Assert.That(run.Moves, Is.LessThan(RouteRun.MOST_MOVES));
        }

        [Test, Description("test 6: a seed gives its run again, and the seeds give other runs")]
        public void Go_WithSeeds_IsTheSameForOne_AndOtherForSome() {
            float[] left = { -5f, 0f, 2f, 4f, 1f, 4f }, right = { 5f, 0f, 2f, 4f, 1f, 4f };
            RouteWorld world = make(goal: home(z: 13.5f), NEAR, OVER, left, right);
            string first = words(run: go(seed: 3u, world: world));
            Assert.That(words(run: go(seed: 3u, world: world)), Is.EqualTo(first));
            var all = new HashSet<string>();
            for (uint seed = 1u; seed <= 8u; seed++) {
                all.Add(words(run: go(seed: seed, world: world)));
            }
            Assert.That(all.Count, Is.GreaterThan(1));
        }

        [Test, Description("test 7: a run of 4 m has a look at each 0.25 m, and goes over each panel under the line")]
        public void Go_ARunOfFourMetres_LooksAndGoesOverThePanels() {
            RouteWorld world = make(goal: home(x: 0.5f, z: 5.5f), LONG);
            RouteRun run = go(seed: 1u, world: world);
            Assert.That(run.Looks, Is.InRange(16, 20), "the start, facing the line, and the line (the end is 0.5 m before Home)");
            Assert.That(run.Path.Count, Is.EqualTo(4).Or.EqualTo(5));
            Assert.That(run.Again(), Is.EqualTo(0f));
        }

        [Test, Description("test 8: Home behind a box is known only when the eye is past it")]
        public void Look_HomeBehindABox_IsNotFoundTillThereIsALine() {
            RouteWorld world = make(goal: home(x: 0.5f, z: 10.5f), LONG, new float[] { 0.5f, 1f, 6f, 2f, 3f, 1f });
            var eye = new RouteEye(know: new Known(truth: world.Tree, world: world.Boxes), goal: world.Goal);
            Assert.That(eye.Look(x: 0.5f, feet: 1f, z: 1.5f, heading: 0f, fear: 0f, grounded: true), Is.False);
            Assert.That(eye.Look(x: 0.5f, feet: 1f, z: 8.5f, heading: 180f, fear: 0f, grounded: true), Is.False, "it looks the other way");
            Assert.That(eye.Look(x: 0.5f, feet: 1f, z: 8.5f, heading: 0f, fear: 0f, grounded: true), Is.True);
            Assert.That(eye.Look(x: 0.5f, feet: 1f, z: 8.5f, heading: 0f, fear: 0f, grounded: true), Is.False, "it comes into sight one time");
        }

        [Test, Description("test 11: Home that a wall hides from the floor, and not from the top of the jump, is known after the jump")]
        public void Go_HomeSeenFromTheAirOnly_IsFound() {
            float[] wall = { 0f, 1f, 11.5f, 4f, 1.4f, 0.25f };
            RouteWorld world = make(goal: new HomeGoal(x: 0.5f, y: 1.6f, z: 15.5f), NEAR, OVER, wall);
            var floor = new RouteEye(know: new Known(truth: world.Tree, world: world.Boxes), goal: world.Goal);
            Assert.That(floor.Look(x: 0.5f, feet: 1f, z: 3.5f, heading: 0f, fear: 0f, grounded: true), Is.False, "from the floor");
            Assert.That(floor.Look(x: 0.5f, feet: 1f, z: 6.5f, heading: 0f, fear: 0f, grounded: true), Is.False, "from the landing");
            Assert.That(floor.Look(x: 0.5f, feet: 2.8f, z: 5f, heading: 0f, fear: 0f, grounded: false), Is.True, "from the air");
        }

        [Test, Description("a block is climbed, and the body is put over its side and not in its middle")]
        public void Go_ABlockBeforeHomeIsSeen_IsClimbedFirst() {
            RouteWorld world = make(goal: home(z: 40.5f), LONG, new float[] { 0.5f, 1f, 6.5f, 1f, 1f, 1f });
            RouteRun run = go(seed: 1u, world: world);
            Assert.That(run.MoveAt(index: 0).Row, Is.EqualTo(NextMove.BLOCK));
            Assert.That(run.MoveAt(index: 0).Step.Move, Is.EqualTo(CellMove.Climb));
            Assert.That(run.MoveAt(index: 1).Top, Is.EqualTo(world.Tree.BoxKey(box: 0)), "down to the floor");
        }

        [Test, Description("test 14: a goal of another kind ends the run by its own word")]
        public void Go_WithAnotherGoal_EndsByIt() {
            RouteRun run = go(seed: 1u, goal: new LineGoal(ahead: 7f), LONG);
            Assert.That(run.Reached, Is.True);
        }

        [Test, Description("11.1: the classes are counted at each pick from row 3 on")]
        public void Go_CountsWhatTakesTheTopsOut() {
            RouteWorld world = make(goal: home(z: 40.5f), NEAR, new float[] { -4f, 0f, 2f, 4f, 1f, 4f }, new float[] { 0.5f, 1f, 3.5f, 1f, 1f, 1f });
            RouteRun run = go(seed: 1u, world: world);
            int picked = 0, picks = 0;
            for (int at = 0; at < run.Moves; at++) {
                RouteMove move = run.MoveAt(index: at);
                picks += move.Row >= NextMove.BLOCK ? 1 : 0;
                picked += move.Row >= NextMove.BLOCK ? move.Tops : 0;
            }
            Assert.That(run.CountOf(cut: NextMove.Cut.Picked), Is.EqualTo(picked));
            Assert.That(run.Picks, Is.EqualTo(picks));
            int all = 0;
            for (int cut = 0; cut < RouteRun.CUTS; cut++) {
                all += run.CountOf(cut: (NextMove.Cut)cut);
            }
            Assert.That(all, Is.EqualTo(picks * 3), "each of the 3 tops is in one class at each pick");
            Assert.That(run.CountOf(cut: NextMove.Cut.Used), Is.GreaterThan(0));
        }

        [Test, Description("11.2: with every rule off a run still gets to Home, and makes no garbage")]
        public void Go_WithTheRulesOff_IsAtHome() {
            RouteWorld world = make(goal: home(z: 13.5f), NEAR, OVER, new float[] { 0.5f, 1f, 9.5f, 1f, 1f, 1f });
            const NextMove.Rules ALL = NextMove.Rules.Rows | NextMove.Rules.Forward | NextMove.Rules.Room | NextMove.Rules.Early | NextMove.Rules.Doors | NextMove.Rules.Straight;
            new RouteRun(world: world, mind: new StubMind { Seed = 1u }, off: ALL).Go();
            var run = new RouteRun(world: world, mind: new StubMind { Seed = 2u }, off: ALL);
            long before = GC.GetAllocatedBytesForCurrentThread();
            run.Go();
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(run.Reached, Is.True);
        }

        [Test, Description("test 15: a run makes no garbage after its start")]
        public void Go_MakesNoGarbage() {
            RouteWorld world = make(goal: home(z: 13.5f), NEAR, OVER, new float[] { 0.5f, 1f, 9.5f, 1f, 1f, 1f });
            go(seed: 1u, world: world);
            var run = new RouteRun(world: world, mind: new StubMind { Seed = 2u });
            long before = GC.GetAllocatedBytesForCurrentThread();
            run.Go();
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(run.Moves, Is.GreaterThan(1));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Home with its middle 0.6 m over a floor of 1 m.</summary>
        static HomeGoal home(float z, float x = 0.5f) {
            return new HomeGoal(x: x, y: 1.6f, z: z);
        }

        /// <summary>The world of the boxes, with the start at (0.5, 1, 1.5), heading ahead.</summary>
        static RouteWorld make(IRouteGoal goal, params float[][] boxes) {
            return new RouteWorld(boxes: NextMoveTests.Rig.Of(boxes: boxes), x: 0.5f, feet: 1f, z: 1.5f, heading: 0f, goal: goal);
        }

        static RouteRun go(uint seed, RouteWorld world) {
            var run = new RouteRun(world: world, mind: new StubMind { Seed = seed });
            run.Go();
            return run;
        }

        static RouteRun go(uint seed, IRouteGoal goal, params float[][] boxes) {
            return go(seed: seed, world: make(goal, boxes));
        }

        /// <summary>The leaves that the moves of a run come to.</summary>
        static string words(RouteRun run) {
            var leaves = new List<int>();
            for (int at = 0; at < run.Moves; at++) {
                leaves.Add(run.MoveAt(index: at).Step.Leaf);
            }
            return string.Join(" ", leaves);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A goal that is no Home: a line across the floor, seen at once, and got to when the body is over it.</summary>
        sealed class LineGoal : IRouteGoal {
            public LineGoal(float ahead) {
                Z = ahead;
            }

            public float X => 0.5f;
            public float Y => 1.6f;
            public float Z { get; }

            public bool Seen(Known know, float eye_x, float eye_y, float eye_z, float heading, float reach) {
                return true;
            }

            public bool Reached(float x, float feet, float z) {
                return z >= Z - 0.01f;
            }
        }
    }
}
