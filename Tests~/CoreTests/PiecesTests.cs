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
    /// Unit tests for <see cref="Pieces"/> and <see cref="PieceMap"/>
    /// (modio TASK-052). See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PiecesTests {

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A piece from its lowest and highest x, y and z.</summary>
        static Piece piece(float low_x, float high_x, float low_z, float high_z, float low_y, float high_y, int id = 2, string kind = Pieces.GROUND) {
            return new Piece(id: id, kind: kind, min: new Vector3(x: low_x, y: low_y, z: low_z), max: new Vector3(x: high_x, y: high_y, z: high_z));
        }

        /// <summary>The piece stood on in each test.</summary>
        static Piece from_piece() => piece(low_x: -2.5f, high_x: 2.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f, id: 1);

        /// <summary>The link from a to b, with the radius 0.15, no room over the head, and the height that takes the body away at -9.5.</summary>
        static PieceLink link(Piece to_piece) => Pieces.LinkOf(from_piece: from_piece(), to_piece: to_piece, body_radius: 0.15f, head_room: -1f, fall_away: -9.5f);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The crystal in sight

        /// <summary>A line that meets a piece only when it goes down more than 0.5 for each 1 across.</summary>
        sealed class SteepRays : IRaySource {
            public RawRay Cast(Vector3 from, Vector3 direction, float reach) {
                return new RawRay(hit: direction.Y < -0.45f, id_value: direction.Y < -0.45f ? 9 : 0);
            }
        }

        [Test]
        public void InSight_GivesTheCrystalInTheSightWithNoPieceOnTheLine() {
            var rays = new SteepRays();
            var eye = new Vector3(x: 0f, y: 1f, z: 0f);
            Assert.That(PieceEye.InSight(eye: eye, heading: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f, point: new Vector3(x: 0f, y: -1f, z: 10f), rays: rays), Is.True);
            Assert.That(PieceEye.InSight(eye: eye, heading: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f, point: new Vector3(x: 0f, y: -4f, z: 5f), rays: rays), Is.False);
            Assert.That(PieceEye.InSight(eye: eye, heading: 180f, reach: 30f, half_yaw: 90f, half_pitch: 45f, point: new Vector3(x: 0f, y: -1f, z: 10f), rays: rays), Is.False);
            Assert.That(PieceEye.InSight(eye: eye, heading: 0f, reach: 5f, half_yaw: 90f, half_pitch: 45f, point: new Vector3(x: 0f, y: -1f, z: 10f), rays: rays), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The kind by the name

        [Test]
        public void KindOf_GivesTheKindByTheName() {
            Assert.That(Pieces.KindOf(name: "Ground_5.0x0.5x5.0_Blue_1"), Is.EqualTo(Pieces.GROUND));
            Assert.That(Pieces.KindOf(name: "Block_1.0x1.0x1.0_Green_1"), Is.EqualTo(Pieces.BLOCK));
            Assert.That(Pieces.KindOf(name: "Wall_1"), Is.EqualTo(Pieces.WALL));
            Assert.That(Pieces.KindOf(name: "Despawn"), Is.EqualTo(""));
            Assert.That(Pieces.KindOf(name: "Home"), Is.EqualTo(""));
            Assert.That(Pieces.KindOf(name: ""), Is.EqualTo(""));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The links

        [Test]
        public void LinkOf_GivesEachLinkOfTheTable() {
            PieceLink walk = link(to_piece: piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: -0.5f, high_y: 0f));
            Assert.That(walk.Kind, Is.EqualTo(LinkKind.Walk));
            Assert.That(walk.Gap, Is.EqualTo(0f).Within(0.001f));
            Assert.That(walk.Rise, Is.EqualTo(0f).Within(0.001f));
            Assert.That(walk.Way, Is.EqualTo(0f));
            PieceLink climb = link(to_piece: piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: 0f, high_y: 1f));
            Assert.That(climb.Kind, Is.EqualTo(LinkKind.Climb));
            Assert.That(climb.Rise, Is.EqualTo(1f).Within(0.001f));
            PieceLink step = link(to_piece: piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: -0.25f, high_y: 0.25f));
            Assert.That(step.Kind, Is.EqualTo(LinkKind.Climb));
            Assert.That(step.Rise, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(link(to_piece: piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: 0f, high_y: 2f)).Kind, Is.EqualTo(LinkKind.None));
            PieceLink down = link(to_piece: piece(low_x: -2.5f, high_x: 2.5f, low_z: 5f, high_z: 10f, low_y: -3f, high_y: -2.25f));
            Assert.That(down.Kind, Is.EqualTo(LinkKind.GoDown));
            Assert.That(down.Rise, Is.EqualTo(-2.25f).Within(0.001f));
            PieceLink jump = link(to_piece: piece(low_x: -2.5f, high_x: 2.5f, low_z: 7.5f, high_z: 12.5f, low_y: -0.5f, high_y: 0f));
            Assert.That(jump.Kind, Is.EqualTo(LinkKind.Jump));
            Assert.That(jump.Gap, Is.EqualTo(2.5f).Within(0.001f));
            Assert.That(jump.Plan.Way, Is.Not.EqualTo(CrossingJump.None));
            Assert.That(link(to_piece: piece(low_x: -2.5f, high_x: 2.5f, low_z: 2f, high_z: 4f, low_y: 1.5f, high_y: 2f)).Kind, Is.EqualTo(LinkKind.None));
            Assert.That(link(to_piece: piece(low_x: 2.4f, high_x: 3.4f, low_z: 5f, high_z: 6f, low_y: -0.5f, high_y: 0f)).Kind, Is.EqualTo(LinkKind.None));
            PieceLink east = link(to_piece: piece(low_x: 2.5f, high_x: 3.5f, low_z: 0f, high_z: 5f, low_y: -0.5f, high_y: 0f));
            Assert.That(east.Kind, Is.EqualTo(LinkKind.Walk));
            Assert.That(east.Way, Is.EqualTo(90f));
            Assert.That(link(to_piece: piece(low_x: -2.5f, high_x: 2.5f, low_z: 5f, high_z: 10f, low_y: -10f, high_y: -9.5f)).Kind, Is.EqualTo(LinkKind.None));
            Assert.That(link(to_piece: piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: -0.5f, high_y: 0f, kind: Pieces.WALL)).Kind, Is.EqualTo(LinkKind.None));
        }

        [Test]
        public void PieceMap_ShutsALinkAtTheSecondStop() {
            var map = new PieceMap();
            map.AddStop(from: 1, to: 2);
            Assert.That(map.IsShut(from: 1, to: 2), Is.False);
            map.AddStop(from: 1, to: 2);
            Assert.That(map.IsShut(from: 1, to: 2), Is.True);
            Assert.That(map.IsShut(from: 2, to: 1), Is.False);
        }

        [Test]
        public void LinkOf_MakesNoBytes() {
            Piece walk_to = piece(low_x: -0.5f, high_x: 0.5f, low_z: 5f, high_z: 6f, low_y: -0.5f, high_y: 0f);
            Piece jump_to = piece(low_x: -2.5f, high_x: 2.5f, low_z: 7.5f, high_z: 12.5f, low_y: -0.5f, high_y: 0f);
            link(to_piece: jump_to);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) {
                link(to_piece: i % 2 == 0 ? walk_to : jump_to);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
