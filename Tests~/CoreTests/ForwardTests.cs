// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The sense of forward before Home is seen (docs/modio_spec.md 13.40): the part, the pick of an edge, the stops on tops, and the
    /// first call of the guide.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ForwardTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float NEAR = 0.0001f;

        /// <summary>The reach of the eye in these runs.</summary>
        const float REACH = 20f;

        /// <summary>A floor 20 m across and 40 m ahead (ahead -20 to 20), 1 m high.</summary>
        static readonly float[] FLOOR = { 0f, 0f, 0f, 20f, 1f, 40f };

        /// <summary>The floor of the start (ahead 0 to 5) and a top of the same height 1.5 m behind it (ahead -6.5 to -1.5).</summary>
        static readonly float[] START = { 0f, 0f, 2.5f, 6f, 1f, 5f };
        static readonly float[] BEHIND = { 0f, 0f, -4f, 6f, 1f, 5f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The part

        [TestCase(0f, 3f, 5f, 5f), TestCase(90f, 3f, 5f, 3f), TestCase(180f, 0f, 2f, -2f), TestCase(270f, 4f, 1f, -4f)]
        public void Progress_AfterSet_IsTheWayAlongTheHeading(float heading, float x, float z, float want) {
            var forward = new Forward();
            forward.Set(heading_degrees: heading);
            Assert.That(forward.Has, Is.True);
            Assert.That(forward.Progress(x: x, z: z), Is.EqualTo(want).Within(NEAR));
        }

        [Test]
        public void Set_ASecondTime_ChangesNothing() {
            var forward = new Forward();
            forward.Set(heading_degrees: 0f);
            forward.Set(heading_degrees: 90f);
            Assert.That(forward.Progress(x: 3f, z: 5f), Is.EqualTo(5f).Within(NEAR));
        }

        [Test]
        public void Allows_WithNoForwardKept_IsTrueForAnyGoal() {
            var forward = new Forward();
            Assert.That(forward.Has, Is.False);
            Assert.That(forward.Allows(body_x: 0f, body_z: 0f, goal_x: 0f, goal_z: -50f), Is.True);
        }

        [TestCase(0f, 0f, 0f, 5f, true, TestName = "a goal ahead")]
        [TestCase(0f, 0f, 5f, 0f, true, TestName = "a goal at the side")]
        [TestCase(0f, 0f, 0f, -0.5f, true, TestName = "a goal a little behind")]
        [TestCase(0f, 0f, 0f, -1f, true, TestName = "a goal exactly BACK behind")]
        [TestCase(0f, 0f, 0f, -1.01f, false, TestName = "a goal a little more than BACK behind")]
        [TestCase(0f, 0f, 3f, -9f, false, TestName = "a goal far behind and to the side")]
        [TestCase(0f, 4f, 0f, 2.9f, false, TestName = "the body is not at the start: a goal 1.1 behind it")]
        [TestCase(0f, 4f, 0f, 3.2f, true, TestName = "the body is not at the start: a goal 0.8 behind it")]
        public void Allows_WithHeadingZero_StopsOnlyWhatIsMoreThanBackBehind(float body_x, float body_z, float goal_x, float goal_z, bool want) {
            var forward = new Forward();
            forward.Set(heading_degrees: 0f);
            Assert.That(forward.Allows(body_x: body_x, body_z: body_z, goal_x: goal_x, goal_z: goal_z), Is.EqualTo(want));
        }

        [Test]
        public void Allows_WithHeadingNinety_ReadsTheProgressAcross() {
            var forward = new Forward();
            forward.Set(heading_degrees: 90f);
            Assert.That(forward.Allows(body_x: 0f, body_z: 0f, goal_x: -2f, goal_z: 0f), Is.False);
            Assert.That(forward.Allows(body_x: 0f, body_z: 0f, goal_x: 0f, goal_z: -9f), Is.True);
        }

        [Test]
        public void Allows_AfterReach_MeasuresFromTheHighestAheadPlace_NotFromTheBody() {
            var forward = new Forward();
            forward.Set(heading_degrees: 0f);
            forward.Reach(x: 0f, z: 10f);
            Assert.That(forward.Allows(body_x: 0f, body_z: 9f, goal_x: 0f, goal_z: 8.9f), Is.False, "1.1 behind the highest place");
            Assert.That(forward.Allows(body_x: 0f, body_z: 9f, goal_x: 0f, goal_z: 9.5f), Is.True);
            Assert.That(forward.Allows(body_x: 0f, body_z: 9f, goal_x: 0f, goal_z: 9f), Is.True, "exactly BACK behind the highest place");
        }

        [Test]
        public void Allows_WhenTheBodyWentBackAStep_DoesNotLetTheNextGoalGoBackAnotherStep() {
            var forward = new Forward();
            forward.Set(heading_degrees: 0f);
            forward.Reach(x: 0f, z: 7.5f);
            Assert.That(forward.Allows(body_x: 0f, body_z: 7.5f, goal_x: 0f, goal_z: 6.5f), Is.True);
            forward.Reach(x: 0f, z: 6.45f);
            Assert.That(forward.Allows(body_x: 0f, body_z: 6.45f, goal_x: 0f, goal_z: 5.5f), Is.False, "a second step back");
            Assert.That(forward.Allows(body_x: 0f, body_z: 6.45f, goal_x: 0f, goal_z: 6.5f), Is.True);
        }

        [Test]
        public void Reach_OfAPlaceBehind_DoesNotLowerWhatWasReached() {
            var forward = new Forward();
            forward.Set(heading_degrees: 0f);
            forward.Reach(x: 0f, z: 8f);
            forward.Reach(x: 0f, z: 2f);
            Assert.That(forward.Reached, Is.EqualTo(8f).Within(NEAR));
        }

        [Test]
        public void Reach_BeforeTheHeadingIsKept_ChangesNothing() {
            var forward = new Forward();
            forward.Reach(x: 0f, z: 100f);
            forward.Set(heading_degrees: 0f);
            Assert.That(forward.Reached, Is.EqualTo(float.NegativeInfinity));
            Assert.That(forward.Allows(body_x: 0f, body_z: -5f, goal_x: 0f, goal_z: -5.5f), Is.True);
        }

        [Test]
        public void Reach_OnAHeadingNinety_ReadsTheProgressAcross() {
            var forward = new Forward();
            forward.Set(heading_degrees: 90f);
            forward.Reach(x: 6f, z: 0f);
            Assert.That(forward.Reached, Is.EqualTo(6f).Within(NEAR));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The first call of the guide

        [Test]
        public void Next_AtTheFirstCall_KeepsTheHeadingAsForward_AndTheLaterCallsDoNotChangeIt() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 90f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            Assert.That(guide.Forward.Has, Is.False);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 90f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Forward.Has, Is.True);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.02);
            Assert.That(guide.Forward.Progress(x: 2f, z: 5f), Is.EqualTo(2f).Within(NEAR));
        }

        [Test]
        public void Next_KeepsTheHighestAheadPlaceOfTheBody_ThoughTheBodyGoesBack() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            guide.Next(x: 0.5f, y: 1.055f, z: 6f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.02);
            guide.Next(x: 0.5f, y: 1.055f, z: 4f, heading: 180f, speed: 0f, speed_up: 0f, grounded: true, time: 0.04);
            Assert.That(guide.Forward.Reached, Is.EqualTo(6f).Within(NEAR));
        }
    }
}
