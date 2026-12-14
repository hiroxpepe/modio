// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The numbers of Edge-6, a seen top to climb to, and the sixth way of Edge in the habit (TASK-098, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TopWayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void CLIMB_VIEW_IsHalfAMetre() {
            Assert.That(TopWay.CLIMB_VIEW, Is.EqualTo(0.5).Within(1e-9));
        }

        [Test]
        public void MOST_CLIMB_TRIPS_IsOne() {
            Assert.That(TopWay.MOST_CLIMB_TRIPS, Is.EqualTo(1));
        }

        [Test]
        public void Allows_IsTrueBeforeTheTripAndFalseAfter() {
            Assert.That(TopWay.Allows(trips: 0), Is.True);
            Assert.That(TopWay.Allows(trips: 1), Is.False);
        }

        [Test]
        public void EdgeWays_AreSix_AndSomeSeedPicksTheSixth() {
            Assert.That(Habit.EDGE_WAYS, Is.EqualTo(6));
            bool found = false;
            for (uint seed = 1u; seed <= 500u; seed++) {
                if (Habit.Of(seed: seed, point: Habit.EDGE, ways: Habit.EDGE_WAYS) == 5) {
                    found = true;
                    break;
                }
            }
            Assert.That(found, Is.True);
        }
    }
}
