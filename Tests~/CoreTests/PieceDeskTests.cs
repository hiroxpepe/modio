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
    /// The desk check of the crossing by pieces (modio TASK-054): one NPC of
    /// PieceCrossing, with a round body, touch, a RayBox and an eye, gets to
    /// Home in the three levels of stemic. See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PieceDeskTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most game time a run may take, in frames (60 seconds).</summary>
        const int FRAMES_MOST = 7200;

        /// <summary>The frames between two looks of the eye.</summary>
        const int LOOK_FRAMES = 12;

        /// <summary>The frames between two steps.</summary>
        const int STEP_FRAMES = 4;

        /// <summary>The most time the body may stand still, in frames (3 seconds).</summary>
        const int STILL_FRAMES = 360;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Runs the NPC from a place, and says how it ended.</summary>
        static string run(DeskLevel level, PieceDesk desk, out bool home_met, out int still_most) {
            var map = new PieceMap();
            var crossing = new PieceCrossing();
            var buffer = new RawHit[32];
            CrossingMotion motion = CrossingMotion.Idle;
            CrossingMotion ground_motion = CrossingMotion.Idle;
            float want = desk.Heading;
            float still_x = desk.X;
            float still_y = desk.Y;
            float still_z = desk.Z;
            int still_from = 0;
            still_most = 0;
            for (int frame = 0; frame < FRAMES_MOST; frame++) {
                if (frame % STEP_FRAMES == 0) {
                    if (frame % LOOK_FRAMES == 0) {
                        desk.Look(map: map, buffer: buffer);
                    }
                    CrossingStep step = crossing.Step(x: desk.X, z: desk.Z, y: desk.Y, heading: desk.Heading, ahead_speed: desk.AheadSpeed, body_radius: PieceDesk.RADIUS, touch: desk.Touch, map: map, home_x: level.HomeX, home_y: desk.HomeY, home_z: level.HomeZ, home_met: desk.HomeMet, home_seen: frame % LOOK_FRAMES == 0 && desk.HomeSeen, time: frame * PieceDesk.FRAME, fall_away: level.FallAway);
                    if (step.Done) {
                        home_met = true;
                        return level.Name + " met Home at frame " + frame + ", climbs " + desk.Climbs + ", still most " + still_most;
                    }
                    want = desk.Heading + step.Turn;
                    if (step.Motion == CrossingMotion.Keep) {
                        motion = ground_motion;
                    } else {
                        motion = step.Motion;
                        if (desk.OnGround && step.Motion != CrossingMotion.Jump && step.Motion != CrossingMotion.CutJump) {
                            ground_motion = step.Motion;
                        }
                    }
                }
                desk.Frame(motion: motion, want: want);
                float moved = Math.Abs(desk.X - still_x) + Math.Abs(desk.Y - still_y) + Math.Abs(desk.Z - still_z);
                if (moved > 0.01f) {
                    still_x = desk.X;
                    still_y = desk.Y;
                    still_z = desk.Z;
                    still_from = frame;
                }
                still_most = Math.Max(still_most, frame - still_from);
                if (desk.TakenAway) {
                    home_met = false;
                    return level.Name + " taken away at frame " + frame + ", last at x " + desk.X.ToString("F2") + " z " + desk.Z.ToString("F2");
                }
            }
            home_met = false;
            return level.Name + " ran out of time, at x " + desk.X.ToString("F2") + " y " + desk.Y.ToString("F2") + " z " + desk.Z.ToString("F2") + ", climbs " + desk.Climbs + ", still most " + still_most;
        }

        /// <summary>Runs a level from its start, and checks it meets Home with no long stand.</summary>
        static void meetsHome(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            string said = run(level: level, desk: new PieceDesk(level: level), out bool home_met, out int still_most);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
            Assert.That(still_most, Is.LessThanOrEqualTo(STILL_FRAMES), said);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [Test]
        public void Level1_TheNpcMeetsHome() {
            meetsHome(number: 1);
        }

        [Test]
        public void Level2_TheNpcMeetsHome() {
            meetsHome(number: 2);
        }

        [Test]
        public void Level3_TheNpcMeetsHome() {
            meetsHome(number: 3);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The places where the real runs stood still

        [Test]
        public void Level2_FromTheFaceOfTheBlock_MeetsHome() {
            DeskLevel level = DeskLevel.Of(number: 2);
            var desk = new PieceDesk(level: level, x: -0.25f, z: 24.05f, heading: 0f);
            string said = run(level: level, desk: desk, out bool home_met, out int still_most);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
            Assert.That(still_most, Is.LessThanOrEqualTo(STILL_FRAMES), said);
        }

        [Test]
        public void Level2_FromTheSideOfTheTopOnTheLeft_MeetsHome() {
            DeskLevel level = DeskLevel.Of(number: 2);
            var desk = new PieceDesk(level: level, x: -1.96f, z: 20.82f, heading: 14f);
            string said = run(level: level, desk: desk, out bool home_met, out int still_most);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
            Assert.That(still_most, Is.LessThanOrEqualTo(STILL_FRAMES), said);
        }
    }
}
