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
    /// The want to climb: while Curiosity is more than Fatigue the guide goes to a seen top that it can climb to (TASK-099, docs/route_points_spec.md 5, rule H).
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

        // A mind with a want to climb: Curiosity 0.8 is more than Fatigue 0.5.
        static StubMind wantingMind() {
            var mind = new StubMind();
            mind.Affect(need: "curiosity", delta: 0.3f);
            return mind;
        }

        static CellGuide guideOf(StubMind? mind, bool block, bool home) {
            var guide = new CellGuide(map: stripMap(block: block));
            if (home) {
                guide.SeeHome(home_x: 1.5f, home_z: 3.5f);
            }
            guide.Mind = mind;
            return guide;
        }

        static string firstNote(StubMind? mind, bool block, bool home) {
            CellGuide guide = guideOf(mind: mind, block: block, home: home);
            guide.Next(x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            return guide.Note;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WhenTheWantHolds_AndATopIsInView_GoesToTheTop() {
            Assert.That(firstNote(mind: wantingMind(), block: true, home: false), Does.Contain("top;"));
        }

        [Test]
        public void Next_WhenTheWantHolds_AndHomeIsSeenWithAWay_GoesToTheTopFirst() {
            Assert.That(firstNote(mind: wantingMind(), block: true, home: true), Does.Contain("top;"));
        }

        [Test]
        public void Next_WhenTheWantDoesNotHold_DoesNotGoToTheTop() {
            Assert.That(firstNote(mind: new StubMind(), block: true, home: false), Does.Not.Contain("top"));
        }

        [Test]
        public void Next_WhenCuriosityIsNotMoreThanFatigue_AndHomeIsSeen_GoesToHome() {
            string note = firstNote(mind: new StubMind(), block: true, home: true);
            Assert.That(note, Does.Not.Contain("top"));
            Assert.That(note, Does.Contain("way"));
        }

        [Test]
        public void Next_WithNoMind_DoesNotGoToTheTop() {
            Assert.That(firstNote(mind: null, block: true, home: false), Does.Not.Contain("top"));
        }

        [Test]
        public void Next_WhenTheWantHolds_AndNoTopIsInView_TakesTheNearestEdge() {
            string note = firstNote(mind: wantingMind(), block: false, home: false);
            Assert.That(note, Does.Contain("way"));
            Assert.That(note, Does.Not.Contain("top"));
        }

        [Test]
        public void Next_AfterAStepToTheTopFailed_DoesNotGoToThatTopAgain() {
            CellGuide guide = guideOf(mind: wantingMind(), block: true, home: false);
            guide.Next(x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Note, Does.Contain("top;"));
            guide.Next(x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 7.0);
            Assert.That(guide.Note, Does.Contain("failed;"));
            Assert.That(guide.Note, Does.Not.Contain("top"));
        }

        [Test]
        public void Next_FirstNote_HoldsTheCuriosityAfterTheHabit() {
            string note = firstNote(mind: wantingMind(), block: true, home: false);
            Assert.That(note, Does.Contain("curiosity 80;"));
            Assert.That(note.IndexOf("habit", StringComparison.Ordinal), Is.LessThan(note.IndexOf("curiosity", StringComparison.Ordinal)));
        }

        [Test]
        public void Next_WhenTheWantHolds_AndATopIsInView_MakesNoGarbage() {
            firstNote(mind: wantingMind(), block: true, home: false);
            CellGuide guide = guideOf(mind: wantingMind(), block: true, home: false);
            long before = GC.GetAllocatedBytesForCurrentThread();
            guide.Next(x: 0.5f, y: DeskHuman.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
