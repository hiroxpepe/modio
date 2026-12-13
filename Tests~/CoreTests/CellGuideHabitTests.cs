// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide takes the habit of the run from the seed and gives it in the first note (TASK-088, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideHabitTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two-way map of CellGuideMindTests, with Home at the far end.
        static CellGuide twoWayGuide() {
            var boxes = new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
            };
            return new CellGuide(boxes: boxes, home_x: 0.5f, home_z: 14.5f);
        }

        static void callAt(CellGuide guide, double time) {
            guide.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With a seed the first note gives the three ways after the seed")]
        public void Note_WithASeed_GivesTheHabitAfterTheSeed() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Seed = 12345u;
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            int g = Habit.Of(seed: 12345u, point: Habit.GOAL, ways: Habit.GOAL_WAYS);
            int e = Habit.Of(seed: 12345u, point: Habit.EDGE, ways: Habit.EDGE_WAYS);
            int l = Habit.Of(seed: 12345u, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            Assert.That(guide.Note, Does.Contain($"seed 12345; habit {g} {e} {l};"));
            Assert.That(guide.GoalWay, Is.EqualTo(g));
            Assert.That(guide.EdgeWay, Is.EqualTo(e));
            Assert.That(guide.LookWay, Is.EqualTo(l));
        }

        [Test, Description("With no seed the three ways are the first and the note says so")]
        public void Note_WithNoSeed_GivesTheFirstWays() {
            var guide = twoWayGuide();
            guide.Mind = new StubMind();
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.Note, Does.Contain("habit 0 0 0;"));
            Assert.That(guide.GoalWay, Is.EqualTo(0));
            Assert.That(guide.EdgeWay, Is.EqualTo(0));
            Assert.That(guide.LookWay, Is.EqualTo(0));
        }

        [Test, Description("With no mind the three ways are the first")]
        public void Ways_WithNoMind_AreTheFirst() {
            var guide = twoWayGuide();
            callAt(guide: guide, time: 0.0);
            Assert.That(guide.GoalWay, Is.EqualTo(0));
            Assert.That(guide.EdgeWay, Is.EqualTo(0));
            Assert.That(guide.LookWay, Is.EqualTo(0));
        }

        [Test, Description("The next note does not give the habit again")]
        public void Note_AfterTheFirst_HasNoHabit() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Seed = 12345u;
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            callAt(guide: guide, time: 0.02);
            Assert.That(guide.Note, Does.Not.Contain("habit"));
        }

        [Test, Description("With a seed the guide makes no garbage after the first call")]
        public void Next_WithASeed_MakesNoGarbageAfterTheFirstCall() {
            var guide = twoWayGuide();
            var mind = new StubMind();
            mind.Seed = 12345u;
            guide.Mind = mind;
            callAt(guide: guide, time: 0.0);
            callAt(guide: guide, time: 0.02);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 2; n < 200; n++) {
                callAt(guide: guide, time: n * 0.02);
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
