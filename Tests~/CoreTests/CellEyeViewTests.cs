// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye gives the set of the cells in view now, and the seen cells stay as they are (TASK-101, §11.7.15).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellEyeViewTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void View_AfterLook_PutsTheSeenCellsInSight() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            eye.View(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.True);
        }

        [Test]
        public void View_DoesNotChangeTheSeenCellsOrTheBoxCount() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            int boxes = eye.BoxCount;
            bool ahead = map.IsSeen(0, 0, 10);
            bool behind = map.IsSeen(0, 0, -5);
            eye.View(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(eye.BoxCount, Is.EqualTo(boxes));
            Assert.That(map.IsSeen(0, 0, 10), Is.EqualTo(ahead));
            Assert.That(map.IsSeen(0, 0, -5), Is.EqualTo(behind));
        }

        [Test]
        public void View_FollowsTheHeadingBetweenTwoLooks() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsSeen(0, 0, 10), Is.True);
            eye.View(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.True);
            eye.View(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 40f, reach: 30f, half_yaw: 30f, half_pitch: 45f);
            Assert.That(map.IsInView(0, 0, 10), Is.False);
            Assert.That(map.IsSeen(0, 0, 10), Is.True);
        }
    }
}
