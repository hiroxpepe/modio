// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// When the guide goes to an edge first, even if a way to Home is known (TASK-088, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GoalWayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("The first way never goes to an edge first")]
        public void TakesTrip_WithTheFirstWay_IsNever() {
            Assert.That(GoalWay.TakesTrip(way: 0, home_steps: 10, home_jumps: 5, edge_steps: 1, trips: 0), Is.False);
        }

        [Test, Description("Goal-2 goes to an edge that is near: under half of the steps to Home")]
        public void TakesTrip_WithGoal2_GoesWhenTheEdgeIsNear() {
            Assert.That(GoalWay.TakesTrip(way: 1, home_steps: 10, home_jumps: 0, edge_steps: 3, trips: 0), Is.True);
            Assert.That(GoalWay.TakesTrip(way: 1, home_steps: 10, home_jumps: 0, edge_steps: 5, trips: 0), Is.False);
        }

        [Test, Description("Goal-3 goes to an edge when the way to Home has two jumps or more")]
        public void TakesTrip_WithGoal3_GoesWhenTheWayHasManyJumps() {
            Assert.That(GoalWay.TakesTrip(way: 2, home_steps: 10, home_jumps: 2, edge_steps: 9, trips: 0), Is.True);
            Assert.That(GoalWay.TakesTrip(way: 2, home_steps: 10, home_jumps: 1, edge_steps: 9, trips: 0), Is.False);
        }

        [Test, Description("After two trips to an edge there are no more, so the body still reaches Home")]
        public void TakesTrip_AfterTheMostTrips_IsNever() {
            Assert.That(GoalWay.TakesTrip(way: 1, home_steps: 10, home_jumps: 0, edge_steps: 3, trips: GoalWay.MOST_TRIPS), Is.False);
            Assert.That(GoalWay.TakesTrip(way: 2, home_steps: 10, home_jumps: 4, edge_steps: 3, trips: GoalWay.MOST_TRIPS), Is.False);
        }
    }
}
