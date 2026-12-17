// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// An edge in a cell not yet stood in is gone to before the edge under the feet, and a turn says why (TASK-096, §11.7.13).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideFreshEdgeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor of 2 cells across and 10 ahead, with the cells 0 to 3 ahead (and 1 across each side) seen: the cells at 3 ahead
        // are edges, and so is the cell under the feet, because the cells behind it are not seen.
        static CellMap stripMap() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 1f, -1f, 5f, 2f, 1f, 10f });
            for (int i = -1; i <= 2; i++) {
                for (int j = 0; j <= 3; j++) {
                    map.MarkSeen(i: i, k: 0, j: j);
                }
            }
            return map;
        }

        // One cell of floor, and only that cell seen: the only edge is the one under the feet.
        static CellMap oneCellMap() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 0.5f, -1f, 0.5f, 1f, 1f, 1f });
            map.MarkSeen(i: 0, k: 0, j: 0);
            return map;
        }

        // A floor of 2 by 2 cells with every cell round it seen: there is no edge at all.
        static CellMap noEdgeMap() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 1f, -1f, 1f, 2f, 1f, 2f });
            for (int i = -3; i <= 4; i++) {
                for (int j = -3; j <= 4; j++) {
                    map.MarkSeen(i: i, k: 0, j: j);
                }
            }
            return map;
        }

        static DeskHuman bodyOn(float[,] boxes) {
            return new DeskHuman(boxes: boxes, x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
        }

        static string firstNote(CellMap map, float[,] boxes, StubMind? mind) {
            var guide = new CellGuide(map: map);
            guide.Mind = mind;
            DeskHuman body = bodyOn(boxes: boxes);
            guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0.0);
            return guide.Note;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WithAnEdgeAheadAndTheOwnCellAnEdge_WalksAtOnce() {
            string note = firstNote(map: stripMap(), boxes: new float[,] { { 1f, -1f, 5f, 2f, 1f, 10f } }, mind: null);
            Assert.That(note, Does.Contain("way"));
            Assert.That(note, Does.Not.Contain("turn"));
        }

        [Test]
        public void Next_WithOnlyTheOwnCellAnEdge_LooksRoundWithTheReasonOwnEdge() {
            string note = firstNote(map: oneCellMap(), boxes: new float[,] { { 0.5f, -1f, 0.5f, 1f, 1f, 1f } }, mind: null);
            Assert.That(note, Does.Match(@"turn -?\d+ own_edge unseen 8 11111111 edges 0 fresh 0"));
        }

        [Test]
        public void Next_WithNoEdgeAtAll_LooksRoundWithTheReasonNoEdgeInView() {
            string note = firstNote(map: noEdgeMap(), boxes: new float[,] { { 1f, -1f, 1f, 2f, 1f, 2f } }, mind: null);
            Assert.That(note, Does.Match(@"turn -?\d+ no_edge_in_view unseen 0 00000000 edges 0 fresh 0"));
        }

        [Test]
        public void Next_WhenAllTheEdgesAreStoodIn_DoesNotStopDeadAndDoesNotEnd() {
            float[,] boxes = new float[,] { { 1f, -1f, 5f, 2f, 1f, 10f } };
            var guide = new CellGuide(map: stripMap());
            DeskHuman body = bodyOn(boxes: boxes);
            int walked = 0;
            int acted = 0;
            for (int frame = 0; frame < 1500; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * 0.02);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
                if (guide.NoteLength > 0 && guide.Note.Contains("way")) {
                    walked++;
                }
                if (frame >= 750 && held != WalkButtons.None) {
                    acted++;
                }
                body.Step(held: held);
            }
            Assert.That(walked, Is.GreaterThan(0), "it did not walk to the edge");
            Assert.That(acted, Is.GreaterThan(0), "it stopped dead");
        }

        static uint lookThreeSeed() {
            uint seed = 0;
            while (seed < 100 && Habit.Of(seed: seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS) != 2) {
                seed++;
            }
            Assert.That(seed, Is.LessThan(100u), "no seed gives Look-3");
            return seed;
        }

        [Test]
        public void Next_WithTheWayOfLookThree_AndAnEdgeInView_DoesNotTurn() {
            var mind = new StubMind();
            mind.Seed = lookThreeSeed();
            string note = firstNote(map: stripMap(), boxes: new float[,] { { 1f, -1f, 5f, 2f, 1f, 10f } }, mind: mind);
            Assert.That(note, Does.Not.Contain("look_first"));
            Assert.That(note, Does.Not.Contain("turn"));
        }

        [Test]
        public void Next_WithTheWayOfLookThree_TurnsFirstToTheBack() {
            var mind = new StubMind();
            mind.Seed = lookThreeSeed();
            float[,] floor = new float[,] { { 0.5f, -1f, 0.5f, 1f, 1f, 1f } };
            string back = firstNote(map: oneCellMap(), boxes: floor, mind: mind);
            string side = firstNote(map: oneCellMap(), boxes: floor, mind: null);
            Assert.That(back, Does.Contain("turn 180 "));
            Assert.That(side, Does.Not.Contain("turn 180 "));
        }

        [Test]
        public void Next_WhenItTurnsWithTheWayOfLookThree_MakesNoGarbage() {
            var mind = new StubMind();
            mind.Seed = lookThreeSeed();
            float[,] floor = new float[,] { { 0.5f, -1f, 0.5f, 1f, 1f, 1f } };
            firstNote(map: oneCellMap(), boxes: floor, mind: mind);
            var guide = new CellGuide(map: oneCellMap());
            guide.Mind = mind;
            DeskHuman body = bodyOn(boxes: floor);
            long before = GC.GetAllocatedBytesForCurrentThread();
            guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0.0);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(guide.Note, Does.Contain("turn 180 "));
            Assert.That(bytes, Is.EqualTo(0));
        }

        [Test]
        public void Next_WhenItTurns_MakesNoGarbage() {
            firstNote(map: oneCellMap(), boxes: new float[,] { { 0.5f, -1f, 0.5f, 1f, 1f, 1f } }, mind: null);
            var guide = new CellGuide(map: oneCellMap());
            DeskHuman body = bodyOn(boxes: new float[,] { { 0.5f, -1f, 0.5f, 1f, 1f, 1f } });
            long before = GC.GetAllocatedBytesForCurrentThread();
            guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0.0);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(guide.Note, Does.Contain("turn"));
            Assert.That(bytes, Is.EqualTo(0));
        }
    }
}
