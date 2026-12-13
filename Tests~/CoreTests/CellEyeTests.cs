// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye gives the map only what is in its reach, and marks only what is in sight (TASK-077).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellEyeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Look_GivesTheMapAFloorThatIsInReach() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(map.StandHeight(0, 0, 10), Is.Not.Null);
        }

        [Test]
        public void Look_DoesNotGiveTheMapAFloorOutOfReach() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f }, { 0f, -1f, 50f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(map.StandHeight(0, 0, 50), Is.Null);
            Assert.That(eye.Learned, Is.EqualTo(1));
        }

        [Test]
        public void Look_MarksACellAheadAsSeenAndNotACellBehind() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(map.IsSeen(0, 0, 10), Is.True);
            Assert.That(map.IsSeen(0, 0, -5), Is.False);
            Assert.That(eye.SeesColumn(x: 0.5f, z: 10.5f), Is.True);
            Assert.That(eye.SeesColumn(x: 0.5f, z: -4.5f), Is.False);
        }

        [Test]
        public void Look_TwiceFromTheSameCellGivesTheSameLearned() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: new float[,] { { 0f, -1f, 10f, 4f, 1f, 20f } });
            eye.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            int once = eye.Learned;
            eye.Look(eye_x: 0.6f, eye_y: 1.6f, eye_z: 0.6f, heading_degrees: 5f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
            Assert.That(once, Is.GreaterThanOrEqualTo(1));
            Assert.That(eye.Learned, Is.EqualTo(once));
        }
    }
}
