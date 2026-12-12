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
    /// Unit tests for <see cref="Touch"/> and <see cref="TouchState"/>
    /// (modio TASK-051). See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class TouchTests {

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The side of a piece

        [Test]
        public void SideOf_GivesTheSideOfThePiece() {
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0f, y: 1f, z: 0f)), Is.EqualTo(TouchSide.Under));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0f, y: -1f, z: 0f)), Is.EqualTo(TouchSide.Over));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0f, y: 0f, z: -1f)), Is.EqualTo(TouchSide.North));
            Assert.That(Touch.SideOf(normal: new Vector3(x: -1f, y: 0f, z: 0f)), Is.EqualTo(TouchSide.East));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0f, y: 0f, z: 1f)), Is.EqualTo(TouchSide.South));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 1f, y: 0f, z: 0f)), Is.EqualTo(TouchSide.West));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0.6f, y: 0.8f, z: 0f)), Is.EqualTo(TouchSide.Under));
            Assert.That(Touch.SideOf(normal: new Vector3(x: 0.8f, y: 0.6f, z: 0f)), Is.EqualTo(TouchSide.West));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What the body touches

        [Test]
        public void TouchAndLeave_KeepThePieceStoodOnAndThePiecesAgainst() {
            var state = new TouchState();
            state.Touch(piece_id: 5, side: TouchSide.Under);
            Assert.That(state.Standing, Is.EqualTo(5));
            state.Touch(piece_id: 7, side: TouchSide.North);
            Assert.That(state.AgainstCount, Is.EqualTo(1));
            state.AgainstAt(index: 0, out int id, out TouchSide side);
            Assert.That(id, Is.EqualTo(7));
            Assert.That(side, Is.EqualTo(TouchSide.North));
            state.Leave(piece_id: 7);
            Assert.That(state.AgainstCount, Is.EqualTo(0));
            state.Leave(piece_id: 5);
            Assert.That(state.Standing, Is.EqualTo(0));
        }

        [Test]
        public void RayInAndOut_KeepThePiecesTheRayBoxIsIn() {
            var state = new TouchState();
            state.RayIn(piece_id: 9);
            Assert.That(state.IsRayIn(piece_id: 9), Is.True);
            state.RayOut(piece_id: 9);
            Assert.That(state.IsRayIn(piece_id: 9), Is.False);
        }

        [Test]
        public void Touch_MakesNoBytes() {
            var state = new TouchState();
            state.Touch(piece_id: 1, side: TouchSide.Under);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                Touch.SideOf(normal: new Vector3(x: 0f, y: 0f, z: 1f));
                state.Touch(piece_id: i, side: TouchSide.East);
                state.Leave(piece_id: i);
                state.RayIn(piece_id: i);
                state.RayOut(piece_id: i);
                state.IsRayIn(piece_id: i);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
