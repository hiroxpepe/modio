// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Fast tests of the guide: the way to Home on each level, and the small worlds for the garbage, the target and the end.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideFastTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        const int ABOVE = 3;

        const float REACH = 20f;


        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The way to Home on each level

        [TestCase(1), TestCase(2), TestCase(3)]
        public void Find_OnEachDeskLevel_GivesAWayFromTheStartToHome(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            Tree tree = DeskTree(boxes: level.Boxes);
            var joins = new Joins(tree: tree);
            var search = new Search(tree: tree, ways: new Ways(tree: tree, joins: joins));
            int start = joins.NearFloor(x: 0f, feet: 0f, z: 0f);
            var way = new List<Step>();
            Assert.That(start, Is.Not.EqualTo(Tree.NO_LEAF));
            Assert.That(search.Find(leaf: start, goal_x: level.HomeX, goal_z: level.HomeZ, way: way), Is.True);
            Assert.That(way.Count, Is.GreaterThan(0));
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        public void Find_OnEachDeskLevel_CallsStepsAtMostOnceForEachFloorLeaf(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            Tree tree = DeskTree(boxes: level.Boxes);
            var joins = new Joins(tree: tree);
            var ways = new Ways(tree: tree, joins: joins);
            var search = new Search(tree: tree, ways: ways);
            int start = joins.NearFloor(x: 0f, feet: 0f, z: 0f);
            Assert.That(search.Find(leaf: start, goal_x: level.HomeX, goal_z: level.HomeZ, way: new List<Step>()), Is.True);
            Assert.That(ways.Calls, Is.GreaterThan(0));
            Assert.That(ways.Calls, Is.LessThanOrEqualTo(floorLeaves(tree: tree)));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The small worlds

        [Test]
        public void Next_OverAGapInASmallWorld_MakesNoGarbageAfterTheFirstFrames() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 7f, 0f, 1.5f, 4f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 9, low_up: 0, high_up: 4, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var body = new Seat(x: 0.5f, y: 1f + CellGuide.FEET, z: 1.5f, heading: 0f);
            var guide = new Guide(tree: tree, home_x: 8.5f, home_z: 1.5f);
            long bytes = 0;
            for (int frame = 0; frame < 600; frame++) {
                body.Put(x: 0.5f + (frame * (8f / 600f)), y: body.Y, z: body.Z);
                long before = GC.GetAllocatedBytesForCurrentThread();
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)Seat.FRAME);
                if (frame >= 60) {
                    bytes += GC.GetAllocatedBytesForCurrentThread() - before;
                }
                body.Step(held: held);
            }
            Assert.That(bytes, Is.EqualTo(0));
        }

        [Test]
        public void Next_OnAShortFloor_ReachesHomeAndTheGuideEnds() {
            var boxes = new float[,] { { 2f, 0f, 1.5f, 4f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 4, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var body = new Seat(x: 0.5f, y: 1f + CellGuide.FEET, z: 1.5f, heading: 0f);
            var guide = new Guide(tree: tree, home_x: 3.5f, home_z: 1.5f);
            for (int frame = 0; frame < 90 * 120 && !guide.Ended; frame++) {
                body.Put(x: Math.Min(0.5f + (frame * 0.01f), 3.5f), y: body.Y, z: body.Z);
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)Seat.FRAME);
                body.Step(held: held);
            }
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.ReachedHome, Is.True);
        }

        [Test]
        public void Target_WhileWalkingOnAShortFloor_IsTheTargetOfTheWalk() {
            var boxes = new float[,] { { 2f, 0f, 1.5f, 4f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 4, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var body = new Seat(x: 0.5f, y: 1f + CellGuide.FEET, z: 1.5f, heading: 0f);
            var guide = new Guide(tree: tree, home_x: 3.5f, home_z: 1.5f);
            guide.Plan(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0);
            float to_x = guide.TargetX - body.X, to_z = guide.TargetZ - body.Z;
            Assert.That(guide.TargetFar, Is.GreaterThan(0.1f));
            Assert.That(guide.TargetFar, Is.EqualTo((float)Math.Sqrt((to_x * to_x) + (to_z * to_z))).Within(0.001f));
            Assert.That(Math.Abs(guide.TargetOff), Is.LessThanOrEqualTo(180f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What is seen

        [Test]
        public void Look_AtTheFirstLook_DoesNotMarkALeafBehindTheBodyAsSeen() {
            Known know = Make(boxes: DeskLevel.Of(number: 1).Boxes);
            know.Look(eye_x: 0f, eye_y: CellGuide.FEET + 1.6f, eye_z: 0f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            Assert.That(know.IsSeenAt(x: 0f, y: 0.5f, z: -3f), Is.False);
        }

        [Test]
        public void Next_WhenTheBodyTurnsToLook_TheNoteHoldsWhatIsUnseenAndTheEdges() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know);
            var body = new Seat(x: 0.5f, y: 1f + CellGuide.FEET, z: 2.5f, heading: 0f);
            string note = "";
            for (int frame = 0; frame < 30 * 120 && !note.Contains("turn "); frame++) {
                if (frame % 60 == 59 && guide.TargetFar > 0f) {
                    body.Put(x: guide.TargetX, y: body.Y, z: guide.TargetZ);
                }
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)Seat.FRAME);
                note = guide.Note;
                body.Step(held: held);
            }
            Assert.That(note, Does.Contain("turn "), note);
            Assert.That(note, Does.Match(" unseen \\d+ [01]{8} edges \\d+ fresh \\d+"), note);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>How many floor leaves the tree has.</summary>
        static int floorLeaves(Tree tree) {
            var leaves = new int[Tree.LEAVES_IN_ROOT];
            int floors = 0;
            for (int across = -20; across < 40; across++) {
                for (int up = -6; up < 20; up++) {
                    for (int ahead = -20; ahead < 60; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: leaves);
                        for (int n = 0; n < count; n++) {
                            if (tree.Floor(leaf: leaves[n])) {
                                floors++;
                            }
                        }
                    }
                }
            }
            return floors;
        }

        /// <summary>The tree of the boxes of a desk level, with the range from the boxes.</summary>
        static Tree DeskTree(float[,] boxes) {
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
            return new Tree(
                boxes: boxes,
                low_across: (int)Math.Floor(low_across), high_across: (int)Math.Ceiling(high_across),
                low_up: (int)Math.Floor(low_up), high_up: (int)Math.Ceiling(high_up),
                low_ahead: (int)Math.Floor(low_ahead), high_ahead: (int)Math.Ceiling(high_ahead),
                most_nodes: POOL);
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
