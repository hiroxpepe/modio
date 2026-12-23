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
    /// The seed picks the way to look round (TASK-088, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class HabitTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("With no seed every point has the first way")]
        public void Of_WithNoSeed_GivesTheFirstWay() {
            Assert.That(Habit.Of(seed: 0u, point: Habit.LOOK, ways: Habit.LOOK_WAYS), Is.EqualTo(0));
        }

        [Test, Description("The way is always one of the ways of the point")]
        public void Of_StaysInTheWays() {
            for (uint seed = 1u; seed <= 50u; seed++) {
                Assert.That(Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS), Is.InRange(0, Habit.LOOK_WAYS - 1), $"look {seed}");
            }
        }

        [Test, Description("The same seed gives the same way each time")]
        public void Of_GivesTheSameWayForTheSameSeed() {
            for (uint seed = 1u; seed <= 20u; seed++) {
                Assert.That(Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS), Is.EqualTo(Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS)));
            }
        }

        [Test, Description("Each way of each point is picked by some seed")]
        public void Of_GivesEachWayForSomeSeed() {
            var look = new bool[Habit.LOOK_WAYS];
            for (uint seed = 1u; seed <= 60u; seed++) {
                look[Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS)] = true;
            }
            Assert.That(look, Is.All.True);
        }

        [Test, Description("A point with one way gives the first way")]
        public void Of_WithOneWay_GivesTheFirstWay() {
            Assert.That(Habit.Of(seed: 77u, point: Habit.LOOK, ways: 1), Is.EqualTo(0));
        }

        [Test, Description("Picking a way makes no garbage")]
        public void Of_MakesNoGarbage() {
            int sum = Habit.Of(seed: 3u, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (uint seed = 1u; seed <= 1000u; seed++) {
                sum += Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L), $"sum {sum}");
        }
    }
}
