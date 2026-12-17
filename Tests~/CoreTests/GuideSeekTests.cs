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
    /// The guide over the leaves, with Home not known: it knows only what the eye has seen, goes to the edges, looks round and
    /// gets to Home when it sees it (docs/modio_spec.md 13.5; TASK-111b-2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideSeekTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>The reach of the eye in these runs (as in the cell tests of TASK-077).</summary>
        const float REACH = 20f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        [Description("The known tree starts empty; each frame the eye puts in what it sees; Home is known only when seen")]
        public void Next_KnowingOnlyWhatItSaw_GetsToHome(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know);
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            bool met = false;
            bool looked = false;
            bool behind_seen = false;
            string notes = "";
            for (int frame = 0; frame < 90 * 120 && !met; frame++) {
                know.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                if (!looked) {
                    looked = true;
                    behind_seen = know.IsSeenAt(x: 0f, y: 0.5f, z: -3f);
                }
                if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.NoteLength > 0) {
                    notes += guide.Note + " @(" + body.X.ToString("F2") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F2") + ")\n";
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "fell away\n" + notes);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET) - home_feet) <= 0.6f;
            }
            Assert.That(behind_seen, Is.False, "a leaf behind the body was marked as seen at the first look");
            Assert.That(met, Is.True, "ended at (" + body.X + ", " + body.Y + ", " + body.Z + ") boxes=" + know.BoxCount + "\n" + notes);
        }

        [Test]
        public void HomeKnown_AtTheStart_IsFalse_AndAfterSeeHome_IsTrue() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var guide = new Guide(known: Make(boxes: level.Boxes));
            Assert.That(guide.HomeKnown, Is.False);
            guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
            Assert.That(guide.HomeKnown, Is.True);
        }

        [Test]
        public void Next_OnLevelOne_ManyFrames_MakeNoGarbage() {
            DeskLevel level = DeskLevel.Of(number: 1);
            float[,] boxes = level.Boxes;
            Known know = Make(boxes: boxes);
            var guide = new Guide(known: know);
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
            int lu = (int)Math.Floor(low_up), hu = (int)Math.Ceiling(high_up);
            int lh = (int)Math.Floor(low_ahead), hh = (int)Math.Ceiling(high_ahead);
            var truth = new Tree(boxes: boxes, low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            var known = new Tree(boxes: new float[0, 6], low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            return new Known(truth: truth, known: known, world: boxes, low_up: lu, high_up: hu);
        }
    }
}
