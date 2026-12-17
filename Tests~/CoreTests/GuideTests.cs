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
    /// The guide over the leaves of a cell tree, with Home known: the NPC on the desk body gets to Home (docs/modio_spec.md 13.5; TASK-111b).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        [Description("The NPC, on the desk body, gets to Home by itself over the leaves, with Home known")]
        public void Next_OnTheDeskBody_GetsToHome(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: DeskTree(boxes: boxes), home_x: level.HomeX, home_z: level.HomeZ);
            bool met = false;
            string notes = "";
            for (int frame = 0; frame < 90 * 120 && !met; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.Note.Length > 0) {
                    notes += guide.Note + " @(" + body.X.ToString("F2") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F2") + ")\n";
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "fell away\n" + notes);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET) - home_feet) <= 0.6f;
            }
            Assert.That(met, Is.True, "ended at (" + body.X + ", " + body.Y + ", " + body.Z + ")\n" + notes);
        }

        [Test, Description("While a step is walked, the guide tells its target, how far it is and the turn to face it")]
        public void Target_WhileWalking_IsTheTargetOfTheWalk() {
            DeskLevel level = DeskLevel.Of(number: 1);
            float[,] boxes = level.Boxes;
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: DeskTree(boxes: boxes), home_x: level.HomeX, home_z: level.HomeZ);
            guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0);
            float to_x = guide.TargetX - body.X, to_z = guide.TargetZ - body.Z;
            Assert.That(guide.TargetFar, Is.GreaterThan(0.1f));
            Assert.That(guide.TargetFar, Is.EqualTo((float)Math.Sqrt((to_x * to_x) + (to_z * to_z))).Within(0.001f));
            Assert.That(Math.Abs(guide.TargetOff), Is.LessThanOrEqualTo(180f));
        }

        [Test]
        public void ReachedHome_AfterTheWalkToHome_IsTrueAndTheGuideEnds() {
            DeskLevel level = DeskLevel.Of(number: 1);
            float[,] boxes = level.Boxes;
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: DeskTree(boxes: boxes), home_x: level.HomeX, home_z: level.HomeZ);
            for (int frame = 0; frame < 90 * 120 && !guide.Ended; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                body.Step(held: held);
            }
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.ReachedHome, Is.True);
        }

        [Test]
        public void Next_WhenNoWayToHomeIsFound_EndsWithoutReachingHome() {
            var boxes = new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 10.5f, 0f, 1.5f, 3f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 12, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var body = new DeskHuman(boxes: boxes, x: 1.5f, y: 1f + DeskHuman.FEET, z: 1.5f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: tree, home_x: 10.5f, home_z: 1.5f);
            for (int frame = 0; frame < 600 && !guide.Ended; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                body.Step(held: held);
            }
            Assert.That(guide.Ended, Is.True);
            Assert.That(guide.ReachedHome, Is.False);
        }

        [Test]
        public void Next_OnLevelOne_ManyFrames_MakeNoGarbage() {
            DeskLevel level = DeskLevel.Of(number: 1);
            float[,] boxes = level.Boxes;
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: DeskTree(boxes: boxes), home_x: level.HomeX, home_z: level.HomeZ);
            long bytes = 0;
            for (int frame = 0; frame < 600; frame++) {
                long before = GC.GetAllocatedBytesForCurrentThread();
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (frame >= 60) {
                    bytes += GC.GetAllocatedBytesForCurrentThread() - before;
                }
                body.Step(held: held);
            }
            Assert.That(bytes, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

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
    }
}
