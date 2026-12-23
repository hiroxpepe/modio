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
    /// The guide over the leaves with a mind: the habit and its note, the wish and the note of the end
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

        /// <summary>How many frames the guide may take to think and to get to its first edge leaf (docs/modio_spec.md 13.28).</summary>
        const int THINK_FRAMES = 600;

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
            int look = Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            Guide guide = Build(boxes: FLOOR, mind: new StubMind { Seed = seed }, home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.StartWith("doors fear 50 fatigue 50; seed 12345; habit " + look + "; curiosity 50; "), guide.Note);
            Assert.That(guide.LookWay, Is.EqualTo(look));
        }

        [Test]
        public void Next_FirstCall_WithNoSeed_GivesTheHabitAsZero() {
            Guide guide = Build(boxes: FLOOR, mind: new StubMind(), home_known: false);
            first(guide: guide);
            Assert.That(guide.Note, Does.StartWith("doors fear 50 fatigue 50; habit 0; curiosity 50; "), guide.Note);
            Assert.That(guide.LookWay, Is.EqualTo(0));
        }

        [Test]
        public void Next_WithNoMind_GivesNoHabitNote_AndTheSecondCallNeitherDoesWithAMind() {
            Guide plain = Build(boxes: FLOOR, mind: null, home_known: false);
            first(guide: plain);
            Assert.That(plain.Note, Does.Not.Contain("habit"));
            Assert.That(plain.LookWay, Is.EqualTo(0));
            Guide minded = Build(boxes: FLOOR, mind: new StubMind { Seed = 7u }, home_known: false);
            first(guide: minded);
            Assert.That(minded.Note, Does.Contain("habit"));
            minded.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.1);
            Assert.That(minded.Note, Does.Not.Contain("habit"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The top

        [Test, Description("13.4.5 row 3: before Home is seen a block comes first, with no mind too")]
        public void Next_WithABlock_HomeNotKnown_IsRowThree() {
            expectWish(guide: Build(boxes: BLOCK, mind: null, home_known: false), row: 3);
        }

        [Test, Description("13.4.5 rows 1 and 4: with Home in line it is walked to, and no top is wanted before it")]
        public void Next_WantingTheTop_WithHomeInLine_IsRowOne() {
            expectWish(guide: Build(boxes: BLOCK, mind: wanting(), home_known: true), row: 1);
        }

        [Test, Description("13.4.5 row 4: with Home off this top a higher top is taken when it is wanted")]
        public void Next_WantingTheTop_WithHomeFar_IsRowFour() {
            Guide guide = Build(boxes: BLOCK, mind: wanting(), home_known: false);
            guide.SeeHome(home_x: 0.5f, home_z: 40f);
            expectWish(guide: guide, row: 4);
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
            var record = new MoveRecord();
            float x = 0.5f, z = 4.6f, heading = 0f;
            // The body is put at the end of each run and at the heading of each turn: the jump with little room comes after the places (13.4.5 row 8).
            for (int call = 0; call < 2000 && record.Kind != 2; call++) {
                WalkButtons held = guide.Next(x: x, y: 1f + Guide.FEET, z: z, heading: heading, speed: 0f, speed_up: 0f, grounded: true, time: call * 0.02);
                guide.Fill(record: ref record);
                heading += held == WalkButtons.Right ? 5f : held == WalkButtons.Left ? -5f : 0f;
                (x, z) = record.Kind == 1 ? (record.TargetX, record.TargetZ) : (x, z);
            }
            Assert.That(record.StepCount, Is.GreaterThan(0));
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

        [Test, Description("npc_log_spec 4: with nothing to go to the wish is 11, with no top and no leaf, and G06")]
        public void Fill_WithNothingToGoTo_GivesWishEleven() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 10.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 12, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            toTheEnd(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Wish, Is.EqualTo(11));
            Assert.That(record.WishFirst + record.WishSecond, Is.EqualTo(0f));
        }

        [Test, Description("npc_log_spec 4: before any pick the wish is 0")]
        public void Fill_BeforeAnyPick_GivesWishZero() {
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
            toTheEnd(guide: guide);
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
            toTheEnd(guide: guide);
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.Note, Does.Contain("no way from leaf "), guide.Note);
            Assert.That(guide.Note, Does.Contain(" known 0 edges 0 used 0 blocked 0 home (10,1)"), guide.Note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The levels, with a mind

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A mind that wants to climb: curiosity over fatigue.</summary>
        internal static StubMind wanting() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.3f);
            return mind;
        }

        /// <summary>The first call over the boxes picks from the row, and the wish tells it with a top or more and the leaf.</summary>
        static void expectWish(Guide guide, int row) {
            first(guide: guide);
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Wish, Is.EqualTo(row), guide.Note);
            Assert.That(record.WishFirst, Is.GreaterThan(0f));
            Assert.That(record.WishSecond, Is.GreaterThan(0f));
            Assert.That(guide.Note, Does.Contain("row " + row + " tops "), guide.Note);
        }

        /// <summary>Calls the guide with the body at the middle of the first floor, facing the way that it turned to, till it ends.</summary>
        static void toTheEnd(Guide guide) {
            float heading = 0f;
            for (int call = 0; call < 1000 && !guide.Ended; call++) {
                WalkButtons held = guide.Next(x: 1.5f, y: 1f + Guide.FEET, z: 1.5f, heading: heading, speed: 0f, speed_up: 0f, grounded: true, time: call * 0.02);
                heading += held == WalkButtons.Right ? 5f : held == WalkButtons.Left ? -5f : 0f;
            }
            Assert.That(guide.Ended, Is.True);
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
        internal static void first(Guide guide) {
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
        }

        /// <summary>
        /// A guide over what the eye of a body at (0.5, 1, 2.5) has seen of the boxes. With Home known, Home is at (0.5, 8.5), which is seen.
        /// </summary>
        internal static Guide Build(float[,] boxes, StubMind? mind, bool home_known) {
            Known know = Make(boxes: boxes);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f, look_down: true);
            var guide = new Guide(known: know) { Mind = mind };
            if (home_known) {
                guide.SeeHome(home_x: 0.5f, home_z: 8.5f);
            }
            return guide;
        }

        /// <summary>Makes what is known over the tree of the boxes, with nothing seen.</summary>
        internal static Known Make(float[,] boxes) {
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
            return new Known(truth: truth, world: boxes);
        }
    }
}
