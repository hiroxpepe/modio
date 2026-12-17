// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Home is known only after it has been seen (TASK-071, §11.7.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideHomeSeenTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void HomeKnown_IsFalseAtTheStart() {
            var guide = new CellGuide(map: new CellMap(-32, 32, -16, 16, -16, 80));
            Assert.That(guide.HomeKnown, Is.False);
        }

        [Test]
        public void HomeKnown_IsTrueAfterSeeHome() {
            var guide = new CellGuide(map: new CellMap(-32, 32, -16, 16, -16, 80));
            guide.SeeHome(home_x: 0f, home_z: 28.75f);
            Assert.That(guide.HomeKnown, Is.True);
        }

        [Test]
        public void HomeKnown_IsTrueForTheGuideMadeWithTheBoxes() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var guide = new CellGuide(boxes: (float[,])level.Boxes.Clone(), home_x: level.HomeX, home_z: level.HomeZ);
            Assert.That(guide.HomeKnown, Is.True);
        }

        [Test]
        public void Next_GivesNoWalkButtonWhileHomeIsNotKnown() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            var guide = new CellGuide(map: new CellMap(boxes: boxes));
            for (int frame = 0; frame < 30; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * 0.02);
                Assert.That(held & ~(WalkButtons.Left | WalkButtons.Right), Is.EqualTo(WalkButtons.None), "frame " + frame);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
                body.Step(held: held);
            }
        }

        [Test]
        public void SeeHome_ActsAsTheOldConstructor() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            var body_a = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            var body_b = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            var guide_a = new CellGuide(boxes: boxes, home_x: level.HomeX, home_z: level.HomeZ);
            var guide_b = new CellGuide(map: new CellMap(boxes: boxes));
            guide_b.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
            for (int frame = 0; frame < 300; frame++) {
                WalkButtons held_a = guide_a.Next(x: body_a.X, y: body_a.Y, z: body_a.Z, heading: body_a.Heading, speed: body_a.Speed, speed_up: body_a.SpeedUp, grounded: body_a.Grounded, time: frame * 0.02);
                WalkButtons held_b = guide_b.Next(x: body_b.X, y: body_b.Y, z: body_b.Z, heading: body_b.Heading, speed: body_b.Speed, speed_up: body_b.SpeedUp, grounded: body_b.Grounded, time: frame * 0.02);
                Assert.That(held_b, Is.EqualTo(held_a), "frame " + frame);
                body_a.Step(held: held_a);
                body_b.Step(held: held_b);
            }
            Assert.That(body_b.X, Is.EqualTo(body_a.X).Within(0.001f));
            Assert.That(body_b.Y, Is.EqualTo(body_a.Y).Within(0.001f));
            Assert.That(body_b.Z, Is.EqualTo(body_a.Z).Within(0.001f));
        }

        [Test]
        public void Next_HomeSeenButNoWayKnown_WalksToAnEdgeAndDoesNotEnd() {
            var boxes = new float[,] { { 0f, -1f, 3f, 4f, 1f, 6f } };
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 0f, -1f, 3f, 4f, 1f, 6f });
            for (int j = 0; j < 5; j++) {
                map.MarkSeen(i: 0, k: 0, j: j);
            }
            var guide = new CellGuide(map: map);
            guide.SeeHome(home_x: 0f, home_z: 28.75f);
            var body = new DeskHuman(boxes: boxes, x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            // The nearest edge is under the feet, so the body looks round first (a turn of about 135 degrees, 1.2 s), then walks on; with no eye in this test every cell it reaches is looked round again.
            for (int frame = 0; frame < 900; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * 0.02);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
                body.Step(held: held);
            }
            Assert.That(body.Z, Is.GreaterThan(1.5f));
        }
    }
}
