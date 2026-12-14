// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The stub mind moves the doors of the route by fixed rules (docs/route_points_spec.md 5, rule C).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StubMindTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The goal of the two-way map: the cell at the far end of the straight line.</summary>
        const int GOAL_J = 14;

        /// <summary>The room for the error of a float sum.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two-way map of CellSearchDoorsTests: a jump over a gap of 3 m, or a way round by the floor on the right.
        static CellMap twoWayMap() {
            return new CellMap(boxes: new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
            });
        }

        static int jumpsAt(CellSearch search, RouteDoors doors) {
            search.Doors = doors;
            var way = new List<CellStep>();
            bool found = search.Find(i: 0, k: 0, j: 0, goal_i: 0, goal_j: GOAL_J, way: way);
            Assert.That(found, Is.True);
            int jumps = 0;
            foreach (var step in way) {
                if (step.Move == CellMove.Jump) {
                    jumps++;
                }
            }
            return jumps;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A new stub mind has both doors at the middle")]
        public void Start_IsAtTheMiddle() {
            var mind = new StubMind();
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("A need named fear moves Fear alone")]
        public void Affect_MovesOnlyTheNamedDoor() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.2f);
            Assert.That(mind.Fear, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("A need of another name changes nothing")]
        public void Affect_PassesOverAnotherNeed() {
            var mind = new StubMind();
            mind.Affect(need: "hunger", delta: 0.3f);
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("A door never goes under 0 or over 1")]
        public void Affect_KeepsEachDoorFromZeroToOne() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 2f);
            mind.Affect(need: "fatigue", delta: 2f);
            Assert.That(mind.Fear, Is.EqualTo(1f));
            Assert.That(mind.Fatigue, Is.EqualTo(1f));
            mind.Affect(need: "fear", delta: -2f);
            mind.Affect(need: "fatigue", delta: -2f);
            Assert.That(mind.Fear, Is.EqualTo(0f));
            Assert.That(mind.Fatigue, Is.EqualTo(0f));
        }

        [Test, Description("Ten seconds of running put Fatigue at 0.6")]
        public void Run_RaisesFatigueByTheTime() {
            var mind = new StubMind();
            mind.Run(seconds: 10f);
            Assert.That(mind.Fatigue, Is.EqualTo(0.6f).Within(NEAR));
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
        }

        [Test, Description("A fall raises Fear more than a drop")]
        public void Drop_RaisesFearALittle_AndFall_RaisesItMore() {
            var mind = new StubMind();
            mind.Drop();
            Assert.That(mind.Fear, Is.EqualTo(0.55f).Within(NEAR));
            mind.Fall();
            Assert.That(mind.Fear, Is.EqualTo(0.75f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("Time brings a door from over the middle down, and from under the middle up")]
        public void Pass_BringsEachDoorBackTowardTheMiddle() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.4f);
            mind.Affect(need: "fatigue", delta: -0.3f);
            mind.Pass(seconds: 100f);
            Assert.That(mind.Fear, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.4f).Within(NEAR));
        }

        [Test, Description("Time never takes a door past the middle")]
        public void Pass_NeverGoesPastTheMiddle() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.4f);
            mind.Affect(need: "fatigue", delta: -0.3f);
            mind.Pass(seconds: 10000f);
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("Doors gives the two doors as they stand")]
        public void Doors_FollowTheMind() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.3f);
            mind.Affect(need: "fatigue", delta: -0.1f);
            Assert.That(mind.Doors.Fear, Is.EqualTo(mind.Fear));
            Assert.That(mind.Doors.Fatigue, Is.EqualTo(mind.Fatigue));
        }

        [Test, Description("What the run took is kept, and time takes it back slowly")]
        public void Run_ThenPass_KeepsWhatIsLeft() {
            var mind = new StubMind();
            mind.Run(seconds: 40f);
            mind.Pass(seconds: 40f);
            Assert.That(mind.Fatigue, Is.EqualTo(0.82f).Within(NEAR));
        }

        [Test, Description("The same stub mind gives two routes: after two falls it goes round the gap, and with time it jumps again")]
        public void Fall_ThenFind_GoesRoundTheGap_AndPassBringsTheJumpBack() {
            var search = new CellSearch(map: twoWayMap());
            var mind = new StubMind();
            Assert.That(jumpsAt(search: search, doors: mind.Doors), Is.EqualTo(1));
            mind.Fall();
            mind.Fall();
            Assert.That(jumpsAt(search: search, doors: mind.Doors), Is.EqualTo(0));
            mind.Pass(seconds: 300f);
            Assert.That(jumpsAt(search: search, doors: mind.Doors), Is.EqualTo(1));
        }

        [Test, Description("Moving the doors makes no garbage")]
        public void Moving_MakesNoGarbage() {
            var mind = new StubMind();
            for (int n = 0; n < 50; n++) {
                mind.Run(seconds: 1f);
                mind.Drop();
                mind.Pass(seconds: 1f);
                mind.Affect(need: "fear", delta: 0.01f);
                var doors = mind.Doors;
                if (doors.Fear > 2f) {
                    Assert.Fail();
                }
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 200; n++) {
                mind.Run(seconds: 1f);
                mind.Drop();
                mind.Fall();
                mind.Pass(seconds: 1f);
                mind.Affect(need: "fear", delta: 0.01f);
                var doors = mind.Doors;
                if (doors.Fear > 2f) {
                    Assert.Fail();
                }
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }

        [Test, Description("A new stub mind has Curiosity at the middle too")]
        public void Curiosity_StartsInTheMiddle() {
            Assert.That(new StubMind().Curiosity, Is.EqualTo(0.5f));
        }

        [Test, Description("Doors holds Curiosity as it stands")]
        public void Doors_HoldTheCuriosity() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.2f);
            Assert.That(mind.Doors.Curiosity, Is.EqualTo(mind.Curiosity));
            Assert.That(mind.Doors.Curiosity, Is.EqualTo(0.7f).Within(NEAR));
        }

        [Test, Description("Affect moves Curiosity and keeps it from 0 to 1, and does not move the other doors")]
        public void Affect_Curiosity_MovesIt_AndKeepsItBetweenZeroAndOne() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.7f);
            Assert.That(mind.Curiosity, Is.EqualTo(1f));
            mind.Affect(need: "curiosity", delta: -2f);
            Assert.That(mind.Curiosity, Is.EqualTo(0f));
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("Time brings Curiosity back toward the middle, from over and from under")]
        public void Pass_SettlesCuriosityTowardTheMiddle() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: -0.4f);
            mind.Pass(seconds: 100f);
            Assert.That(mind.Curiosity, Is.EqualTo(0.3f).Within(NEAR));
            mind.Pass(seconds: 10000f);
            Assert.That(mind.Curiosity, Is.EqualTo(0.5f));
        }

        [Test, Description("A climb that is done takes 0.25 off Curiosity and puts 0.1 on Fatigue")]
        public void Climb_TakesCuriosityDown_AndPutsFatigueUp() {
            var mind = new StubMind();
            mind.Climb();
            Assert.That(mind.Curiosity, Is.EqualTo(0.25f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.6f).Within(NEAR));
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
        }

        [Test, Description("Curiosity does not go under 0 for a climb")]
        public void Climb_KeepsCuriosityAboveZero() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: -0.4f);
            mind.Climb();
            Assert.That(mind.Curiosity, Is.EqualTo(0f));
        }

        [Test, Description("From a full Curiosity the want holds after one climb and is gone after two")]
        public void Climb_TwiceFromFullCuriosity_LeavesNoWant() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.5f);
            mind.Climb();
            Assert.That(TopWay.Wants(curiosity: mind.Curiosity, fatigue: mind.Fatigue), Is.True);
            mind.Climb();
            Assert.That(TopWay.Wants(curiosity: mind.Curiosity, fatigue: mind.Fatigue), Is.False);
        }

        [Test, Description("Climb makes no garbage")]
        public void Climb_MakesNoGarbage() {
            var mind = new StubMind();
            mind.Climb();
            long before = GC.GetAllocatedBytesForCurrentThread();
            mind.Climb();
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }

        [Test, Description("RouteDoors of two arguments has a Curiosity of half, and so has the middle")]
        public void RouteDoors_WithTwoArguments_AndTheMiddle_HaveACuriosityOfHalf() {
            Assert.That(new RouteDoors(fear: 0.2f, fatigue: 0.9f).Curiosity, Is.EqualTo(0.5f));
            Assert.That(RouteDoors.Middle.Curiosity, Is.EqualTo(0.5f));
            Assert.That(new RouteDoors(fear: 0.2f, fatigue: 0.9f, curiosity: 0.7f).Curiosity, Is.EqualTo(0.7f));
        }
    }
}
