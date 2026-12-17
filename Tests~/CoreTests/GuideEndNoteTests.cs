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
    /// The guide says why it ends: the note of the end holds the counts of its map (TASK-095, §11.7.12).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideEndNoteTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor of 2 by 2 cells with every cell round it seen: there is no edge to go to.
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

        // The same floor with only its four cells seen: each of them is an edge.
        static CellMap fourCellMap() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 1f, -1f, 1f, 2f, 1f, 2f });
            for (int i = 0; i <= 1; i++) {
                for (int j = 0; j <= 1; j++) {
                    map.MarkSeen(i: i, k: 0, j: j);
                }
            }
            return map;
        }

        // Runs a guide that has seen Home until it ends and gives its note; ending_bytes is what the call that ended made (-1 if it did not end).
        static string runToEnd(CellMap map, int frames, out long ending_bytes) {
            var guide = new CellGuide(map: map);
            guide.SeeHome(home_x: 0f, home_z: 28.75f);
            var body = new DeskHuman(boxes: new float[,] { { 1f, -1f, 1f, 2f, 1f, 2f } }, x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            ending_bytes = -1;
            for (int frame = 0; frame < frames; frame++) {
                long before = GC.GetAllocatedBytesForCurrentThread();
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * 0.02);
                long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                if (guide.Ended) {
                    ending_bytes = bytes;
                    return guide.Note;
                }
                body.Step(held: held);
            }
            return "";
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WhenItEnds_SaysTheCountsOfAMapWithNoEdge() {
            string note = runToEnd(map: noEdgeMap(), frames: 300, ending_bytes: out long bytes);
            Assert.That(bytes, Is.GreaterThanOrEqualTo(0), "the guide did not end");
            Assert.That(note, Does.Contain("known 64 edges 0 done 0 blocked 0 home (0,28)"));
        }

        [Test]
        public void Next_WhenItEnds_CountsTheKnownCellsAndTheEdges() {
            string note = runToEnd(map: fourCellMap(), frames: 11000, ending_bytes: out long bytes);
            Assert.That(bytes, Is.GreaterThanOrEqualTo(0), "the guide did not end");
            Assert.That(note, Does.Contain("known 4 edges 4 done"));
            Assert.That(note, Does.Match(@"done \d+ blocked \d+ home \(0,28\)"));
        }

        [Test]
        public void Next_WhenItEnds_KeepsTheTextBeforeTheCounts() {
            string note = runToEnd(map: noEdgeMap(), frames: 300, ending_bytes: out long bytes);
            Assert.That(bytes, Is.GreaterThanOrEqualTo(0), "the guide did not end");
            Assert.That(note, Does.StartWith("no way from ("));
            Assert.That(note.IndexOf("known", StringComparison.Ordinal), Is.GreaterThan(note.IndexOf(')')));
        }

        [Test]
        public void Next_WhenItEnds_MakesNoGarbage() {
            runToEnd(map: noEdgeMap(), frames: 300, ending_bytes: out long warm);
            Assert.That(warm, Is.GreaterThanOrEqualTo(0), "the guide did not end");
            runToEnd(map: noEdgeMap(), frames: 300, ending_bytes: out long bytes);
            Assert.That(bytes, Is.EqualTo(0));
        }
    }
}
