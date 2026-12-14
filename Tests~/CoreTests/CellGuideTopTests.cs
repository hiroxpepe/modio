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
    /// Edge-6: with the sixth way of Edge the guide goes to a seen top that it can climb to (TASK-098, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideTopTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The strip of CellGuideFreshEdgeTests, with a block of one cell ahead of the body (across 0, ahead 1) whose top is seen.
        static CellMap stripMap(bool block) {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 1f, -1f, 5f, 2f, 1f, 10f });
            if (block) {
                map.Learn(box: new float[] { 0.5f, 0f, 1.5f, 1f, 1f, 1f });
            }
            for (int i = -1; i <= 2; i++) {
                for (int j = 0; j <= 3; j++) {
                    map.MarkSeen(i: i, k: 0, j: j);
                }
            }
            if (block) {
                map.MarkSeen(i: 0, k: 1, j: 1);
            }
            return map;
        }

        // A seed whose way of Edge is the one that is asked for; 0u when none is found in 1 to 500.
        static uint seedOfEdgeWay(int way) {
            for (uint seed = 1u; seed <= 500u; seed++) {
                if (Habit.Of(seed: seed, point: Habit.EDGE, ways: Habit.EDGE_WAYS) == way) {
                    return seed;
                }
            }
            return 0u;
        }

        static string firstNote(bool block, uint seed) {
            var guide = new CellGuide(map: stripMap(block: block));
            var mind = new StubMind();
            mind.Seed = seed;
            guide.Mind = mind;
            DeskHuman body = new DeskHuman(boxes: new float[,] { { 1f, -1f, 5f, 2f, 1f, 10f } }, x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: 0.0);
            return guide.Note;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WithEdgeSixAndATopInView_GoesToTheTop() {
            uint seed = seedOfEdgeWay(way: 5);
            Assert.That(seed, Is.Not.EqualTo(0u), "a seed of the sixth way");
            Assert.That(firstNote(block: true, seed: seed), Does.Contain("top;"));
        }

        [Test]
        public void Next_WithEdgeOneAndATopInView_DoesNotGoToTheTop() {
            uint seed = seedOfEdgeWay(way: 0);
            Assert.That(seed, Is.Not.EqualTo(0u), "a seed of the first way");
            Assert.That(firstNote(block: true, seed: seed), Does.Not.Contain("top"));
        }

        [Test]
        public void Next_WithEdgeSixAndNoTop_TakesTheNearestEdge() {
            uint seed = seedOfEdgeWay(way: 5);
            Assert.That(seed, Is.Not.EqualTo(0u), "a seed of the sixth way");
            string note = firstNote(block: false, seed: seed);
            Assert.That(note, Does.Contain("way"));
            Assert.That(note, Does.Not.Contain("top"));
        }

        [Test]
        public void Next_WithEdgeSixAndATopInView_MakesNoGarbage() {
            uint seed = seedOfEdgeWay(way: 5);
            Assert.That(seed, Is.Not.EqualTo(0u), "a seed of the sixth way");
            firstNote(block: true, seed: seed);
            var guide = new CellGuide(map: stripMap(block: true));
            var mind = new StubMind();
            mind.Seed = seed;
            guide.Mind = mind;
            long before = GC.GetAllocatedBytesForCurrentThread();
            guide.Next(x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
