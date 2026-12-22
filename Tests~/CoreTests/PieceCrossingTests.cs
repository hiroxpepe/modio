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
    /// Unit tests for <see cref="PieceCrossing"/> (modio TASK-053). See
    /// docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PieceCrossingTests {

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A piece from its lowest and highest x, y and z.</summary>
        static Piece piece(int id, float low_x, float high_x, float low_z, float high_z, float low_y, float high_y) {
            return new Piece(id: id, kind: Pieces.GROUND, min: new Vector3(x: low_x, y: low_y, z: low_z), max: new Vector3(x: high_x, y: high_y, z: high_z));
        }

        /// <summary>One step, with the radius 0.15 and the height that takes the body away at -9.5.</summary>
        static CrossingStep step(PieceCrossing crossing, PieceMap map, TouchState touch, float x, float z, float heading, float home_x, float home_y, float home_z, float time, bool home_seen = true, float y = 0f) {
            return crossing.Step(x: x, z: z, y: y, heading: heading, ahead_speed: 0f, body_radius: 0.15f, touch: touch, map: map, home_x: home_x, home_y: home_y, home_z: home_z, home_met: false, home_seen: home_seen, time: time, fall_away: -9.5f);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The path, the climb, the stop, the side, the looking

        [Test]
        public void Step_HomeMet_IsDone() {
            var crossing = new PieceCrossing();
            CrossingStep met = crossing.Step(x: 0f, z: 1f, y: 0f, heading: 0f, ahead_speed: 0f, body_radius: 0.15f, touch: new TouchState(), map: new PieceMap(), home_x: 0f, home_y: 0f, home_z: 1f, home_met: true, home_seen: true, time: 0f, fall_away: -9.5f);
            Assert.That(met.Done, Is.True);
        }

        [Test]
        public void Step_TakesTwoWalksOverAJumpOfTheSameWeight() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -1f, high_x: 1f, low_z: 0f, high_z: 2f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -1f, high_x: 1f, low_z: 4.5f, high_z: 6.5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 3, low_x: 1f, high_x: 3f, low_z: 0f, high_z: 6.5f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 1f, heading: 90f, home_x: 0f, home_y: 0f, home_z: 5.5f, time: 0f);
            Assert.That(crossing.MoveTo, Is.EqualTo(3));
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.Walk));
        }

        [Test]
        public void Step_AClimb_GoesBackThenRunsByTheRayBox() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: 0f, high_y: 1f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            touch.Touch(piece_id: 2, side: TouchSide.North);
            touch.RayIn(piece_id: 2);
            var crossing = new PieceCrossing();
            Assert.That(step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.8f, heading: 0f, home_x: 0f, home_y: 1f, home_z: 5.5f, time: 0f).Motion, Is.EqualTo(CrossingMotion.Back));
            touch.Leave(piece_id: 2);
            touch.RayOut(piece_id: 2);
            Assert.That(step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.5f, heading: 0f, home_x: 0f, home_y: 1f, home_z: 5.5f, time: 0.1f).Motion, Is.EqualTo(CrossingMotion.Run));
            touch.RayIn(piece_id: 2);
            Assert.That(step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.7f, heading: 0f, home_x: 0f, home_y: 1f, home_z: 5.5f, time: 0.2f).Motion, Is.EqualTo(CrossingMotion.Run));
            touch.Touch(piece_id: 2, side: TouchSide.Under);
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 5.2f, heading: 0f, home_x: 0f, home_y: 1f, home_z: 5.5f, time: 0.9f);
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.None));
        }

        [Test]
        public void Step_AWalkThatStopsTwice_IsShutAndAnotherLinkIsTaken() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 3, low_x: 2.5f, high_x: 3.5f, low_z: 0f, high_z: 6f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 4, low_x: -0.5f, high_x: 3.5f, low_z: 6f, high_z: 7f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 1f, home_y: 0f, home_z: 6.5f, time: 0f);
            int first = crossing.MoveTo;
            Assert.That(first, Is.Not.EqualTo(0));
            touch.Touch(piece_id: 99, side: TouchSide.North);
            Assert.That(step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 1f, home_y: 0f, home_z: 6.5f, time: 0.1f).Motion, Is.EqualTo(CrossingMotion.Back));
            touch.Leave(piece_id: 99);
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 1f, home_y: 0f, home_z: 6.5f, time: 0.2f);
            Assert.That(crossing.MoveTo, Is.EqualTo(first));
            touch.Touch(piece_id: 99, side: TouchSide.North);
            Assert.That(step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 1f, home_y: 0f, home_z: 6.5f, time: 0.3f).Motion, Is.EqualTo(CrossingMotion.Back));
            Assert.That(map.IsShut(from: 1, to: first), Is.True);
            touch.Leave(piece_id: 99);
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 1f, home_y: 0f, home_z: 6.5f, time: 0.4f);
            Assert.That(crossing.MoveTo, Is.Not.EqualTo(first));
            Assert.That(crossing.MoveTo, Is.Not.EqualTo(0));
        }

        [Test]
        public void Step_NearTheSide_WalksIntoTheInside() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            CrossingStep near_side = step(crossing: crossing, map: map, touch: touch, x: 2.45f, z: 2.5f, heading: -90f, home_x: 0f, home_y: 0f, home_z: 20f, time: 0f);
            Assert.That(near_side.Motion, Is.EqualTo(CrossingMotion.Walk));
            Assert.That(near_side.Turn, Is.EqualTo(0f).Within(1f));
        }

        [Test]
        public void Step_NoLink_WalksOnToTheSideInFrontAndDoesNotTurnRound() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            CrossingStep looking = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 0f, home_y: 0f, home_z: 20f, time: 0f);
            Assert.That(looking.Motion, Is.EqualTo(CrossingMotion.Walk));
            Assert.That(Math.Abs(looking.Turn), Is.LessThanOrEqualTo(Crossing.FACE_NEAR));
            CrossingStep at_the_side = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.75f, heading: 0f, home_x: 0f, home_y: 0f, home_z: 20f, time: 0.1f);
            Assert.That(at_the_side.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(at_the_side.Turn, Is.EqualTo(0f));
        }

        [Test]
        public void Step_TheCrystalNotSeen_TakesTheLowestNewPiece() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -2.5f, high_x: 2.5f, low_z: 5f, high_z: 10f, low_y: 0f, high_y: 0.5f));
            map.Keep(piece: piece(id: 3, low_x: 2.5f, high_x: 7.5f, low_z: 0f, high_z: 5f, low_y: -2f, high_y: -1.5f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 0f, home_y: 0f, home_z: 20f, time: 0f, home_seen: false);
            Assert.That(crossing.MoveTo, Is.EqualTo(3));
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.GoDown));
        }

        [Test]
        public void Step_APieceStoodOn_IsNotTakenAgain() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -2.5f, high_x: 2.5f, low_z: -5f, high_z: 0f, low_y: -1f, high_y: -0.5f));
            map.Keep(piece: piece(id: 3, low_x: -2.5f, high_x: 2.5f, low_z: 5f, high_z: 10f, low_y: 0f, high_y: 0.5f));
            map.MarkStood(id: 2);
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 2.5f, heading: 0f, home_x: 0f, home_y: -1f, home_z: 20f, time: 0f, home_seen: true);
            Assert.That(crossing.MoveTo, Is.EqualTo(3));
        }

        [Test]
        public void Step_GoingDown_JumpsOffTheSide() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -2.5f, high_x: 2.5f, low_z: 5f, high_z: 10f, low_y: -2.5f, high_y: -2f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            CrossingStep away = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 3f, heading: 0f, home_x: 0f, home_y: -2f, home_z: 8f, time: 0f);
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.GoDown));
            Assert.That(away.Motion, Is.EqualTo(CrossingMotion.Walk));
            CrossingStep still = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.8f, heading: 0f, home_x: 0f, home_y: -2f, home_z: 8f, time: 0.1f);
            Assert.That(still.Motion, Is.EqualTo(CrossingMotion.Walk));
            CrossingStep side = crossing.Step(x: 0f, z: 4.8f, y: 0f, heading: 0f, ahead_speed: 1.5f, body_radius: 0.15f, touch: touch, map: map, home_x: 0f, home_y: -2f, home_z: 8f, home_met: false, home_seen: true, time: 0.2f, fall_away: -9.5f);
            Assert.That(side.Motion, Is.EqualTo(CrossingMotion.Jump));
        }

        [Test]
        public void Step_ARunJumpFromAPieceTooSmallForItsRun_IsNoLink() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -0.25f, high_x: 0.25f, low_z: 0f, high_z: 0.5f, low_y: 0f, high_y: 1f));
            map.Keep(piece: piece(id: 2, low_x: -2.5f, high_x: 2.5f, low_z: 3.5f, high_z: 8.5f, low_y: 0.5f, high_y: 1f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 0.25f, heading: 0f, home_x: 0f, home_y: 1f, home_z: 7f, time: 0f, y: 1f);
            Assert.That(crossing.Move, Is.Not.EqualTo(LinkKind.Jump));
        }

        [Test]
        public void Step_AHigherPieceApartAcross_IsARunJumpThatTakesHold() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -1f, high_x: 0f, low_z: 2f, high_z: 3f, low_y: 0f, high_y: 1f));
            map.Keep(piece: piece(id: 2, low_x: -7.25f, high_x: -2.25f, low_z: 4.5f, high_z: 9.5f, low_y: 1f, high_y: 1.5f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: -0.5f, z: 2.5f, heading: 0f, home_x: -4.75f, home_y: 1.5f, home_z: 7f, time: 0f);
            Assert.That(crossing.MoveTo, Is.EqualTo(2));
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.JumpGrab));
        }

        [Test]
        public void Step_APieceBetween_IsNoRunJumpThatTakesHold() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -1f, high_x: 0f, low_z: 2f, high_z: 3f, low_y: 0f, high_y: 1f));
            map.Keep(piece: piece(id: 2, low_x: -7.25f, high_x: -2.25f, low_z: 4.5f, high_z: 9.5f, low_y: 1f, high_y: 1.5f));
            map.Keep(piece: piece(id: 3, low_x: -2f, high_x: -1.2f, low_z: 3.2f, high_z: 4.3f, low_y: 1.5f, high_y: 2.5f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: -0.5f, z: 2.5f, heading: 0f, home_x: -4.75f, home_y: 1.5f, home_z: 7f, time: 0f);
            Assert.That(crossing.Move == LinkKind.JumpGrab && crossing.MoveTo == 2, Is.False);
        }

        [Test]
        public void Step_AFaceOverTheReachOfTheJump_IsNoRunJumpThatTakesHold() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -1f, high_x: 0f, low_z: 2f, high_z: 3f, low_y: 0f, high_y: 1f));
            map.Keep(piece: piece(id: 2, low_x: -7.25f, high_x: -2.25f, low_z: 4.5f, high_z: 9.5f, low_y: 3.5f, high_y: 4f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: -0.5f, z: 2.5f, heading: 0f, home_x: -4.75f, home_y: 4f, home_z: 7f, time: 0f);
            Assert.That(crossing.Move, Is.Not.EqualTo(LinkKind.JumpGrab));
        }

        [Test]
        public void Step_AWalkWithASmallTurn_GoesOnWalking() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -5f, high_x: 5f, low_z: -5f, high_z: 15f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            CrossingStep walking = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 0f, heading: 20f, home_x: 0f, home_y: 0f, home_z: 10f, time: 0f);
            Assert.That(walking.Motion, Is.EqualTo(CrossingMotion.Walk));
            Assert.That(walking.Turn, Is.EqualTo(-20f).Within(0.5f));
        }

        [Test]
        public void Step_AWalkToANearPlaceWithATurn_TurnsInPlaceFirst() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -5f, high_x: 5f, low_z: -5f, high_z: 15f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            CrossingStep turning = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 0f, heading: 20f, home_x: 0f, home_y: 0f, home_z: 0.6f, time: 0f);
            Assert.That(turning.Motion, Is.EqualTo(CrossingMotion.Idle));
            Assert.That(turning.Turn, Is.EqualTo(-20f).Within(0.5f));
        }

        [Test]
        public void Step_AJumpWithNoRoomForItsRun_GoesBackAndDoesNotStop() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -5f, high_x: 5f, low_z: -5f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -5f, high_x: 5f, low_z: 8f, high_z: 12f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.8f, heading: 0f, home_x: 0f, home_y: 0f, home_z: 10f, time: 0f);
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.Jump));
            CrossingStep second = step(crossing: crossing, map: map, touch: touch, x: 0f, z: 4.78f, heading: 0f, home_x: 0f, home_y: 0f, home_z: 10f, time: 0.1f);
            Assert.That(crossing.Move, Is.EqualTo(LinkKind.Jump));
            Assert.That(second.Motion, Is.EqualTo(CrossingMotion.Back));
        }

        [Test]
        public void Step_MakesNoBytes() {
            var map = new PieceMap();
            map.Keep(piece: piece(id: 1, low_x: -1f, high_x: 1f, low_z: 0f, high_z: 2f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 2, low_x: -1f, high_x: 1f, low_z: 4.5f, high_z: 6.5f, low_y: -0.5f, high_y: 0f));
            map.Keep(piece: piece(id: 3, low_x: 1f, high_x: 3f, low_z: 0f, high_z: 6.5f, low_y: -0.5f, high_y: 0f));
            var touch = new TouchState();
            touch.Touch(piece_id: 1, side: TouchSide.Under);
            var crossing = new PieceCrossing();
            step(crossing: crossing, map: map, touch: touch, x: 0f, z: 1f, heading: 90f, home_x: 0f, home_y: 0f, home_z: 5.5f, time: 0f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                step(crossing: crossing, map: map, touch: touch, x: 0f, z: 1f, heading: 90f, home_x: 0f, home_y: 0f, home_z: 5.5f, time: i * 0.01f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
