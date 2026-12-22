// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Mind;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The faces of the way (docs/modio_spec.md 13.46; TASK-146): the guide gives the sides that a climb or a drop goes over, and the panels
    /// of those sides are marked in the orange of the way.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WayFacesTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the guide sees, in m.</summary>
        const float REACH = 30f;

        /// <summary>The tolerance for a number of a face.</summary>
        const float NEAR = 0.0005f;

        /// <summary>How far a square stands off the plane of its face, at most, in m (the lift of the squares).</summary>
        const float LIFTED = 0.05f;

        /// <summary>A floor 1 m high with a wall of 1 m across all of it, so the way to Home has to climb it.</summary>
        static readonly float[,] WALLED = { { 0f, 0f, 20f, 6f, 1f, 40f }, { 0f, 1f, 8f, 6f, 1f, 1f } };

        /// <summary>The floor with nothing on it.</summary>
        static readonly float[,] OPEN = { { 0f, 0f, 20f, 6f, 1f, 40f } };

        /// <summary>The floor and a block of 1 m on it, next to the cell from 0 to 1 (the block of PanelsTests).</summary>
        static readonly float[,] BLOCK = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 1.5f, 1f, 0.5f, 1f, 1f, 1f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The faces of the guide

        [Test, Description("A way that climbs a wall has the face of the climb: the lower and the higher height, and the stands of the two leaves")]
        public void WayFaces_AWayWithAClimb_GivesTheFaceOfTheClimb() {
            Guide guide = Planned(boxes: WALLED);
            var faces = new float[6 * 8];
            int count = guide.WayFaces(into: faces);
            Assert.That(count, Is.GreaterThanOrEqualTo(1));
            Assert.That(faces[4], Is.EqualTo(1f).Within(NEAR), "the lower height");
            Assert.That(faces[5], Is.EqualTo(2f).Within(NEAR), "the higher height");
            Assert.That(faces[1], Is.LessThan(8f), "the start is before the wall");
            Assert.That(faces[3], Is.GreaterThan(7.5f), "the end is on the wall");
        }

        [Test, Description("A way of runs only has no face")]
        public void WayFaces_AWayOfRunsOnly_GivesNone() {
            Guide guide = Planned(boxes: OPEN);
            Assert.That(guide.WayFaces(into: new float[6 * 8]), Is.EqualTo(0));
        }

        [Test, Description("Before a way is planned there is no face")]
        public void WayFaces_BeforeAWay_GivesNone() {
            Known know = GuideMindTests.Make(boxes: WALLED);
            var guide = new Guide(known: know);
            Assert.That(guide.WayFaces(into: new float[6 * 8]), Is.EqualTo(0));
        }

        [Test, Description("With less room than the faces of the way, the room is not passed")]
        public void WayFaces_WithRoomForNoFace_GivesNone() {
            Guide guide = Planned(boxes: WALLED);
            Assert.That(guide.WayFaces(into: new float[5]), Is.EqualTo(0));
        }

        [Test, Description("To give the faces takes no memory")]
        public void WayFaces_TakesNoMemory() {
            Guide guide = Planned(boxes: WALLED);
            var faces = new float[6 * 8];
            guide.WayFaces(into: faces);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                guide.WayFaces(into: faces);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The squares of the faces

        [Test, Description("The squares on the face between the two stands are marked, and the squares of the other faces are not")]
        public void MarkWay_AFaceOfAClimbAcross_MarksTheSquaresOfThatFaceOnly() {
            Panels panels = SeenBlock();
            var faces = new[] { 0.5f, 0.5f, 1.5f, 0.5f, 1f, 2f };
            int marked = panels.MarkWay(places: new float[3], count: 0, faces: faces, face_count: 1);
            Assert.That(marked, Is.GreaterThanOrEqualTo(1));
            Assert.That(panels.WaySides, Is.EqualTo(marked));
            int near = 0;
            for (int square = 0; square < panels.Count; square++) {
                float[] box = PanelsTests.Bounds(panels: panels, square: square);
                bool on_face = Math.Abs(box[0] - 1f) < LIFTED && Math.Abs(box[3] - 1f) < LIFTED;
                Assert.That(panels.OnWay(square: square), Is.EqualTo(on_face), "square " + square);
                if (on_face) {
                    near++;
                }
            }
            Assert.That(near, Is.EqualTo(marked));
        }

        [Test, Description("A face along the other axis marks the squares of the face that looks across the line")]
        public void MarkWay_AFaceOfAClimbAhead_MarksTheSquaresOfThatFace() {
            Panels panels = SeenBlock();
            var faces = new[] { 1.5f, 1.5f, 1.5f, 0.5f, 1f, 2f };
            int marked = panels.MarkWay(places: new float[3], count: 0, faces: faces, face_count: 1);
            Assert.That(marked, Is.GreaterThanOrEqualTo(1));
            for (int square = 0; square < panels.Count; square++) {
                float[] box = PanelsTests.Bounds(panels: panels, square: square);
                bool on_face = Math.Abs(box[2] - 1f) < LIFTED && Math.Abs(box[5] - 1f) < LIFTED && Math.Abs(box[1] - box[4]) > NEAR;
                Assert.That(panels.OnWay(square: square), Is.EqualTo(on_face), "square " + square);
            }
        }

        [Test, Description("A face at other heights, or with a start far from the plane, marks no square")]
        public void MarkWay_AFaceAtOtherHeightsOrFarAway_MarksNoSquare() {
            Panels panels = SeenBlock();
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: new[] { 0.5f, 0.5f, 1.5f, 0.5f, 3f, 4f }, face_count: 1), Is.EqualTo(0));
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: new[] { -1.5f, 0.5f, 1.5f, 0.5f, 1f, 2f }, face_count: 1), Is.EqualTo(0));
            Assert.That(panels.WaySides, Is.EqualTo(0));
        }

        [Test, Description("A face whose two stands are on one side of the plane, or whose line meets the plane beside the squares, marks no square")]
        public void MarkWay_APlaneNotBetweenOrAMeetBesideTheSquare_MarksNoSquare() {
            Panels panels = SeenBlock();
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: new[] { 1.4f, 0.5f, 1.8f, 0.5f, 1f, 2f }, face_count: 1), Is.EqualTo(0), "both stands past the plane");
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: new[] { 0.5f, 2.5f, 1.5f, 2.5f, 1f, 2f }, face_count: 1), Is.EqualTo(0), "the line meets the plane beside the block");
        }

        [Test, Description("With no face a side square is never marked, as before")]
        public void MarkWay_NoFace_NeverMarksASide() {
            Panels panels = SeenBlock();
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: new float[6], face_count: 0), Is.EqualTo(0));
            Assert.That(panels.WaySides, Is.EqualTo(0));
        }

        [Test, Description("A new mark takes the old ones off, side squares too, and marking takes no memory")]
        public void MarkWay_ANewMark_TakesTheOldSidesOffAndTakesNoMemory() {
            Panels panels = SeenBlock();
            var faces = new[] { 0.5f, 0.5f, 1.5f, 0.5f, 1f, 2f };
            panels.MarkWay(places: new float[3], count: 0, faces: faces, face_count: 1);
            Assert.That(panels.MarkWay(places: new float[3], count: 0, faces: faces, face_count: 0), Is.EqualTo(0));
            for (int square = 0; square < panels.Count; square++) {
                Assert.That(panels.OnWay(square: square), Is.False);
            }
            var none = new float[3];
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 100; n++) {
                panels.MarkWay(places: none, count: 0, faces: faces, face_count: 1);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A guide that has planned the way to Home 12 m ahead, from the body at 2.5 ahead, over the boxes.</summary>
        static Guide Planned(float[,] boxes) {
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            // From high up, so that the floor behind the wall is seen too.
            know.Look(eye_x: 0.5f, eye_y: 8f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 80f);
            guide.SeeHome(home_x: 0f, home_z: 14f);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            return guide;
        }

        /// <summary>The panels of the floor and the block, with everything seen.</summary>
        static Panels SeenBlock() {
            Known know = PanelsTests.Make(boxes: BLOCK);
            PanelsTests.markEverything(know: know);
            var panels = new Panels(know: know, boxes: BLOCK, room: 512);
            panels.Build();
            return panels;
        }
    }
}
