// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Text.RegularExpressions;
using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A call of Next, and a call of Look, make no garbage once the same call has been made before (TASK-078, §11.7.10).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ZeroGarbageGuideTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The map of level 1 with a strip of cells seen (the floor, across 0, ahead 0 to 5): each is an edge, so the
        // guide looks round and searches for an edge to go to.
        static CellMap stripMap() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 1).Boxes);
            for (int j = 0; j <= 5; j++) {
                map.MarkSeen(i: 0, k: 0, j: j);
            }
            return map;
        }

        // Runs the guide over the frames and gives the bytes the calls of Next made; notes tells how many frames gave a note.
        static long bytesOfNext(CellGuide guide, float[,] boxes, int frames, out int notes) {
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            long bytes = 0;
            notes = 0;
            for (int frame = 0; frame < frames; frame++) {
                long before = GC.GetAllocatedBytesForCurrentThread();
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                bytes += GC.GetAllocatedBytesForCurrentThread() - before;
                if (guide.NoteLength > 0) {
                    notes++;
                }
                body.Step(held: held);
            }
            return bytes;
        }

        // Moves the eye along level 1 and gives the bytes the calls of Look made, but not those of the first call.
        static long bytesOfLook(int frames) {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            var eye = new CellEye(map: new CellMap(-32, 32, -16, 16, -16, 80), world: boxes);
            long bytes = 0;
            for (int frame = 0; frame < frames; frame++) {
                long before = GC.GetAllocatedBytesForCurrentThread();
                eye.Look(eye_x: 0f, eye_y: 1.6f, eye_z: frame * 6f, heading_degrees: 0f, reach: 30f, half_yaw: 90f, half_pitch: 45f);
                if (frame > 0) {
                    bytes += GC.GetAllocatedBytesForCurrentThread() - before;
                }
            }
            Assert.That(eye.BoxCount, Is.GreaterThan(0));
            return bytes;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("Home is not known: the body looks round and the guide searches for an edge; the calls of Next make no garbage")]
        public void Next_WhileLookingForAnEdge_MakesNoGarbage() {
            bytesOfNext(guide: new CellGuide(map: stripMap()), boxes: DeskLevel.Of(number: 1).Boxes, frames: 120, notes: out int warm);
            long bytes = bytesOfNext(guide: new CellGuide(map: stripMap()), boxes: DeskLevel.Of(number: 1).Boxes, frames: 120, notes: out int notes);
            Assert.That(notes, Is.GreaterThan(0));
            Assert.That(bytes, Is.EqualTo(0));
        }

        [Test, Description("Home is known: the body walks the way, one note for each step; the calls of Next make no garbage")]
        public void Next_WhileWalkingTheWay_MakesNoGarbage() {
            DeskLevel level = DeskLevel.Of(number: 1);
            bytesOfNext(guide: new CellGuide(boxes: level.Boxes, home_x: level.HomeX, home_z: level.HomeZ), boxes: level.Boxes, frames: 120, notes: out int warm);
            long bytes = bytesOfNext(guide: new CellGuide(boxes: level.Boxes, home_x: level.HomeX, home_z: level.HomeZ), boxes: level.Boxes, frames: 120, notes: out int notes);
            Assert.That(notes, Is.GreaterThan(1));
            Assert.That(bytes, Is.EqualTo(0));
        }

        [Test, Description("The calls of Look make no garbage, even when a box is seen for the first time")]
        public void Look_WhileTheEyeMoves_MakesNoGarbage() {
            Assert.That(bytesOfLook(frames: 3), Is.EqualTo(0));
        }

        [Test, Description("The note keeps its text, and NoteLength is its length, with no string made")]
        public void Note_KeepsItsTextAndNoteLengthIsItsLength() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new CellGuide(boxes: boxes, home_x: level.HomeX, home_z: level.HomeZ);
            var step = new Regex(@"^way \d+ (Run|Climb|Drop|Jump)( \d+)? from \(-?\d+,-?\d+,-?\d+\) to \(-?\d+,-?\d+,-?\d+\)( on)?$");
            int steps = 0;
            for (int frame = 0; frame < 400; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                Assert.That(guide.NoteLength, Is.EqualTo(guide.Note.Length), "frame " + frame);
                if (guide.NoteLength > 0 && steps == 0) {
                    Assert.That(step.IsMatch(guide.Note), Is.True, guide.Note);
                    steps++;
                }
                body.Step(held: held);
            }
            Assert.That(steps, Is.EqualTo(1));
        }
    }
}
