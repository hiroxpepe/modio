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
            float x = 0f, y = CellGuide.FEET, z = 0f;
            var guide = new CellGuide(map: new CellMap(boxes: boxes));
            for (int frame = 0; frame < 30; frame++) {
                WalkButtons held = guide.Next(x: x, y: y, z: z, heading: frame * 2.4f % 360f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                Assert.That(held & ~(WalkButtons.Left | WalkButtons.Right), Is.EqualTo(WalkButtons.None), "frame " + frame);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
            }
        }

        [Test]
        public void SeeHome_ActsAsTheOldConstructor() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            float x = 0f, y = CellGuide.FEET, z = 0f;
            var guide_a = new CellGuide(boxes: boxes, home_x: level.HomeX, home_z: level.HomeZ);
            var guide_b = new CellGuide(map: new CellMap(boxes: boxes));
            guide_b.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
            for (int frame = 0; frame < 300; frame++) {
                WalkButtons held_a = guide_a.Next(x: x, y: y, z: z, heading: frame * 2.4f % 360f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                WalkButtons held_b = guide_b.Next(x: x, y: y, z: z, heading: frame * 2.4f % 360f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                Assert.That(held_b, Is.EqualTo(held_a), "frame " + frame);
            }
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
            float x = 0.5f, y = CellGuide.FEET, z = 0.5f;
            // The nearest edge is under the feet, so the guide looks round first; the way faced is given by the test, and goes round.
            bool walked = false;
            for (int frame = 0; frame < 900; frame++) {
                WalkButtons held = guide.Next(x: x, y: y, z: z, heading: frame * 2.4f % 360f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
                walked |= (held & WalkButtons.Up) != 0;
            }
            Assert.That(walked, Is.True);
        }
    }
}
