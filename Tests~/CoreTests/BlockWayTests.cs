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
    /// The blocks in the way (docs/modio_spec.md 13.58; TASK-154): the tops pick a block, the walk goes to the place before it, the
    /// climb climbs it, and the way goes on. The places of the body are set by each test: no body is walked here.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class BlockWayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 20f;

        /// <summary>The place of the body at the start, across and ahead, and the height of the floor.</summary>
        const float BODY_X = 0.5f, BODY_Z = 2.5f, FLOOR = 1f;

        /// <summary>The floor of the body: 6 m across, ahead 0 to 10.</summary>
        static readonly float[] WIDE = { 0f, 0f, 5f, 6f, 1f, 10f };

        /// <summary>A floor of 1 m across, so that a block of 1 m on it leaves no way round.</summary>
        static readonly float[] NARROW = { 0.5f, 0f, 5f, 1f, 1f, 10f };

        /// <summary>A block of 1 m straight ahead of the body, ahead 6 to 7.</summary>
        static readonly float[] BLOCK = { 0.5f, 1f, 6.5f, 1f, 1f, 1f };

        /// <summary>The same, 1.5 m across: a small floor and not a block.</summary>
        static readonly float[] BROAD = { 0.5f, 1f, 6.5f, 1.5f, 1f, 1f };

        /// <summary>A block whose top is level with the floor of the body, over a gap: it is got to by a jump.</summary>
        static readonly float[] ACROSS = { 0.5f, 0f, 6.5f, 1f, 1f, 1f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tree.SmallTop

        [Test, Description("13.58 rule 2: a top is small when its box is no more than the size both ways")]
        public void SmallTop_ABlockABroadBoxAndAFloor_IsTrueForTheBlockOnly() {
            Tree tree = GuideMindTests.Make(boxes: TopsNearTests.Of(WIDE, BLOCK)).Truth;
            Assert.That(tree.SmallTop(leaf: tree.Find(x: 0.5f, y: 2.1f, z: 6.5f), most: 1f), Is.True, "the block");
            Assert.That(tree.SmallTop(leaf: tree.Find(x: 0.5f, y: 1.1f, z: 2.5f), most: 1f), Is.False, "the floor");
            Tree broad = GuideMindTests.Make(boxes: TopsNearTests.Of(WIDE, BROAD)).Truth;
            Assert.That(broad.SmallTop(leaf: broad.Find(x: 0.5f, y: 2.1f, z: 6.5f), most: 1f), Is.False, "1.5 m across");
            Assert.That(broad.SmallTop(leaf: Tree.NO_LEAF, most: 1f), Is.False, "no leaf");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tops.FindBlock

        [Test, Description("13.58.3 row 1: a block is found though a floor is nearer by cost, and the way to it ends with a climb")]
        public void FindBlock_ABlockAndANearerFloor_IsTheBlock() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL, TopsNearTests.BLOCK), see: true);
            Assert.That(rig.Tops.FindBlock(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.SmallTop(leaf: goal, most: 1f), Is.True);
            Assert.That(rig.Trail.ViewWay[rig.Trail.ViewWay.Count - 1].Move, Is.EqualTo(CellMove.Climb));
        }

        [Test, Description("13.58 rule 2 and 13.58.4 row 1: a box of 1.5 m is not a block")]
        public void FindBlock_ABroadBox_IsNone() {
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BROAD), touch: null, asked: out _), Is.False);
        }

        [Test, Description("13.58.4 row 2: a small top that is got to by a jump is not picked as a block")]
        public void FindBlock_ASmallTopAcrossAGap_IsNone() {
            Assert.That(findIn(boxes: TopsNearTests.Of(TopsNearTests.START, ACROSS), touch: null, asked: out int asked), Is.False);
            Assert.That(asked, Is.GreaterThan(0), "it was looked for");
        }

        [Test, Description("13.58 rule 3: a block that was stood on, and one that was given up, are left out")]
        public void FindBlock_StoodOnOrGivenUp_IsNone() {
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BLOCK), touch: null, asked: out _), Is.True, "before");
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BLOCK), touch: (trail, key) => trail.StoodTops.Set(key: key), asked: out _), Is.False, "stood on");
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BLOCK), touch: (trail, key) => trail.FailedTops.Set(key: key), asked: out _), Is.False, "given up");
        }

        [Test, Description("13.58 rule 2: a small top that the body runs to is nearer, and the block further off is the one that is found")]
        public void FindBlock_ASmallLevelTopIsNearer_IsTheBlock() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(TopsNearTests.START, new float[] { 0.5f, 0f, 5.5f, 1f, 1f, 1f }, new float[] { -2.5f, 1f, 4.5f, 1f, 1f, 1f }), see: true);
            Assert.That(rig.Tops.FindBlock(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.LowUp(leaf: goal), Is.EqualTo(2f).Within(0.01f));
        }

        [Test, Description("13.58 rule 7: a block that is got to at less cost by a drop from a high floor is not picked")]
        public void FindBlock_ADropToTheBlockIsNearer_IsNone() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(WIDE, new float[] { -2f, 1f, 4.5f, 2f, 2f, 3f }, new float[] { -0.5f, 1f, 4.5f, 1f, 1f, 1f }), see: true);
            int high = rig.Tree.Find(x: -1.5f, y: 3.1f, z: 4.5f);
            Assert.That(rig.Tops.FindBlock(leaf: high, goal: out _), Is.False);
            Assert.That(rig.Trail.ViewWay[rig.Trail.ViewWay.Count - 1].Move, Is.EqualTo(CellMove.Drop), "the way that was not taken");
        }

        [Test, Description("13.58 rule 3: with the nearer block stood on or given up the other block is found")]
        public void FindBlock_TheNearerOfTwoIsLeftOut_IsTheOther([Values(true, false)] bool stood) {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(WIDE, new float[] { 0.5f, 1f, 4.5f, 1f, 1f, 1f }, new float[] { -2.5f, 1f, 6.5f, 1f, 1f, 1f }), see: true);
            int near = rig.Tree.TopKey(leaf: rig.Tree.Find(x: 0.5f, y: 2.1f, z: 4.5f));
            Assert.That(rig.Tops.FindBlock(leaf: rig.Body, goal: out int goal), Is.True);
            Assert.That(rig.Tree.TopKey(leaf: goal), Is.EqualTo(near), "the nearer one first");
            (stood ? rig.Trail.StoodTops : rig.Trail.FailedTops).Set(key: near);
            Assert.That(rig.Tops.FindBlock(leaf: rig.Body, goal: out goal), Is.True);
            Assert.That(rig.Tree.TopKey(leaf: goal), Is.Not.EqualTo(near));
        }

        [Test, Description("13.58 rule 2: a block behind by the rule of forward is left out")]
        public void FindBlock_BehindTheForward_IsNone() {
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BLOCK), touch: (trail, _) => trail.Forward.Set(heading_degrees: 180f), asked: out int asked), Is.False);
            Assert.That(asked, Is.EqualTo(0), "no search is made");
        }

        [Test, Description("13.58 rule 4: with no box that can be a block no leaf is asked")]
        public void FindBlock_NoSmallBoxNear_MakesNoSearch() {
            Assert.That(findIn(boxes: TopsNearTests.Of(TopsNearTests.START, TopsNearTests.LEVEL), touch: null, asked: out int asked), Is.False);
            Assert.That(asked, Is.EqualTo(0));
            Assert.That(findIn(boxes: TopsNearTests.Of(WIDE, BLOCK), touch: (trail, key) => trail.StoodTops.Set(key: key), asked: out asked), Is.False);
            Assert.That(asked, Is.EqualTo(0), "the one block was stood on");
        }

        [Test, Description("13.60: a block that was not seen gives no cause to search")]
        public void FindBlock_TheBlockIsNotSeen_MakesNoSearch() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(WIDE, BLOCK), see: false);
            Assert.That(rig.Tops.FindBlock(leaf: rig.Body, goal: out _), Is.False);
            Assert.That(rig.Tops.Asked, Is.EqualTo(0));
        }

        [Test, Description("13.58 rule 14: 50 looks for a block make no garbage")]
        public void FindBlock_50Times_MakesNoGarbage() {
            using var rig = new TopsNearTests.Rig(boxes: TopsNearTests.Of(WIDE, BLOCK), see: true);
            rig.Tops.FindBlock(leaf: rig.Body, goal: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            bool found = true;
            for (int n = 0; n < 50; n++) {
                found &= rig.Tops.FindBlock(leaf: rig.Body, goal: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(found, Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide

        [Test, Description("13.58.3 row 1: with a mind that wants no top the block is the goal, and the run ends before its face, 0.5 m or more from it")]
        public void Next_HomeNotKnown_GoesToThePlaceBeforeTheBlock() {
            Guide guide = guideOf(WIDE, BLOCK);
            WalkButtons held = plan(guide: guide, z: BODY_Z, time: 0.0);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            Assert.That(guide.TargetX, Is.EqualTo(0.5f).Within(0.13f));
            Assert.That(guide.TargetZ, Is.LessThanOrEqualTo(5.5f).And.GreaterThan(3f), guide.Note);
        }

        [Test, Description("13.58.3 row 4: with Home known, on a level way, the block is not the goal")]
        public void Next_HomeKnown_DoesNotGoToTheBlock() {
            Guide guide = guideOf(WIDE, BLOCK);
            guide.SeeHome(home_x: 0.5f, home_z: 0.5f);
            plan(guide: guide, z: BODY_Z, time: 0.0);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test, Description("13.58 rules 9 and 13: at the place the climb begins, with G12 and the kind 3")]
        public void Next_AtThePlaceBeforeTheBlock_Climbs() {
            Guide guide = guideOf(WIDE, BLOCK);
            double time = toTheClimb(guide: guide, held: out WalkButtons held);
            Assert.That(guide.Climbing, Is.True, "at " + time);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            Assert.That(record.Part, Is.EqualTo('G'));
            Assert.That(record.Code, Is.EqualTo(12));
            Assert.That(record.Kind, Is.EqualTo(3));
        }

        [Test, Description("13.58 rule 11: the climb that is done is told to the mind, the top is stood on, and the block is not the goal again")]
        public void Next_OnTheTop_TellsTheMind_AndTheBlockIsNoGoalAgain() {
            var mind = new StubMind();
            Guide guide = guideOf(WIDE, BLOCK);
            guide.Mind = mind;
            double time = toTheClimb(guide: guide, held: out _);
            float curiosity = mind.Curiosity;
            int stood = guide.StoodTops.Count;
            guide.Next(x: BODY_X, y: FLOOR + 1f + Guide.FEET, z: 6.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time + 0.9);
            Assert.That(guide.Climbing, Is.False);
            Assert.That(mind.Curiosity, Is.LessThan(curiosity));
            Assert.That(guide.StoodTops.Count, Is.EqualTo(stood + 1));
            plan(guide: guide, z: BODY_Z, time: time + 3.0);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test, Description("13.58 rule 11: the way goes on after the climb: the same steps, the next one, and no new plan")]
        public void Next_OnTheTopOfABlockOnTheWayToHome_KeepsTheWay() {
            Guide guide = guideOf(NARROW, BLOCK);
            guide.SeeHome(home_x: 0.5f, home_z: 9.5f);
            double time = toTheClimb(guide: guide, held: out _);
            var before = new MoveRecord();
            guide.Fill(record: ref before);
            guide.Next(x: BODY_X, y: FLOOR + 1f + Guide.FEET, z: 6.2f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time + 0.9);
            var after = new MoveRecord();
            guide.Fill(record: ref after);
            Assert.That(guide.Climbing, Is.False);
            Assert.That(after.StepCount, Is.EqualTo(before.StepCount));
            Assert.That(after.StepAt, Is.GreaterThanOrEqualTo(before.StepAt));
            Assert.That(guide.Note, Does.Not.Contain("way "), guide.Note);
            Assert.That(after.Kind, Is.GreaterThan(0), "it walks");
        }

        [Test, Description("13.58 rule 12: a climb that falls is given up: the top is kept as given up, and the next goal is another")]
        public void Next_AFallInTheClimb_GivesTheBlockUp() {
            Guide guide = guideOf(WIDE, BLOCK);
            double time = toTheClimb(guide: guide, held: out _);
            guide.Next(x: BODY_X, y: FLOOR - 0.7f + Guide.FEET, z: 5.5f, heading: 0f, speed: 0f, speed_up: -3f, grounded: false, time: time + 0.5);
            Assert.That(guide.Climbing, Is.False);
            Assert.That(guide.FailedTops.Count, Is.EqualTo(1));
            plan(guide: guide, z: BODY_Z, time: time + 2.0);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test, Description("13.58.3 row 4: with Home known and no way to it the edges are gone to, and no block")]
        public void Next_HomeKnownWithNoWay_DoesNotGoToTheBlock() {
            Guide guide = guideOf(WIDE, BLOCK);
            guide.SeeHome(home_x: 0.5f, home_z: 50f);
            plan(guide: guide, z: BODY_Z, time: 0.0);
            Assert.That(guide.NoHomeWay, Is.True);
            Assert.That(guide.Note, Does.Not.Contain("top;"), guide.Note);
        }

        [Test, Description("13.58 rule 8: from aside, near the block, the run ends on the line of the middle, 0.5 m or more from the face, and not at its leaf")]
        public void Next_FromAsideNearTheBlock_RunsToThePlaceAndNotToTheLeaf() {
            Guide guide = guideOf(WIDE, BLOCK);
            guide.Next(x: 1.2f, y: FLOOR + Guide.FEET, z: 4.6f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.TargetX, Is.EqualTo(0.5f).Within(0.13f));
            Assert.That(guide.TargetZ, Is.EqualTo(5.25f).Within(0.01f), "the middle of its leaf is at 5.5");
        }

        [Test, Description("13.58 rule 8: the place is in another leaf than the one of the step, and the climb begins there with no new plan")]
        public void Next_ThePlaceIsInAnotherLeaf_ClimbsWithNoNewPlan() {
            Guide guide = guideOf(WIDE, new float[] { 0f, 1f, 5f, 1f, 1f, 1f });
            guide.Next(x: 0.1f, y: FLOOR + Guide.FEET, z: 3f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            float x = guide.TargetX, z = guide.TargetZ;
            Assert.That(x, Is.LessThan(0f), "over the line between two leaves");
            Assert.That(guide.Climbing, Is.False);
            for (int call = 1; call < 20 && !guide.Climbing; call++) {
                guide.Next(x: x, y: FLOOR + Guide.FEET, z: z, heading: guide.TargetOff, speed: 0f, speed_up: 0f, grounded: true, time: 1.0 + (call * 0.02));
                Assert.That(guide.Note, Does.Not.Contain("way "), guide.Note);
            }
            Assert.That(guide.Climbing, Is.True);
        }

        [Test, Description("13.58 rule 9: a block to the right or to the left is climbed toward it")]
        public void Next_ABlockAtTheSide_IsClimbedTowardIt([Values(1f, -1f)] float side) {
            Guide guide = guideOf(new float[] { side * 5f, 0f, 1.5f, 12f, 1f, 1f }, new float[] { side * 3.5f, 1f, 1.5f, 1f, 1f, 1f });
            WalkButtons held = WalkButtons.None;
            float x = side * 0.5f, z = 1.5f;
            for (int call = 0; call < 20 && !guide.Climbing; call++) {
                held = guide.Next(x: x, y: FLOOR + Guide.FEET, z: z, heading: side * 90f, speed: 0f, speed_up: 0f, grounded: true, time: call * 0.02);
                if (!guide.Climbing) {
                    x = guide.TargetX;
                    z = guide.TargetZ;
                }
            }
            Assert.That(guide.Climbing, Is.True, guide.Note);
            Assert.That(held, Is.EqualTo(WalkButtons.Run | WalkButtons.Up));
        }

        [Test, Description("13.58 rule 11: on the top, in the next leaf of the way, the way goes on from it")]
        public void Next_OnTheNextLeafOfTheTop_GoesOnFromIt() {
            Guide guide = guideOf(NARROW, new float[] { 0.75f, 1f, 6.5f, 1f, 1f, 1f });
            guide.SeeHome(home_x: 0.5f, home_z: 9.5f);
            MoveRecord record = afterTheClimb(guide: guide, x: 0.75f, z: 6.65f);
            Assert.That(guide.Note, Does.Not.Contain("way "), guide.Note);
            Assert.That(record.Kind, Is.EqualTo(4), "the drop from the block is next: " + guide.Note);
        }

        [Test, Description("13.58 rule 11: on the top, in a leaf that is not on the way, a run on the top comes first, and no new way")]
        public void Next_OnAnotherLeafOfTheTop_KeepsTheWay() {
            Guide guide = guideOf(new float[] { 1f, 0f, 5f, 1f, 1f, 10f }, new float[] { 1f, 1f, 6.5f, 1f, 1f, 1f });
            guide.SeeHome(home_x: 0.5f, home_z: 9.5f);
            MoveRecord record = afterTheClimb(guide: guide, x: 1.3f, z: 6.4f);
            Assert.That(guide.Note, Does.Not.Contain("way "), guide.Note);
            Assert.That(record.Kind, Is.EqualTo(1), guide.Note);
            Assert.That(guide.TargetX, Is.LessThan(1f), "to the leaf of the way");
            Assert.That(guide.TargetZ, Is.GreaterThan(6.4f).And.LessThan(7f), "on the top, and not back");
        }

        [Test, Description("13.58 rule 11: a climb to a wide floor, that ends in a leaf that is not on the way, is followed by a new plan")]
        public void Next_OnAnotherLeafOfAWideFloor_MakesANewPlan() {
            Guide guide = guideOf(new float[] { 0.5f, 0f, 2.5f, 1f, 1f, 5f }, new float[] { 2f, 0f, 7.5f, 4f, 2f, 5f });
            guide.SeeHome(home_x: 0.5f, home_z: 9.5f);
            afterTheClimb(guide: guide, x: 1.5f, z: 5.6f);
            Assert.That(guide.Note, Does.Contain("way "), guide.Note);
        }

        [Test, Description("13.58 rule 12: a climb on the way to Home that falls is kept as given up, and a new way is made")]
        public void Next_AFallOnTheWayToHome_IsKept_AndTheWayIsMadeAgain() {
            Guide guide = guideOf(NARROW, BLOCK);
            guide.SeeHome(home_x: 0.5f, home_z: 9.5f);
            double time = toTheClimb(guide: guide, held: out _);
            guide.Next(x: BODY_X, y: FLOOR - 0.7f + Guide.FEET, z: 5.5f, heading: 0f, speed: 0f, speed_up: -3f, grounded: false, time: time + 0.5);
            Assert.That(guide.FailedTops.Count, Is.EqualTo(1));
            Assert.That(guide.WayPlaces(into: new float[30]), Is.EqualTo(0), "the way is let go");
            plan(guide: guide, z: 5.5f, time: time + 2.0);
            Assert.That(guide.Note, Does.Contain("way "), guide.Note);
        }

        [Test, Description("13.58 rule 3: a run to the block that does not end leaves the block out as well")]
        public void Next_TheRunToTheBlockFails_LeavesTheBlockOut() {
            Guide guide = guideOf(WIDE, BLOCK);
            plan(guide: guide, z: BODY_Z, time: 0.0);
            Assert.That(guide.Note, Does.Contain("top;"), guide.Note);
            plan(guide: guide, z: BODY_Z, time: 8.0);
            Assert.That(guide.FailedTops.Count, Is.EqualTo(1), guide.Note);
        }

        [Test, Description("13.59: after a climb that ends near a side of a block off the lines the guide has a floor under it, and goes on")]
        public void Next_OnTheTopNearASide_IsNotLostWithNoFloor([Values(6.27f, 6.4f, 6.75f, 7.1f, 7.22f)] float z) {
            Guide guide = guideOf(WIDE, new float[] { 0.5f, 1f, 6.748f, 1f, 1f, 1f });
            MoveRecord record = afterTheClimb(guide: guide, x: 0.5f, z: z);
            Assert.That(guide.Note, Does.Contain("done;"), guide.Note);
            Assert.That(record.Part == 'G' && record.Code == 4, Is.False, "no floor under the body");
        }

        [Test, Description("13.58 rule 14: the calls of a climb make no garbage")]
        public void Next_InTheClimb_MakesNoGarbage() {
            Guide guide = guideOf(WIDE, BLOCK);
            double time = toTheClimb(guide: guide, held: out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 1; n <= 100; n++) {
                guide.Next(x: BODY_X, y: FLOOR + (n * 0.005f) + Guide.FEET, z: 5.8f, heading: 0f, speed: 0f, speed_up: 0f, grounded: false, time: time + (n * 0.01));
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(guide.Climbing, Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Looks for a block over the boxes, after the trail was touched with the key of the block (the last box).</summary>
        static bool findIn(float[,] boxes, Action<Trail, int>? touch, out int asked) {
            using var rig = new TopsNearTests.Rig(boxes: boxes, see: true);
            int last = boxes.GetLength(0) - 1;
            int top = rig.Tree.Find(x: boxes[last, 0], y: boxes[last, 1] + boxes[last, 4] + 0.1f, z: boxes[last, 2]);
            touch?.Invoke(rig.Trail, rig.Tree.TopKey(leaf: top));
            bool found = rig.Tops.FindBlock(leaf: rig.Body, goal: out _);
            asked = rig.Tops.Asked;
            return found;
        }

        /// <summary>A guide that has seen the boxes from over them, with Home not known and no mind that wants a top.</summary>
        static Guide guideOf(params float[][] boxes) {
            Known know = GuideMindTests.Make(boxes: TopsNearTests.Of(boxes));
            know.Look(eye_x: BODY_X, eye_y: 5f, eye_z: 1.5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            know.Look(eye_x: BODY_X, eye_y: 5f, eye_z: 9f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
            return new Guide(known: know) { Mind = new StubMind() };
        }

        /// <summary>One plan with the body at rest on the floor, looking ahead.</summary>
        static WalkButtons plan(Guide guide, float z, double time) {
            return guide.Next(x: BODY_X, y: FLOOR + Guide.FEET, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time);
        }

        /// <summary>The record of the call after a climb that was done, with the body on the top at the place given.</summary>
        static MoveRecord afterTheClimb(Guide guide, float x, float z) {
            double time = toTheClimb(guide: guide, held: out _);
            Assert.That(guide.Climbing, Is.True, "the climb begins: " + guide.Note + " " + guide.TargetX + " " + guide.TargetZ);
            guide.Next(x: x, y: FLOOR + 1f + Guide.FEET, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time + 0.9);
            Assert.That(guide.Climbing, Is.False, "the climb is done");
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            return record;
        }

        /// <summary>Plans, then puts the body at the target of the run, at rest, till the climb begins; gives the time.</summary>
        static double toTheClimb(Guide guide, out WalkButtons held) {
            held = plan(guide: guide, z: BODY_Z, time: 0.0);
            float x = guide.TargetX, z = guide.TargetZ;
            double time = 1.0;
            for (int call = 0; call < 20 && !guide.Climbing; call++) {
                time += 0.02;
                held = guide.Next(x: x, y: FLOOR + Guide.FEET, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time);
            }
            return time;
        }
    }
}
