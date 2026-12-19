// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The RayBox and the body asked of the cell tree (docs/modio_spec.md 13.3; TASK-109).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TreeReachTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // RayReaches

        [Test]
        public void RayReaches_OverTheTopOfABoxThatStartsAtTheFeet_IsTrue() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } });
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 0f, top: 1f), Is.True);
            Assert.That(tree.RayReaches(x: 0.9f, z: 0.1f, feet: 0f, top: 1f), Is.True);
        }

        [Test]
        public void RayReaches_WhenTheBottomOfTheBoxIsOverTheRayBox_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 1.5f, 0.5f, 1f, 1f, 1f } });
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 1f, top: 2.5f), Is.False);
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 1.1f, top: 2.5f), Is.True);
        }

        [Test]
        public void RayReaches_OutOfTheBoxOrToAnotherTop_IsFalse() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f } });
            Assert.That(tree.RayReaches(x: 1.5f, z: 0.5f, feet: 0f, top: 1f), Is.False);
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 0f, top: 0.5f), Is.False);
        }

        [Test]
        public void RayReaches_OfTwoBoxesOneOnTheOther_IsTrueOnlyForTheFirstTop() {
            var tree = Make(boxes: new float[,] { { 0.5f, 0f, 0.5f, 1f, 1f, 1f }, { 0.5f, 1f, 0.5f, 1f, 1f, 1f } }, up: 2);
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 0f, top: 1f), Is.True);
            Assert.That(tree.RayReaches(x: 0.5f, z: 0.5f, feet: 0f, top: 2f), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fits

        [Test]
        public void Fits_WithNoBoxNear_IsTrue() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 1f, 1f, 1f } }, across: 3, ahead: 3);
            Assert.That(tree.Fits(x: 0.5f, z: 0.5f, feet: 1f), Is.True);
        }

        [Test]
        public void Fits_WithABoxInTheBody_IsFalse() {
            var tree = Make(boxes: new float[,] { { 1.5f, 1f, 1.5f, 1f, 1f, 1f } }, across: 3, up: 2, ahead: 3);
            Assert.That(tree.Fits(x: 1.5f, z: 1.5f, feet: 1f), Is.False);
            Assert.That(tree.Fits(x: 2.1f, z: 1.5f, feet: 1f), Is.False);
            Assert.That(tree.Fits(x: 2.2f, z: 1.5f, feet: 1f), Is.True);
            Assert.That(tree.Fits(x: 0.5f, z: 1.5f, feet: 1f), Is.True);
        }

        [Test]
        public void Fits_WithABoxUnderTheFeet_IsTrue() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 2, ahead: 3);
            Assert.That(tree.Fits(x: 1.5f, z: 1.5f, feet: 1f), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // TopUnder

        [Test]
        public void TopUnder_APlaceOverTwoBoxes_GivesTheHighestTopInTheRange() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { 1.5f, 2f, 1.5f, 1f, 0.5f, 1f } }, across: 3, up: 4, ahead: 3);
            Assert.That(tree.TopUnder(x: 1.5f, z: 1.5f, low: 0f, high: 4f), Is.EqualTo(2.5f).Within(0.0001f));
            Assert.That(tree.TopUnder(x: 1.5f, z: 1.5f, low: 0f, high: 2.4f), Is.EqualTo(1f).Within(0.0001f));
            Assert.That(tree.TopUnder(x: 0.5f, z: 0.5f, low: 0f, high: 4f), Is.EqualTo(1f).Within(0.0001f));
        }

        [Test]
        public void TopUnder_WithNoTopInTheRange_IsUnderLow() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 1f, 1f, 1f } }, across: 3, up: 4, ahead: 3);
            Assert.That(tree.TopUnder(x: 1.5f, z: 1.5f, low: 1.5f, high: 4f), Is.LessThan(1.5f));
            Assert.That(tree.TopUnder(x: 0.25f, z: 0.25f, low: 0f, high: 4f), Is.LessThan(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // BoxesIn and FitsAmong

        [Test]
        public void BoxesIn_ARangeWithOneOfTwoBoxes_GivesThatBoxOnly() {
            var tree = Make(boxes: new float[,] { { 0.5f, 1f, 0.5f, 1f, 1f, 1f }, { 2.5f, 1f, 2.5f, 1f, 1f, 1f } }, across: 3, up: 2, ahead: 3);
            var found = new int[4];
            Assert.That(tree.BoxesIn(low_x: 2f, high_x: 3f, low_feet: 1f, high_feet: 1.5f, low_z: 2f, high_z: 3f, boxes: found), Is.EqualTo(1));
            Assert.That(found[0], Is.EqualTo(1));
            Assert.That(tree.BoxesIn(low_x: 1.5f, high_x: 1.6f, low_feet: 1f, high_feet: 1.5f, low_z: 1.5f, high_z: 1.6f, boxes: found), Is.EqualTo(0));
            Assert.That(tree.BoxesIn(low_x: 0f, high_x: 3f, low_feet: 3f, high_feet: 4f, low_z: 0f, high_z: 3f, boxes: found), Is.EqualTo(0));
        }

        [Test]
        public void BoxesIn_WithNoRoomForTheBoxes_GivesMinusOne() {
            var tree = Make(boxes: new float[,] { { 0.5f, 1f, 0.5f, 1f, 1f, 1f }, { 2.5f, 1f, 2.5f, 1f, 1f, 1f } }, across: 3, up: 2, ahead: 3);
            Assert.That(tree.BoxesIn(low_x: 0f, high_x: 3f, low_feet: 1f, high_feet: 1.5f, low_z: 0f, high_z: 3f, boxes: new int[1]), Is.EqualTo(-1));
        }

        [Test]
        public void FitsAmong_TheBoxesOfARange_IsAsFitsAtEveryPlaceOfTheRange() {
            var tree = Make(boxes: new float[,] { { 0.5f, 1f, 0.5f, 1f, 1f, 1f }, { 2.5f, 1f, 2.5f, 1f, 1f, 1f }, { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 3, ahead: 3);
            var found = new int[4];
            int count = tree.BoxesIn(low_x: 0f, high_x: 3f, low_feet: 0.5f, high_feet: 2.5f, low_z: 1f, high_z: 3f, boxes: found);
            int met = 0;
            for (float x = 0f; x <= 3f; x += 0.125f) {
                for (float z = 1f; z <= 3f; z += 0.125f) {
                    for (float feet = 0.5f; feet <= 2.5f; feet += 0.25f) {
                        bool fits = tree.Fits(x: x, z: z, feet: feet);
                        met += fits ? 0 : 1;
                        Assert.That(tree.FitsAmong(x: x, z: z, feet: feet, boxes: found, count: count), Is.EqualTo(fits), "at (" + x + ", " + feet + ", " + z + ")");
                    }
                }
            }
            Assert.That(met, Is.GreaterThan(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // LeafRoom

        [Test]
        public void LeafRoom_IsTheRootsTimesSeventyThree() {
            var tree = Make(boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f } }, across: 3, up: 2, ahead: 3);
            Assert.That(tree.LeafRoom, Is.EqualTo(18 * Tree.NODES_PER_ROOT));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes, over the range from 0: 1 across, 1 up and 1 ahead if not said.</summary>
        static Tree Make(float[,] boxes, int across = 1, int up = 1, int ahead = 1) {
            return new Tree(boxes: boxes, low_across: 0, high_across: across, low_up: 0, high_up: up, low_ahead: 0, high_ahead: ahead, most_nodes: POOL);
        }
    }
}
