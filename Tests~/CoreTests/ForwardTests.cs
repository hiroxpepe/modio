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
        // The pick of an edge

        [Test]
        public void PickEdge_WithEdgesAheadAndBehind_TakesOneAhead_ThoughOneBehindIsNearer() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.GreaterThanOrEqualTo(rig.BodyZ - Forward.BACK - NEAR), "the goal is behind the body");
        }

        [Test]
        public void PickEdge_WithEdgesOnlyBehind_TakesOne_AndWritesTheNoteBack() {
            using var rig = new EdgeRig(back: true, ahead: false);
            rig.DoneTheAllowed();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.LessThan(rig.BodyZ - Forward.BACK));
            Assert.That(rig.Trail.Note.ToString(), Does.Contain("back;"));
        }

        [Test]
        public void PickEdge_WithEdgesOnlyBehind_TakesTheOneThatIsTheLeastBehind() {
            using var rig = new EdgeRig(back: true, ahead: false, deep: true);
            rig.DoneTheAllowed();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.GreaterThan(rig.BodyZ - 2.1f), "the edge is deeper than the least behind");
            Assert.That(rig.SeekZ, Is.LessThan(rig.BodyZ - Forward.BACK));
        }

        [Test]
        public void PickEdge_WhenEveryEdgeIsBehindTheHighestAheadPlace_TakesOne_AndWritesTheNoteBack() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.Forward.Reach(x: 0f, z: rig.BodyZ + 100f);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.Trail.Note.ToString(), Does.Contain("back;"));
        }

        [Test]
        public void PickEdge_WithEdgesAheadAndBehind_AndNoRuleNeeded_WritesNoNoteBack() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Edges.PickEdge(leaf: rig.Body);
            Assert.That(rig.Trail.Note.ToString(), Does.Not.Contain("back;"));
        }

        [Test]
        public void PickEdge_WhenHomeIsKnownButNoWayToIt_TheRuleStaysOn_AndAnEdgeAheadIsTaken() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            rig.Trail.NoHomeWay = true;
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.GreaterThanOrEqualTo(rig.BodyZ - Forward.BACK - NEAR), "the goal is behind the body");
        }

        [Test]
        public void PickEdge_WhenHomeIsKnown_TheRuleIsOff_AndTheNearerEdgeBehindIsTaken() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.LessThan(rig.BodyZ - Forward.BACK));
            Assert.That(rig.Trail.Note.ToString(), Does.Not.Contain("back;"));
        }

        [Test]
        public void PickEdge_WithNoForwardKept_TakesTheNearerEdgeBehind() {
            using var rig = new EdgeRig(back: true, ahead: true);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.LessThan(rig.BodyZ - Forward.BACK));
        }

        [Test]
        public void PickEdge_WithForwardTurnedAround_TakesTheEdgeThatIsNowAhead() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 180f);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.LessThan(rig.BodyZ - Forward.BACK));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The stops on tops

        [Test]
        public void Find_ATopMoreThanBackBehind_IsNotAStop() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        [Test]
        public void Find_ATopBehind_WhenForwardIsTheOtherWay_IsAStop() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 180f);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.True);
        }

        [Test]
        public void Find_ATopBehind_WhenHomeIsKnownButNoWayToIt_IsNotAStop() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            rig.Trail.NoHomeWay = true;
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        [Test]
        public void Find_ATopBehindTheHighestAheadPlace_ThoughNotBehindTheBody_IsNotAStop() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 180f);
            rig.Trail.Forward.Reach(x: 0f, z: -100f);
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        [Test]
        public void Find_ATopBehind_WithNoForwardKept_IsAStop() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.True);
        }

        [Test]
        public void Find_ATopBehind_WhenHomeIsKnown_IsAStop() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.True);
        }

        [Test, Description("13.57: the note at the end counts the edges with the same rule: an edge that is done or blocked is not in the number")]
        public void PutEnd_WithOneEdgeDoneAndOneBlocked_CountsTwoEdgesFewer() {
            using var rig = new EdgeRig(back: true, ahead: true);
            int all = edgesIn(rig: rig);
            rig.Edges.PickEdge(leaf: rig.Body);
            rig.Trail.Done.Set(leaf: rig.Edges.SeekLeaf);
            rig.Edges.PickEdge(leaf: rig.Body);
            rig.Trail.Blocked.Set(leaf: rig.Edges.SeekLeaf);
            Assert.That(edgesIn(rig: rig), Is.EqualTo(all - 2));
        }

        [Test, Description("13.57: an edge that is blocked is not picked again")]
        public void PickEdge_AnEdgeThatIsBlocked_IsLeftOut() {
            using var rig = new EdgeRig(back: true, ahead: true);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            int first = rig.Edges.SeekLeaf;
            rig.Trail.Blocked.Set(leaf: first);
            Assert.That(rig.Edges.PickEdge(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.Edges.SeekLeaf, Is.Not.EqualTo(first));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The trips with a way to Home (13.40.12)

        [Test]
        public void Trip_ToATopBehind_WithHomeKnown_IsNotTaken() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            Assert.That(rig.Tops.Trip(leaf: rig.Body, way: new System.Collections.Generic.List<Step>()), Is.False);
            Assert.That(rig.Trail.OnTrip, Is.False, "the flag is dropped");
        }

        [Test]
        public void PickTrip_WithHomeKnown_TakesTheEdgeAhead_AndNotTheNearerEdgeBehind() {
            using var rig = new EdgeRig(back: true, ahead: true);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            Assert.That(rig.Edges.PickTrip(leaf: rig.Body), Is.EqualTo(Edges.Pick.Edge));
            Assert.That(rig.SeekZ, Is.GreaterThanOrEqualTo(rig.BodyZ - Forward.BACK - NEAR));
        }

        [Test]
        public void PickTrip_WithHomeKnown_WithOnlyEdgesBehind_TakesNone_AndWritesNoNoteBack() {
            using var rig = new EdgeRig(back: true, ahead: false);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            rig.DoneTheAllowed();
            Assert.That(rig.Edges.PickTrip(leaf: rig.Body), Is.EqualTo(Edges.Pick.None));
            Assert.That(rig.Trail.Note.ToString(), Does.Not.Contain("back;"));
            Assert.That(rig.Trail.OnTrip, Is.False, "the flag is dropped");
        }

        [Test]
        public void Next_WithATripWay_AndTheNearEdgeBehindTheForward_AndHomeKnown_DropsOnTripAtTheEndOfTheCall() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.SeeHome(home_x: 0f, home_z: 12f);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Forward.Has, Is.True);
            Assert.That(guide.OnTrip, Is.False, "the flag is dropped when the call ends");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The tops that were left out (13.42)

        [Test]
        public void Find_ATopBehind_WithForwardKept_CountsTheLeavesLeftOutByForward() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            rig.Trail.NoHomeWay = true;
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.LeftForward, Is.GreaterThan(0));
        }

        [Test]
        public void Find_ATopWhoseNumberWasStoodOn_CountsTheLeavesLeftOutByKey() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            rig.Trail.StoodTops.Set(key: rig.Tree.TopKey(leaf: goal));
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.LeftKey, Is.GreaterThan(0));
        }

        [Test]
        public void Find_ALeafThatIsDone_CountsTheLeavesLeftOutByMark() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            rig.Trail.Done.Set(leaf: goal);
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.LeftMarked, Is.GreaterThan(0));
        }

        [Test]
        public void Find_WithFloorsThatTheSearchReaches_CountsTheLeavesThatItAskedAbout() {
            using var rig = new TopRig();
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.Asked, Is.GreaterThan(0));
        }

        [Test]
        public void Find_ATopThatIsFarFromTheBody_CountsTheLeavesLeftOutByFar() {
            using var rig = new TopRig(far: true);
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.LeftFar, Is.GreaterThan(0));
        }

        [Test]
        public void Trip_WhenAWayToATopIsTaken_WritesTheCountsInTheNote() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Trip(leaf: rig.Body, way: new System.Collections.Generic.List<Step>()), Is.True);
            Assert.That(rig.Trail.Note.ToString(), Does.Contain("top; asked "));
            Assert.That(rig.Trail.Note.ToString(), Does.Contain(" marked ").And.Contain(" forward ").And.Contain(" far ").And.Contain(" key "));
        }

        [Test]
        public void Find_Twice_GivesTheCountsOfTheLastFindAlone() {
            using var rig = new TopRig();
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.HomeKnown = true;
            rig.Trail.NoHomeWay = true;
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            int once = rig.Tops.LeftForward;
            rig.Tops.Find(leaf: rig.Body, goal: out _);
            Assert.That(rig.Tops.LeftForward, Is.EqualTo(once));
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
        public void Next_WhenHomeIsSeenButNoWayToItIsKnown_KeepsNoHomeWay_AndWhenAWayIsKnown_DropsIt() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var far = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            far.SeeHome(home_x: 0f, home_z: 100f);
            for (int frame = 0; frame < 30; frame++) {
                far.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            Assert.That(far.NoHomeWay, Is.True, "Home is 100 m away, off the floor that is known");
            Known know_near = GuideMindTests.Make(boxes: boxes);
            var near = new Guide(known: know_near);
            know_near.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            near.SeeHome(home_x: 0f, home_z: 12f);
            near.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(near.NoHomeWay, Is.False, "Home is on the floor that is known");
        }

        [Test]
        public void Next_WhenAWayToHomeIsKnownLater_TheSameGuideDropsNoHomeWay() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.SeeHome(home_x: 0f, home_z: 36f);
            for (int frame = 0; frame < 30; frame++) {
                guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            Assert.That(guide.NoHomeWay, Is.True, "the floor that is known does not reach Home");
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 30f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            for (int frame = 30; frame < 90; frame++) {
                guide.Next(x: 0.5f, y: 1.055f, z: 30f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            Assert.That(guide.NoHomeWay, Is.False, "the floor that is known now reaches Home");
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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The number of edges in the note that is written at the end.</summary>
        static int edgesIn(EdgeRig rig) {
            rig.Trail.Note.Clear();
            rig.Edges.PutEnd();
            string[] words = rig.Trail.Note.ToString().Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            return int.Parse(words[System.Array.IndexOf(words, "edges") + 1], System.Globalization.CultureInfo.InvariantCulture);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A floor with the body at its middle, and a look that sees a ring of edges behind it and a ring of edges ahead of it.</summary>
        sealed class EdgeRig : System.IDisposable {
            public Tree Tree { get; }
            public Trail Trail { get; }
            public Edges Edges { get; }
            public int Body { get; }
            public float BodyZ { get; }

            public EdgeRig(bool back, bool ahead, bool deep = false) {
                Known know = GuideMindTests.Make(boxes: new float[,] { { FLOOR[0], FLOOR[1], FLOOR[2], FLOOR[3], FLOOR[4], FLOOR[5] } });
                if (back) {
                    know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: ahead ? -1.5f : 0.5f, heading_degrees: 180f, reach: ahead ? 10f : REACH, half_yaw: 90f, half_pitch: 45f);
                }
                if (deep) {
                    know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: -1f, heading_degrees: 180f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                }
                if (ahead) {
                    know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 6f, heading_degrees: 0f, reach: 10f, half_yaw: 90f, half_pitch: 45f);
                }
                // The floor between the two looks is seen as well.
                for (float z = -3.5f; back && ahead && z < 9f; z += 1f) {
                    for (float x = FLOOR[0] - (FLOOR[3] / 2f) + 0.5f; x < FLOOR[0] + (FLOOR[3] / 2f); x += 1f) {
                        know.Seen.Mark(leaf: know.Truth.Find(x: x, y: FLOOR[1] + FLOOR[4] + 0.5f, z: z));
                    }
                }
                Tree = know.Truth;
                var joins = new Joins(tree: Tree);
                var search = new Search(tree: Tree, table: new StepTable(tree: Tree, ways: new Ways(tree: Tree, joins: joins)), seen: know.Seen);
                Trail = new Trail(tree: Tree, known: know);
                var tops = new Tops(trail: Trail, tree: Tree, search: search);
                Edges = new Edges(trail: Trail, tree: Tree, search: search, tops: tops, use: new MindUse());
                Body = joins.NearFloor(x: 0.5f, feet: 1f, z: 0.5f);
                Tree.Stand(leaf: Body, x: out _, z: out float body_z);
                BodyZ = body_z;
            }

            public float SeekZ {
                get {
                    Tree.Stand(leaf: Edges.SeekLeaf, x: out _, z: out float z);
                    return z;
                }
            }

            /// <summary>Marks every edge that is not behind the body by more than BACK as done, so that only edges that are too far behind are left.</summary>
            public void DoneTheAllowed() {
                var leaves = new int[Tree.LEAVES_IN_ROOT];
                for (int across = -21; across < 21; across++) {
                    for (int up = -1; up < 3; up++) {
                        for (int ahead = -4; ahead < 4; ahead++) {
                            int count = Tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: leaves);
                            for (int at = 0; at < count; at++) {
                                Tree.Stand(leaf: leaves[at], x: out _, z: out float z);
                                if (Tree.Floor(leaf: leaves[at]) && Trail.IsEdge(leaf: leaves[at]) && z >= BodyZ - Forward.BACK - NEAR) {
                                    Trail.Done.Set(leaf: leaves[at]);
                                }
                            }
                        }
                    }
                }
            }

            public void Dispose() {
            }
        }

        /// <summary>The start floor with a top of the same height behind it, all seen, and the body on the start floor.</summary>
        sealed class TopRig : System.IDisposable {
            public Trail Trail { get; }
            public Tops Tops { get; }
            public Tree Tree { get; }
            public int Body { get; }

            public TopRig(bool far = false) {
                Known know = GuideMindTests.Make(boxes: new float[,] { { START[0], START[1], START[2], START[3], START[4], START[5] }, { BEHIND[0], BEHIND[1], far ? BEHIND[2] - 3f : BEHIND[2], BEHIND[3], BEHIND[4], far ? BEHIND[5] + 6f : BEHIND[5] } });
                know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 45f);
                Tree tree = know.Truth;
                Tree = tree;
                var joins = new Joins(tree: tree);
                var search = new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: joins)), seen: know.Seen);
                Trail = new Trail(tree: tree, known: know);
                Tops = new Tops(trail: Trail, tree: tree, search: search);
                Body = joins.NearFloor(x: 0.5f, feet: 1f, z: 2.5f);
            }

            public void Dispose() {
            }
        }
    }
}
