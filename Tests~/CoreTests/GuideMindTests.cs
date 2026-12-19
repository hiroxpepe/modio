// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide over the leaves with a mind: the habit and its note, the top, the trip to an edge and the note of the end
    /// (docs/modio_spec.md 13.5; TASK-111b-3).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideMindTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>The reach of the eye in these runs.</summary>
        const float REACH = 20f;

        /// <summary>How many metres of air are over the highest box in the range of the tree, for the body to stand in.</summary>
        const int ABOVE = 3;

        /// <summary>A floor 6 m across, 1 m high and 10 m ahead.</summary>
        static readonly float[,] FLOOR = { { 0f, 0f, 5f, 6f, 1f, 10f } };

        /// <summary>The same floor with a block of 1 m on it, that is a top that can be climbed to.</summary>
        static readonly float[,] BLOCK = { { 0f, 0f, 5f, 6f, 1f, 10f }, { 1.5f, 1f, 3.5f, 1f, 1f, 1f } };

        /// <summary>Three floors in a row with a gap of 1.5 m between them: two jumps from the start to Home.</summary>
        static readonly float[,] TWO_GAPS = { { 0f, 0f, 2.5f, 6f, 1f, 5f }, { 0f, 0f, 9f, 6f, 1f, 5f }, { 0f, 0f, 15.5f, 6f, 1f, 5f } };

        /// <summary>Two floors with a gap of 1.5 m between them, the second one reaching Home: one jump from the start to Home.</summary>
        static readonly float[,] ONE_GAP = { { 0f, 0f, 2.5f, 6f, 1f, 5f }, { 0f, 0f, 12f, 6f, 1f, 11f } };

        /// <summary>Two floors with a gap of 1.5 m between them, the second one only 1.5 m long: a jump with short room.</summary>
        static readonly float[,] SHORT_GAP = { { 0f, 0f, 2.5f, 6f, 1f, 5f }, { 0f, 0f, 7.25f, 6f, 1f, 1.5f } };

        /// <summary>A floor 40 m ahead.</summary>
        static readonly float[,] LONG = { { 0f, 0f, 20f, 6f, 1f, 40f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The habit

        [Test]
        public void Next_FirstCall_WithASeed_GivesTheDoorsTheSeedAndTheHabit() {
            uint seed = 12345u;
            int goal = Habit.Of(seed: seed, point: Habit.GOAL, ways: Habit.GOAL_WAYS);
            int edge = Habit.Of(seed: seed, point: Habit.EDGE, ways: Habit.EDGE_WAYS);
            int look = Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            Guide guide = Build(boxes: FLOOR, mind: new StubMind { Seed = seed }, home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.StartWith("doors fear 50 fatigue 50; seed 12345; habit " + goal + " " + edge + " " + look + "; curiosity 50; "), guide.Note);
            Assert.That(guide.GoalWay, Is.EqualTo(goal));
            Assert.That(guide.EdgeWay, Is.EqualTo(edge));
            Assert.That(guide.LookWay, Is.EqualTo(look));
        }

        [Test]
        public void Next_FirstCall_WithNoSeed_GivesTheHabitAsZeros() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.StartWith("doors fear 50 fatigue 50; habit 0 0 0; curiosity 50; "), guide.Note);
            Assert.That(guide.GoalWay + guide.EdgeWay + guide.LookWay, Is.EqualTo(0));
        }

        [Test]
        public void Next_WithNoMind_GivesNoHabitNote_AndTheSecondCallNeitherDoesWithAMind() {
            Guide plain = Build(boxes: FLOOR, mind: null, home_known: false);
            first(guide: plain);
            Assert.That(plain.Note, Does.Not.Contain("habit"));
            Assert.That(plain.EdgeWay, Is.EqualTo(0));
            Guide minded = Build(boxes: FLOOR, mind: new StubMind { Seed = 7u }, home_known: false);
            first(guide: minded);
            Assert.That(minded.Note, Does.Contain("habit"));
            minded.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1);
            Assert.That(minded.Note, Does.Not.Contain("habit"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The top

        [Test]
        public void Next_WantingTheTop_WithABlock_HomeNotKnown_GoesToTheTop() {
            Guide guide = Build(boxes: BLOCK, mind: wanting(), home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
        }

        [Test]
        public void Next_WantingTheTop_WithABlock_HomeKnown_GoesToTheTop() {
            Guide guide = Build(boxes: BLOCK, mind: wanting(), home_known: true);
            first(guide: guide);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
            Assert.That(guide.Note, Does.Match("way [2-9]"), guide.Note);
        }

        [Test]
        public void Next_NotWantingTheTop_GivesNoTop() {
            Guide away = Build(boxes: BLOCK, mind: new StubMind(), home_known: false);
            first(guide: away);
            Assert.That(away.Note, Does.Not.Contain("top;"), away.Note);
            Guide home = Build(boxes: BLOCK, mind: new StubMind(), home_known: true);
            first(guide: home);
            Assert.That(home.Note, Does.Not.Contain("top;"), home.Note);
            Assert.That(home.Note, Does.Contain("way "), home.Note);
        }

        [Test]
        public void Next_WithNoMind_GivesNoTop() {
            Guide guide = Build(boxes: BLOCK, mind: null, home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test]
        public void Next_WantingTheTop_WithNoBlock_GivesAWayAndNoTop() {
            Guide guide = Build(boxes: FLOOR, mind: wanting(), home_known: true);
            first(guide: guide);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
            Assert.That(guide.Note, Does.Contain("way "), guide.Note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The trip

        [Test]
        public void Next_WithTheTripWay_AndAnEdgeNear_AndHomeFar_TakesTheTripToTheEdge() {
            uint seed = seedFor(point: Habit.GOAL, ways: Habit.GOAL_WAYS, way: 1);
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            var guide = new Guide(known: know) { Mind = new StubMind { Seed = seed } };
            guide.SeeHome(home_x: 0.5f, home_z: 20.5f);
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.GoalWay, Is.EqualTo(1));
            Assert.That(guide.Note, Does.Contain("trip;"), guide.Note);
        }

        [Test]
        public void Next_WithGoalWayTwo_AndTwoJumpsToHome_TakesTheTripToTheEdge() {
            Guide guide = firstOver(boxes: TWO_GAPS, way: 2);
            Assert.That(guide.GoalWay, Is.EqualTo(2));
            Assert.That(guide.Note, Does.Contain("trip;"), guide.Note);
        }

        [Test]
        public void Next_WithGoalWayTwo_AndOneJumpToHome_DoesNotTakeTheTrip() {
            Guide guide = firstOver(boxes: ONE_GAP, way: 2);
            Assert.That(guide.GoalWay, Is.EqualTo(2));
            Assert.That(guide.Note, Does.Contain("way "), guide.Note);
            Assert.That(guide.Note, Does.Not.Contain("trip;"), guide.Note);
        }

        [Test]
        public void Next_WithThePlainWay_HomeFar_GoesToHomeAndNotToAnEdge() {
            Known know = Make(boxes: LONG);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            var guide = new Guide(known: know) { Mind = new StubMind() };
            guide.SeeHome(home_x: 0.5f, home_z: 20.5f);
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Note, Does.Not.Contain("trip;"), guide.Note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The record of the log

        [Test, Description("After a call in which the walk gave buttons, Fill tells the part, the code, the kind, the step and the target")]
        public void Fill_WhenTheWalkGaveButtons_TellsTheStepAndTheTarget() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            first(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Part, Is.EqualTo('W'));
            Assert.That(record.Code, Is.InRange(1, 25));
            Assert.That(record.Kind, Is.EqualTo(1));
            Assert.That(record.StepCount, Is.GreaterThan(0));
            Assert.That(record.NoTarget, Is.EqualTo(0));
            Assert.That(record.TargetZ, Is.GreaterThan(2.5f));
            Assert.That(record.Far, Is.GreaterThan(0f));
        }

        [Test, Description("13.24: a jump to a floor with short room begins the walk with the cap of the room, and the record tells it")]
        public void Fill_ForAJumpToAShortFloor_TellsTheCapOfTheRoom() {
            Known know = Make(boxes: SHORT_GAP);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 4.0f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            var guide = new Guide(known: know) { Mind = new StubMind() };
            guide.SeeHome(home_x: 0.5f, home_z: 7.5f);
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 4.6f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Kind, Is.EqualTo(2));
            Assert.That(record.Cap, Is.GreaterThan(0f).And.LessThan(Ways.HIGH_SPEED));
        }

        [Test, Description("13.24: a step that is not a jump has no cap in the record")]
        public void Fill_ForARun_HasNoCap() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            first(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Cap, Is.EqualTo(0f));
        }

        [Test, Description("13.22 step 3: the wish is 1 for the way to Home, with the steps in the way and its cost")]
        public void Fill_WithTheWayToHome_GivesWishOneWithTheStepsAndTheCost() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            first(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Wish, Is.EqualTo(1));
            Assert.That(record.WishFirst, Is.EqualTo(record.StepCount));
            Assert.That(record.WishSecond, Is.GreaterThan(0f));
        }

        [Test, Description("13.22 rule 3: Next gives the heading of the body to the search, so a body facing away from Home has a way that costs more")]
        public void Fill_FacingAwayFromHome_GivesACostThatIsHigherByTheTurn() {
            var faced = new MoveRecord();
            var away = new MoveRecord();
            Guide ahead = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            ahead.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            ahead.Fill(record: ref faced);
            Guide behind = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            behind.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 180f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            behind.Fill(record: ref away);
            Assert.That(faced.Wish, Is.EqualTo(1));
            Assert.That(away.Wish, Is.EqualTo(1));
            Assert.That(away.WishSecond - faced.WishSecond, Is.EqualTo(1.5f).Within(0.01f));
        }

        [Test, Description("13.22 step 3: the wish is 3 for the trip to an edge")]
        public void Fill_WithTheTripToAnEdge_GivesWishThree() {
            Guide guide = firstOver(boxes: TWO_GAPS, way: 2);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(guide.Note, Does.Contain("trip;"), guide.Note);
            Assert.That(record.Wish, Is.EqualTo(3));
            Assert.That(record.WishFirst, Is.GreaterThan(0f));
            Assert.That(record.WishSecond, Is.GreaterThan(0f));
        }

        [Test, Description("13.22 step 3: the wish is 4 for the way to a top")]
        public void Fill_WithTheWayToATop_GivesWishFour() {
            Guide guide = Build(boxes: BLOCK, mind: wanting(), home_known: true);
            first(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
            Assert.That(record.Wish, Is.EqualTo(4));
            Assert.That(record.WishSecond, Is.GreaterThan(0f));
        }

        [Test, Description("13.22 step 3: the wish is 5 with no steps and no cost when there is no way")]
        public void Fill_WithNoWay_GivesWishFive() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 10.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 12, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Wish, Is.EqualTo(5));
            Assert.That(record.WishFirst + record.WishSecond, Is.EqualTo(0f));
        }

        [Test, Description("13.22 step 3: before any way is planned the wish is 0")]
        public void Fill_BeforeAnyWay_GivesWishZero() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            var record = new MoveRecord { Wish = 7, WishFirst = 1f, WishSecond = 1f };
            guide.Fill(record: ref record);
            Assert.That(record.Wish, Is.EqualTo(0));
            Assert.That(record.WishFirst + record.WishSecond, Is.EqualTo(0f));
        }

        [Test, Description("npc_log_spec 5.1 G01: a guide that has ended gives no button, and says so")]
        public void Fill_WhenTheGuideHasEnded_GivesG01() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 10.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 12, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            expectWhy(guide: guide, code: 6);
            guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.02);
            expectWhy(guide: guide, code: 1);
        }

        [Test, Description("npc_log_spec 5.1: 100 calls of Next and Fill after the first make no garbage")]
        public void Fill_AfterTheFirstCalls_MakesNoGarbage() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            var record = new MoveRecord();
            guide.Next(x: 0.5f, y: 9f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            guide.Fill(record: ref record);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 1; call <= 100; call++) {
                guide.Next(x: 0.5f, y: 9f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: call * 0.02);
                guide.Fill(record: ref record);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test, Description("npc_log_spec 5.1 G04: no floor leaf near the feet; the value is the height of the feet")]
        public void Fill_WithNoFloorNearTheFeet_GivesG04() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            guide.Next(x: 0.5f, y: 9f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            expectWhy(guide: guide, code: 4);
            Assert.That(whyOf(guide: guide).Item3, Is.EqualTo(9f).Within(0.001f));
        }

        [Test, Description("npc_log_spec 5.1 G02: the touch of Home is done, so the guide ends at home")]
        public void Fill_WhenTheTouchOfHomeIsDone_GivesG02() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 3, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var guide = new Guide(tree: tree, home_x: 1.5f, home_z: 1.5f);
            guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(whyOf(guide: guide).Item1.ToString(), Is.EqualTo("W"));
            for (int call = 1; call < 200 && !guide.Ended; call++) {
                guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: call * 0.02);
            }
            Assert.That(guide.Ended, Is.True);
            expectWhy(guide: guide, code: 2);
        }

        [Test, Description("npc_log_spec 5.1 G10 and the rule: on a desk level the body is at an edge leaf at frame 114, and no call of the first 120 has no part")]
        public void Fill_OnTheDeskLevel_GivesG10AtTheEdgeAndNeverNoPart() {
            DeskLevel level = DeskLevel.Of(number: 2);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know) { Mind = new StubMind { Seed = 0u } };
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            int at_edge = 0;
            for (int frame = 0; frame < 120; frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                (char part, int code, float value) = whyOf(guide: guide);
                Assert.That((int)part, Is.Not.EqualTo(0), "no part at frame " + frame);
                if (part == 'G' && code == 10 && at_edge == 0) {
                    at_edge = frame;
                    Assert.That(value, Is.GreaterThan(0f));
                }
                body.Step(held: held);
            }
            Assert.That(at_edge, Is.GreaterThan(0), "no G10 in the first 120 frames");
        }

        [Test, Description("After a call in the air the walk gave nothing: the part is G and the code 3, there is no target and its numbers are 0")]
        public void Fill_WhenTheWalkGaveNothing_HasNoReasonAndNoTarget() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: true);
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: false, time: 0.0);
            var record = new MoveRecord { Part = 'W', Code = 9, Value = 1f, Limit = 1f, Kind = 1, NoTarget = 0, TargetX = 1f, TargetZ = 1f, Leaf = 3, Far = 1f, Turn = 1f };
            guide.Fill(record: ref record);
            Assert.That(record.Part, Is.EqualTo('G'));
            Assert.That(record.Code, Is.EqualTo(3));
            Assert.That(record.Value + record.Limit, Is.EqualTo(0f));
            Assert.That(record.Kind, Is.EqualTo(0));
            Assert.That(record.NoTarget, Is.EqualTo(1));
            Assert.That(record.TargetX + record.TargetZ + record.Far + record.Turn, Is.EqualTo(0f));
            Assert.That(record.Leaf, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The notes

        [Test]
        public void Next_WhenTheGuideEndsWithNoWay_TheNoteHoldsTheCountsAndHome() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 10.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 12, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.Note, Does.Contain("no way from leaf "), guide.Note);
            Assert.That(guide.Note, Does.Contain(" known 0 edges 0 done 0 blocked 0 home (10,1)"), guide.Note);
        }

        [Test]
        public void Next_WhenTheBodyTurnsToLook_TheNoteHoldsWhatIsUnseenAndTheEdges() {
            Known know = Make(boxes: LONG);
            var guide = new Guide(known: know);
            var body = new DeskHuman(boxes: LONG, x: 0.5f, y: 1f + DeskHuman.FEET, z: 2.5f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            string note = "", all = "";
            for (int frame = 0; frame < 30 * 120 && !note.Contains("turn "); frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                note = guide.Note;
                if (note.Length > 0 && all.Length < 3000) {
                    all += note + " @(" + body.X.ToString("F1") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F1") + ")\n";
                }
                body.Step(held: held);
            }
            Assert.That(note, Does.Contain("turn "), all + " body(" + body.X + "," + body.Y + "," + body.Z + ") grounded " + body.Grounded + " boxes " + know.BoxCount + " home " + guide.HomeKnown + " ended " + guide.Ended + " leaf " + know.Map.Find(x: body.X, y: body.Y - DeskHuman.FEET + 0.1f, z: body.Z) + " solid " + know.Map.Solid(leaf: know.Map.Find(x: body.X, y: body.Y - DeskHuman.FEET + 0.1f, z: body.Z)) + " seen " + know.IsSeenAt(x: body.X, y: 1.5f, z: body.Z + 3f));
            Assert.That(note, Does.Match(" unseen \\d+ [01]{8} edges \\d+ fresh \\d+"), note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The levels, with a mind

        [TestCase(1, 0f, 1), TestCase(1, 0f, 2), TestCase(1, 0f, 3), TestCase(1, 0f, 4)]
        [Description("Level 1 is walked with a mind whose edge way is 1 to 4, from an empty known tree")]
        public void Next_OnLevelOne_WithEachEdgeWay_GetsToHome(int number, float home_feet, int edge_way) {
            walk(number: number, home_feet: home_feet, seed: seedFor(point: Habit.EDGE, ways: Habit.EDGE_WAYS, way: edge_way));
        }

        [TestCase(2, -5f, 1), TestCase(2, -5f, 2), TestCase(2, -5f, 3), TestCase(2, -5f, 4), TestCase(3, 5f, 1), TestCase(3, 5f, 2), TestCase(3, 5f, 3), TestCase(3, 5f, 4)]
        [Description("Levels 2 and 3 are walked with a mind whose edge way is 1 to 4, from an empty known tree")]
        public void Next_OnTheHigherLevels_WithEachEdgeWay_GetsToHome(int number, float home_feet, int edge_way) {
            walk(number: number, home_feet: home_feet, seed: seedFor(point: Habit.EDGE, ways: Habit.EDGE_WAYS, way: edge_way));
        }

        [TestCase(2, -5f), TestCase(3, 5f)]
        [Description("Levels 2 and 3 are walked with a mind that has a look way and an edge way")]
        public void Next_OnTheHigherLevels_WithAHabit_GetsToHome(int number, float home_feet) {
            walk(number: number, home_feet: home_feet, seed: seedFor(point: Habit.LOOK, ways: Habit.LOOK_WAYS, way: 2));
        }

        [Test]
        public void Next_WithAMindAndASeed_ManyFrames_MakeNoGarbage() {
            DeskLevel level = DeskLevel.Of(number: 1);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know) { Mind = new StubMind { Seed = seedFor(point: Habit.EDGE, ways: Habit.EDGE_WAYS, way: 3) } };
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            long bytes = 0;
            for (int frame = 0; frame < 900; frame++) {
                long before = GC.GetAllocatedBytesForCurrentThread();
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (frame >= 300) {
                    bytes += GC.GetAllocatedBytesForCurrentThread() - before;
                }
                body.Step(held: held);
            }
            Assert.That(bytes, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A mind that wants to climb: curiosity over fatigue.</summary>
        static StubMind wanting() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.3f);
            return mind;
        }

        /// <summary>The first seed, from 1 up, whose habit at the point has the way.</summary>
        static uint seedFor(int point, int ways, int way) {
            for (uint seed = 1u; seed < 10000u; seed++) {
                if (Habit.Of(seed: seed, point: point, ways: ways) == way) {
                    return seed;
                }
            }
            throw new InvalidOperationException("no seed gives the way " + way);
        }

        /// <summary>The first call of Next over the boxes, with Home at (0.5, 16.5) and a mind whose Goal way is the way.</summary>
        static Guide firstOver(float[,] boxes, int way) {
            Known know = Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            var guide = new Guide(known: know) { Mind = new StubMind { Seed = seedFor(point: Habit.GOAL, ways: Habit.GOAL_WAYS, way: way) } };
            guide.SeeHome(home_x: 0.5f, home_z: 16.5f);
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            return guide;
        }

        /// <summary>The part of the record must be G, and the code the one that is given.</summary>
        static void expectWhy(Guide guide, int code) {
            (char part, int found, float _) = whyOf(guide: guide);
            Assert.That(part.ToString(), Is.EqualTo("G"));
            Assert.That(found, Is.EqualTo(code));
        }

        static (char, int, float) whyOf(Guide guide) {
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            return (record.Part, record.Code, record.Value);
        }

        /// <summary>The first call of Next, with the body at (0.5, 1, 2.5) on the floor, heading ahead.</summary>
        static void first(Guide guide) {
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
        }

        /// <summary>
        /// A guide over what the eye of a body at (0.5, 1, 2.5) has seen of the boxes. With Home known, Home is at (0.5, 8.5), which is seen.
        /// </summary>
        static Guide Build(float[,] boxes, StubMind? mind, bool home_known) {
            Known know = Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            var guide = new Guide(known: know) { Mind = mind };
            if (home_known) {
                guide.SeeHome(home_x: 0.5f, home_z: 8.5f);
            }
            return guide;
        }

        /// <summary>Walks a level of the desk with a mind of the seed, from an empty known tree, and asserts that the body gets to Home.</summary>
        static void walk(int number, float home_feet, uint seed) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know) { Mind = new StubMind { Seed = seed } };
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            bool met = false;
            string notes = "";
            for (int frame = 0; frame < 90 * 120 && !met; frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.NoteLength > 0 && notes.Length < 6000) {
                    notes += guide.Note + " @(" + body.X.ToString("F2") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F2") + ")\n";
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "fell away, seed " + seed + "\n" + notes);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET) - home_feet) <= 0.6f;
            }
            Assert.That(met, Is.True, "seed " + seed + " ended at (" + body.X + ", " + body.Y + ", " + body.Z + ")\n" + notes);
        }

        /// <summary>Makes the true tree over the boxes and the known tree with none, over the same range of roots.</summary>
        static Known Make(float[,] boxes) {
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            int la = (int)Math.Floor(low_across), ha = (int)Math.Ceiling(high_across);
            int lu = (int)Math.Floor(low_up), hu = (int)Math.Ceiling(high_up) + ABOVE;
            int lh = (int)Math.Floor(low_ahead), hh = (int)Math.Ceiling(high_ahead);
            var truth = new Tree(boxes: boxes, low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            var known = new Tree(boxes: new float[0, 6], low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            return new Known(truth: truth, known: known, world: boxes, low_up: lu, high_up: hu);
        }
    }
}
