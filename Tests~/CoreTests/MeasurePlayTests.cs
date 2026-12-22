// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Route;
using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The buttons of a run on the PC given again to the body of the desk, and the gap between the two
    /// (Tools~/Measure/README.md).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MeasurePlayTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The time of one frame of the made runs.</summary>
        const float TIME = 1f / 60f;

        /// <summary>The frames of the made runs.</summary>
        const int FRAMES = 150;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The log

        [Test]
        public void Frames_ReadTheBodyAndTheButtonsOfARecord() {
            PlayFrame[] frames = PlayLog.Frames(lines: new[] {
                "head records=1",
                "boxes 1 ; 7:0.000,-1.000,0.000,40.000,1.000,40.000",
                "n1 f12 r1 dt0.0200 p1.000,0.055,2.000 h90.000 v3.000 u-0.500 g1 bup+run/up W13 y3.000,0.250",
                "end records 1 lines 1",
            });
            Assert.That(frames.Length, Is.EqualTo(1));
            PlayFrame frame = frames[0];
            Assert.That(new[] { frame.X, frame.Y, frame.Z, frame.Heading, frame.Time }, Is.EqualTo(new[] { 1f, 0.055f, 2f, 90f, 0.02f }).Within(1e-6f));
            Assert.That(new[] { frame.SpeedAcross, frame.SpeedUp, frame.SpeedAhead }, Is.EqualTo(new[] { 3f, -0.5f, 0.25f }).Within(1e-6f));
            Assert.That(frame.Number, Is.EqualTo(12));
            Assert.That(frame.Grounded, Is.True);
            Assert.That(frame.Given, Is.EqualTo(WalkButtons.Up | WalkButtons.Run));
        }

        [Test]
        public void Frames_OfALogWithNoRecord_AreNone() {
            Assert.That(PlayLog.Frames(lines: new[] { "head records=0", "end records 0 lines 0" }), Is.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The gap

        [TestCase(0f)]
        [TestCase(0.5f)]
        public void Timed_OfARunMadeByTheDeskBody_HasNoGap(float seconds) {
            PlayGap gap = new PlayAgain(boxes: floor(), frames: made(late: 0)).Timed(seconds: seconds, late: 0);
            Assert.That(gap.Windows, Is.GreaterThan(0));
            Assert.That(gap.AcrossMost, Is.LessThan(seconds == 0f ? 0.05f : 0.2f));
            Assert.That(gap.HeightMost, Is.LessThan(0.001f));
        }

        [Test]
        public void Whole_OfARunMadeByTheDeskBody_HasNoGap() {
            PlayGap gap = new PlayAgain(boxes: floor(), frames: made(late: 0)).Whole(late: 0);
            Assert.That(gap.Windows, Is.EqualTo(1));
            Assert.That(gap.AcrossMost, Is.LessThan(0.001f));
        }

        [Test]
        public void Whole_WithTheButtonsOneFrameLate_FitsOnlyWithLateOne() {
            var play = new PlayAgain(boxes: floor(), frames: made(late: 1));
            Assert.That(play.Whole(late: 1).AcrossMost, Is.LessThan(0.001f));
            Assert.That(play.Whole(late: 0).AcrossMost, Is.GreaterThan(0.01f));
        }

        [Test]
        public void Whole_GivesTheGapOfAPlaceMovedInTheLog_AndItsFrame() {
            PlayFrame[] frames = made(late: 0);
            PlayFrame last = frames[FRAMES - 1];
            frames[FRAMES - 1] = new PlayFrame(number: last.Number, time: last.Time, x: last.X + 0.3f, y: last.Y + 0.1f, z: last.Z + 0.4f, heading: last.Heading, speed_across: last.SpeedAcross, speed_up: last.SpeedUp, speed_ahead: last.SpeedAhead, grounded: last.Grounded, given: last.Given);
            PlayGap gap = new PlayAgain(boxes: floor(), frames: frames).Whole(late: 0);
            Assert.That(gap.AcrossMost, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(gap.HeightMost, Is.EqualTo(0.1f).Within(0.001f));
            Assert.That(gap.MostAt, Is.EqualTo(last.Number));
        }

        [Test]
        public void Jumps_TakesEachJumpFromTheGroundToTheGround() {
            PlayGap gap = new PlayAgain(boxes: floor(), frames: made(late: 0)).Jumps(late: 0);
            Assert.That(gap.Windows, Is.EqualTo(1));
        }

        [Test]
        public void Timed_DoesNotGoOverALostFrame() {
            PlayFrame[] frames = made(late: 0);
            var two = new[] { frames[0], frames[5] };
            Assert.That(new PlayAgain(boxes: floor(), frames: two).Timed(seconds: 0f, late: 0).Windows, Is.EqualTo(0));
        }

        [Test]
        public void EveryGap_MakesNoGarbage() {
            var play = new PlayAgain(boxes: floor(), frames: made(late: 0));
            play.Timed(seconds: 0.5f, late: 0);
            play.Jumps(late: 0);
            play.Whole(late: 0);
            long before = GC.GetAllocatedBytesForCurrentThread();
            play.Timed(seconds: 0f, late: 1);
            play.Timed(seconds: 0.5f, late: 0);
            play.Jumps(late: 0);
            play.Whole(late: 0);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The track of a jump

        [Test]
        public void Track_OfAJumpOfAMadeRun_GivesTheStateOfEachFrame() {
            PlayFrame[] frames = made(late: 0);
            var play = new PlayAgain(boxes: floor(), frames: frames);
            var into = new PlayStep[FRAMES];
            int end = play.Jumps(late: 0).MostAt;
            int count = play.Track(frame: end, late: 0, into: into);
            Assert.That(count, Is.GreaterThan(10));
            Assert.That(frames[into[0].At].Number, Is.EqualTo(31));
            Assert.That(frames[into[count - 1].At].Number, Is.EqualTo(end));
            for (int n = 0; n < count; n++) {
                PlayFrame frame = frames[into[n].At];
                Assert.That(new[] { into[n].X, into[n].Y, into[n].Z }, Is.EqualTo(new[] { frame.X, frame.Y, frame.Z }).Within(0.001f));
                Assert.That(new[] { into[n].SpeedAcross, into[n].SpeedUp, into[n].SpeedAhead }, Is.EqualTo(new[] { frame.SpeedAcross, frame.SpeedUp, frame.SpeedAhead }).Within(0.001f));
                Assert.That(into[n].Heading, Is.EqualTo(frame.Heading).Within(0.001f));
                Assert.That(into[n].Grounded, Is.EqualTo(frame.Grounded));
            }
        }

        [Test]
        public void Track_OfAFrameWhereNoJumpEnds_GivesNothing() {
            var play = new PlayAgain(boxes: floor(), frames: made(late: 0));
            Assert.That(play.Track(frame: 2, late: 0, into: new PlayStep[FRAMES]), Is.EqualTo(0));
        }

        [Test]
        public void Track_IntoAShortArray_WritesAsManyAsFit() {
            var play = new PlayAgain(boxes: floor(), frames: made(late: 0));
            Assert.That(play.Track(frame: play.Jumps(late: 0).MostAt, late: 0, into: new PlayStep[3]), Is.EqualTo(3));
        }

        [Test]
        public void Track_MakesNoGarbage() {
            var play = new PlayAgain(boxes: floor(), frames: made(late: 0));
            var into = new PlayStep[FRAMES];
            int end = play.Jumps(late: 0).MostAt;
            play.Track(frame: end, late: 0, into: into);
            long before = GC.GetAllocatedBytesForCurrentThread();
            int count = play.Track(frame: end, late: 0, into: into);
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(count, Is.GreaterThan(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A wide floor with its top at 0.
        static float[,] floor() {
            return new float[,] { { 0f, -1f, 0f, 40f, 1f, 40f } };
        }

        // A run of the desk body: a run ahead with one jump. With late 1 the body acts on the buttons of the frame before.
        static PlayFrame[] made(int late) {
            var body = new DeskHuman(boxes: floor(), x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var frames = new PlayFrame[FRAMES];
            for (int n = 0; n < FRAMES; n++) {
                if (n > 0) {
                    body.Step(held: given(n: n - 1 - late), time: TIME);
                }
                frames[n] = new PlayFrame(number: n + 1, time: TIME, x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed_across: body.SpeedAcross, speed_up: body.SpeedUp, speed_ahead: body.SpeedAhead, grounded: body.Grounded, given: given(n: n));
            }
            return frames;
        }

        // The buttons of a frame of the made run.
        static WalkButtons given(int n) {
            if (n < 0) {
                return WalkButtons.None;
            }
            if (n >= 130) {
                return WalkButtons.None;
            }
            WalkButtons held = WalkButtons.Up | WalkButtons.Run;
            if (n >= 110 && n < 125) {
                held |= WalkButtons.Right;
            }
            return n >= 30 && n < 45 ? held | WalkButtons.Jump : held;
        }
    }
}
