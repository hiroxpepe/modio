// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The sums of the flat ground, in one place (docs/modio_spec.md 13.20; TASK-123): the distance, the bearing, the turn,
    /// and how far a place is along a line and off it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class FlatTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Distance

        [Test]
        public void Root_OfANumber_IsItsSquareRootAndOfANegativeNumberZero() {
            Assert.That(Flat.Root(value: 9f), Is.EqualTo(3f).Within(0.0001f));
            Assert.That(Flat.Root(value: 0f), Is.EqualTo(0f));
            Assert.That(Flat.Root(value: -4f), Is.EqualTo(0f));
        }

        [Test, Description("The distance from (0,0) to (3,4) is 5, the same both ways round")]
        public void Distance_ThreeFour_IsFive() {
            Assert.That(Flat.Distance(from_x: 0f, from_z: 0f, to_x: 3f, to_z: 4f), Is.EqualTo(5f).Within(0.0001f));
            Assert.That(Flat.Distance(from_x: 3f, from_z: 4f, to_x: 0f, to_z: 0f), Is.EqualTo(5f).Within(0.0001f));
        }

        [Test, Description("The distance between two places that are the same is 0")]
        public void Distance_SamePlace_IsZero() {
            Assert.That(Flat.Distance(from_x: 2.5f, from_z: -1f, to_x: 2.5f, to_z: -1f), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Ray

        [Test, Description("The parts of a heading: 0 is ahead, 90 is to the right, 180 is behind, -90 is to the left")]
        public void Ray_FourSides_AreTheParts() {
            float[,] cases = { { 0f, 0f, 1f }, { 90f, 1f, 0f }, { 180f, 0f, -1f }, { -90f, -1f, 0f } };
            for (int n = 0; n < cases.GetLength(0); n++) {
                Flat.Ray(heading: cases[n, 0], across: out float across, ahead: out float ahead);
                Assert.That(across, Is.EqualTo(cases[n, 1]).Within(0.0001f), "across at " + cases[n, 0]);
                Assert.That(ahead, Is.EqualTo(cases[n, 2]).Within(0.0001f), "ahead at " + cases[n, 0]);
            }
        }

        [Test, Description("13.57 rule 3: the parts are the same to the last bit as the sum that was in each place before")]
        public void Ray_EachDegree_IsTheSameToTheLastBit() {
            for (float heading = -360f; heading <= 360f; heading += 0.7f) {
                double turn = heading * (Math.PI / 180.0);
                Flat.Ray(heading: heading, across: out float across, ahead: out float ahead);
                Assert.That(across, Is.EqualTo((float)Math.Sin(turn)));
                Assert.That(ahead, Is.EqualTo((float)Math.Cos(turn)));
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Bearing

        [Test, Description("The bearing is 0 ahead, 90 to the right, 180 behind and -90 to the left")]
        public void Bearing_FourSides_AreTheDegrees() {
            Assert.That(Flat.Bearing(from_x: 0f, from_z: 0f, to_x: 0f, to_z: 1f), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(Flat.Bearing(from_x: 0f, from_z: 0f, to_x: 1f, to_z: 0f), Is.EqualTo(90f).Within(0.0001f));
            Assert.That(Flat.Bearing(from_x: 0f, from_z: 0f, to_x: 0f, to_z: -1f), Is.EqualTo(180f).Within(0.0001f));
            Assert.That(Flat.Bearing(from_x: 0f, from_z: 0f, to_x: -1f, to_z: 0f), Is.EqualTo(-90f).Within(0.0001f));
        }

        [Test, Description("The bearing of two places that are the same is 0")]
        public void Bearing_SamePlace_IsZero() {
            Assert.That(Flat.Bearing(from_x: 1f, from_z: 1f, to_x: 1f, to_z: 1f), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Wrap and Turn

        [TestCase(180f, 180f)]
        [TestCase(-180f, -180f)]
        [TestCase(181f, -179f)]
        [TestCase(-181f, 179f)]
        [TestCase(360f, 0f)]
        [TestCase(720f, 0f)]
        [TestCase(540f, 180f)]
        [TestCase(-540f, -180f)]
        [Description("An angle is brought to the range from -180 to 180; exactly 180 or -180 keeps its sign")]
        public void Wrap_Angle_IsInTheRange(float angle, float expected) {
            Assert.That(Flat.Wrap(angle: angle), Is.EqualTo(expected).Within(0.0001f));
        }

        [Test, Description("A turn goes the short way round")]
        public void Turn_AroundTheBack_IsTheShortWay() {
            Assert.That(Flat.Turn(from: 170f, to: -170f), Is.EqualTo(20f).Within(0.0001f));
            Assert.That(Flat.Turn(from: -170f, to: 170f), Is.EqualTo(-20f).Within(0.0001f));
        }

        [Test, Description("A turn of exactly 180 or -180 keeps its sign: the turn has no fixed side")]
        public void Turn_HalfTurn_KeepsItsSign() {
            Assert.That(Flat.Turn(from: 0f, to: 180f), Is.EqualTo(180f));
            Assert.That(Flat.Turn(from: 0f, to: -180f), Is.EqualTo(-180f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Along and Side

        [Test, Description("A place on the line, to the right of it, to the left of it and behind the start")]
        public void AlongAndSide_Places_AreReadFromTheLine() {
            Assert.That(Flat.Along(from_x: 0f, from_z: 0f, line_x: 0f, line_z: 4f, x: 0f, z: 3f), Is.EqualTo(3f).Within(0.0001f));
            Assert.That(Flat.Side(from_x: 0f, from_z: 0f, line_x: 0f, line_z: 4f, x: 0f, z: 3f), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(Flat.Side(from_x: 0f, from_z: 0f, line_x: 0f, line_z: 4f, x: 0.5f, z: 3f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(Flat.Side(from_x: 0f, from_z: 0f, line_x: 0f, line_z: 4f, x: -0.5f, z: 3f), Is.EqualTo(-0.5f).Within(0.0001f));
            Assert.That(Flat.Along(from_x: 0f, from_z: 0f, line_x: 0f, line_z: 4f, x: 0f, z: -1f), Is.EqualTo(-1f).Within(0.0001f));
        }

        [Test, Description("A line of no length gives 0 and 0")]
        public void AlongAndSide_LineOfNoLength_AreZero() {
            Assert.That(Flat.Along(from_x: 1f, from_z: 1f, line_x: 0f, line_z: 0.00005f, x: 3f, z: 3f), Is.EqualTo(0f));
            Assert.That(Flat.Side(from_x: 1f, from_z: 1f, line_x: 0f, line_z: 0.00005f, x: 3f, z: 3f), Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Garbage

        [Test, Description("A thousand calls of each part take no memory")]
        public void Parts_ThousandCalls_MakeNoGarbage() {
            float sum = Flat.Distance(from_x: 0f, from_z: 0f, to_x: 1f, to_z: 1f) + Flat.Bearing(from_x: 0f, from_z: 0f, to_x: 1f, to_z: 1f) + Flat.Wrap(angle: 400f)
                + Flat.Turn(from: 1f, to: 2f) + Flat.Along(from_x: 0f, from_z: 0f, line_x: 1f, line_z: 1f, x: 1f, z: 2f) + Flat.Side(from_x: 0f, from_z: 0f, line_x: 1f, line_z: 1f, x: 1f, z: 2f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                sum += Flat.Distance(from_x: n, from_z: 0f, to_x: 1f, to_z: n) + Flat.Bearing(from_x: n, from_z: 0f, to_x: 1f, to_z: n) + Flat.Wrap(angle: n * 7f)
                    + Flat.Turn(from: n, to: 90f) + Flat.Along(from_x: 0f, from_z: 0f, line_x: 1f, line_z: n, x: 1f, z: 2f) + Flat.Side(from_x: 0f, from_z: 0f, line_x: 1f, line_z: n, x: 1f, z: 2f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(float.IsNaN(sum), Is.False);
        }
    }
}
