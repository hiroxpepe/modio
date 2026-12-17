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
