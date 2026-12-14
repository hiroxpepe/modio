// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The numbers of the want to climb, and the ways of Edge in the habit (TASK-099, docs/route_points_spec.md 5, rule H).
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
        public void Wants_WhenCuriosityIsMoreThanFatigue_IsTrue() {
            Assert.That(TopWay.Wants(curiosity: 0.6f, fatigue: 0.5f), Is.True);
        }

        [Test]
        public void Wants_WhenCuriosityEqualsFatigue_IsFalse() {
            Assert.That(TopWay.Wants(curiosity: 0.5f, fatigue: 0.5f), Is.False);
        }

        [Test]
        public void Wants_WhenCuriosityIsLessThanFatigue_IsFalse() {
            Assert.That(TopWay.Wants(curiosity: 0.4f, fatigue: 0.5f), Is.False);
        }

        [Test]
        public void EdgeWays_AreFive() {
            Assert.That(Habit.EDGE_WAYS, Is.EqualTo(5));
        }
    }
}
