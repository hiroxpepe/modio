// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The reach of the eye is shorter when fear is high (TASK-075, docs/route_points_spec.md Sight-1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SightLimitTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Reach_IsWholeWhenThereIsNoFear() {
            Assert.That(SightLimit.Reach(reach: 30f, fear: 0f), Is.EqualTo(30f).Within(0.001f));
        }

        [Test]
        public void Reach_NeverGrowsWithFear() {
            var before = SightLimit.Reach(reach: 30f, fear: 0f);
            foreach (var fear in new[] { 0.25f, 0.5f, 0.75f, 1f }) {
                var now = SightLimit.Reach(reach: 30f, fear: fear);
                Assert.That(now, Is.LessThanOrEqualTo(before), $"fear {fear}");
                before = now;
            }
        }

        [Test]
        public void Reach_IsNeverNothing() {
            Assert.That(SightLimit.Reach(reach: 30f, fear: 1f), Is.GreaterThan(0f));
        }

        [Test, Description("The first guess of the form: the reach is shorter by half of fear, so half the reach at full fear")]
        public void Reach_AtFullFear_IsHalfTheReach() {
            Assert.That(SightLimit.Reach(reach: 30f, fear: 1f), Is.EqualTo(15f).Within(0.001f));
        }

        [Test, Description("At half fear the reach is three quarters of the reach")]
        public void Reach_AtHalfFear_IsThreeQuartersOfTheReach() {
            Assert.That(SightLimit.Reach(reach: 30f, fear: 0.5f), Is.EqualTo(22.5f).Within(0.001f));
        }

        [Test, Description("A fear under 0 is taken as 0, and a fear over 1 is taken as 1")]
        public void Reach_TakesFearOutsideZeroToOneAsTheEnd() {
            Assert.That(SightLimit.Reach(reach: 30f, fear: -1f), Is.EqualTo(30f).Within(0.001f));
            Assert.That(SightLimit.Reach(reach: 30f, fear: 2f), Is.EqualTo(15f).Within(0.001f));
        }

        [Test, Description("The reach is in step with the plain reach: twice the reach gives twice the answer")]
        public void Reach_GrowsInStepWithTheReach() {
            Assert.That(SightLimit.Reach(reach: 60f, fear: 0.5f), Is.EqualTo(45f).Within(0.001f));
        }
    }
}
