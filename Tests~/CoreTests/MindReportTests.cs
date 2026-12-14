// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A step that has ended is given to the stub mind (docs/route_points_spec.md 5, rule C).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MindReportTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A run that was done: Fatigue grows by the time of the step, Fear does not move")]
        public void Apply_RunDone_RaisesFatigueByTheTime() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Run, failed: false, seconds: 10f);
            Assert.That(mind.Fatigue, Is.EqualTo(0.6f).Within(NEAR));
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
        }

        [Test, Description("A climb that was done grows Fatigue as a run does, and by 0.1 more for the climb")]
        public void Apply_ClimbDone_RaisesFatigueByTheTime() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Climb, failed: false, seconds: 10f);
            Assert.That(mind.Fatigue, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
        }

        [Test, Description("A climb that was done takes 0.25 off Curiosity")]
        public void Apply_ClimbDone_TakesCuriosityDown() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Climb, failed: false, seconds: 10f);
            Assert.That(mind.Curiosity, Is.EqualTo(0.25f).Within(NEAR));
        }

        [Test, Description("A run that was done does not move Curiosity")]
        public void Apply_RunDone_DoesNotMoveCuriosity() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Run, failed: false, seconds: 10f);
            Assert.That(mind.Curiosity, Is.EqualTo(0.5f));
        }

        [Test, Description("A climb that failed moves neither Curiosity nor Fatigue")]
        public void Apply_ClimbFailed_ChangesNeitherCuriosityNorFatigue() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Climb, failed: true, seconds: 10f);
            Assert.That(mind.Curiosity, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("A drop that was done raises Fear a little")]
        public void Apply_DropDone_RaisesFear() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Drop, failed: false, seconds: 2f);
            Assert.That(mind.Fear, Is.EqualTo(0.55f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("A jump that was done changes no door")]
        public void Apply_JumpDone_ChangesNothing() {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: CellMove.Jump, failed: false, seconds: 2f);
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [TestCase(CellMove.Jump), TestCase(CellMove.Drop)]
        [Description("A jump or a drop that failed is a fall: Fear grows by a fall, and not by a drop")]
        public void Apply_JumpFailed_AndDropFailed_RaiseFearByAFall(CellMove move) {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: move, failed: true, seconds: 2f);
            Assert.That(mind.Fear, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }

        [TestCase(CellMove.Run), TestCase(CellMove.Climb)]
        [Description("A run or a climb that failed changes no door")]
        public void Apply_RunFailed_AndClimbFailed_ChangeNothing(CellMove move) {
            var mind = new StubMind();
            MindReport.Apply(mind: mind, move: move, failed: true, seconds: 10f);
            Assert.That(mind.Fear, Is.EqualTo(0.5f));
            Assert.That(mind.Fatigue, Is.EqualTo(0.5f));
        }
    }
}
