// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

using NUnit.Framework;

using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The measure of the end of a way (Tools~/Measure, Reach; docs/modio_spec.md 13.37 and 13.38): which boxes a way is over, how
    /// many boxes are near the body, and the line that the measure writes.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MeasureReachTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Which boxes the way is over

        [TestCase(0f, 1f, 0f, 0)]
        [TestCase(1.04f, 1.1f, 0f, 0)]
        [TestCase(1.2f, 1f, 0f, -1)]
        [TestCase(0f, 1.2f, 0f, -1)]
        [TestCase(0f, 2f, 5f, 1)]
        public void BoxUnder_APlaceOfTheWay_GivesTheBoxWhoseTopItIsOn_OrMinusOne(float x, float y, float z, int expected) {
            Assert.That(Reach.BoxUnder(boxes: TwoBoxes(), x: x, y: y, z: z), Is.EqualTo(expected));
        }

        [Test]
        public void OnWay_ThePlacesOfAWay_GiveEachBoxOnce() {
            var places = new float[] { 0f, 1f, 0f, 0.5f, 1f, 0.5f, 0f, 2f, 5f, 9f, 9f, 9f };
            HashSet<int> on_way = Reach.OnWay(boxes: TwoBoxes(), places: places, count: 3);
            Assert.That(on_way, Is.EquivalentTo(new[] { 0, 1 }));
            Assert.That(Reach.OnWay(boxes: TwoBoxes(), places: places, count: 1), Is.EquivalentTo(new[] { 0 }));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The boxes near the body

        [Test]
        public void Near_BoxesNearTheBody_AreCounted_AndSoAreTheOnesTheWayIsOver() {
            Assert.That(Reach.Near(boxes: TwoBoxes(), x: 0f, feet: 0f, z: 3f, on_way: new HashSet<int> { 1 }, out int used), Is.EqualTo(1), "the second box has its top 2 m over the feet, over the limit of 1.5 m");
            Assert.That(used, Is.EqualTo(0));
            Assert.That(Reach.Near(boxes: TwoBoxes(), x: 0f, feet: 0.8f, z: 3f, on_way: new HashSet<int> { 1 }, out int used_near), Is.EqualTo(2));
            Assert.That(used_near, Is.EqualTo(1));
        }

        [TestCase(0f, 0f, 9f, 0, Description = "far: more than 5 m")]
        [TestCase(0f, 5f, 4f, 0, Description = "a top more than 3 m under the feet")]
        [TestCase(0f, 1f, 0f, 0, Description = "a top at the height of the feet")]
        public void Near_ABoxThatIsFarTooLowOrAtTheFeet_IsLeftOut(float x, float feet, float z, int expected) {
            var boxes = new float[,] { { 0f, 0f, 0f, 2f, 1f, 2f } };
            Assert.That(Reach.Near(boxes: boxes, x: x, feet: feet, z: z, on_way: new HashSet<int>(), out int _), Is.EqualTo(expected));
        }

        [Test]
        public void Near_AFloor_IsNotABox() {
            var boxes = new float[,] { { 0f, 0f, 0f, 10f, 0.5f, 10f } };
            Assert.That(Reach.Near(boxes: boxes, x: 0f, feet: 0.2f, z: 0f, on_way: new HashSet<int>(), out int _), Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The line of the measure

        [Test]
        public void Line_OfAPlan_IsAsKeptInTheMeasuresFolder() {
            Assert.That(Reach.Line(level: 1, run: 1u, home_known: false, seconds: 0.6, leaves: 8, end_far: 9.2, boxes_on_way: 1, near: 3, used: 0, want: true, near_up: 2),
                Is.EqualTo("L1 run 1 home 0 t 0.6 leaves 8 end_far 9.2 boxes_on_way 1 near_boxes 3 near_used 0 want 1 near_up 2"));
        }

        [TestCase(0.1f, 2)]
        [TestCase(0.5f, 1)]
        [TestCase(1.3f, 0)]
        public void NearUp_NearBoxes_AreCountedWhoseTopIsAtLeastThatFarOverTheFeet(float least, int expected) {
            Assert.That(Reach.NearUp(boxes: TwoBoxes(), x: 0f, feet: 0.8f, z: 3f, least: least), Is.EqualTo(expected));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Two boxes: the first has its top at 1 m and is 2 m wide at the place 0, 0; the second has its top at 2 m at ahead 5.</summary>
        static float[,] TwoBoxes() {
            return new float[,] { { 0f, 0f, 0f, 2f, 1f, 2f }, { 0f, 0f, 5f, 2f, 2f, 2f } };
        }
    }
}
