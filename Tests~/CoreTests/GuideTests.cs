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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The places of the way

        [Test, Description("Before a way is taken there is no place; with a way, the places are on the floor and the last is at Home; no memory is taken")]
        public void WayPlaces_OfAWayToHome_AreOnTheFloorAndEndAtHome() {
            var boxes = new float[,] { { 3f, 0f, 1.5f, 6f, 1f, 3f } };
            var tree = new Tree(boxes: boxes, low_across: 0, high_across: 6, low_up: 0, high_up: 3, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var body = new DeskHuman(boxes: boxes, x: 0.5f, y: 1f + DeskHuman.FEET, z: 1.5f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new Guide(tree: tree, home_x: 5.5f, home_z: 1.5f);
            var places = new float[64 * 3];
            Assert.That(guide.WayPlaces(into: places), Is.EqualTo(0));
            int count = 0;
            for (int frame = 0; frame < 200 && count == 0; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                body.Step(held: held);
                count = guide.WayPlaces(into: places);
            }
            Assert.That(count, Is.GreaterThan(0));
            for (int n = 0; n < count; n++) {
                Assert.That(places[(n * 3) + 1], Is.EqualTo(1f).Within(0.001f));
            }
            Assert.That(places[(count - 1) * 3], Is.EqualTo(5.5f).Within(0.51f));
            Assert.That(places[((count - 1) * 3) + 2], Is.EqualTo(1.5f).Within(0.51f));
            long before = GC.GetAllocatedBytesForCurrentThread();
            guide.WayPlaces(into: places);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(guide.WayPlaces(into: new float[3]), Is.EqualTo(1));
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
