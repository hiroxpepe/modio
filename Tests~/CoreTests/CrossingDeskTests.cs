// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The desk check of crossing (modio TASK-043): one NPC gets to Home in
    /// the three levels of stemic, seeing only the ground ahead. A PoC: it is
    /// only as good as the numbers of a jump. See docs/modio_spec.md 5.7.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CrossingDeskTests {

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most game time a run may take, in frames (60 seconds).</summary>
        const int FRAMES_MOST = 7200;

        /// <summary>The frames between two steps of the deed.</summary>
        const int STEP_FRAMES = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Runs the NPC over a level, and says how it ended.</summary>
        static string run(int number, out bool home_met, out int climbs) {
            DeskLevel level = DeskLevel.Of(number: number);
            var world = new DeskWorld(level: level);
            var deed = new CrossingDeed();
            CrossingMotion motion = CrossingMotion.Idle;
            CrossingMotion ground_motion = CrossingMotion.Idle;
            float want = 0f;
            int jumps = 0;
            int stops = 0;
            for (int frame = 0; frame < FRAMES_MOST; frame++) {
                if (frame % STEP_FRAMES == 0) {
                    float home_way = Crossing.WayOf(x: level.HomeX - world.X, z: level.HomeZ - world.Z);
                    Ahead facing = world.Look(way: world.Heading);
                    // Facing Home, the ground ahead on the line to Home is the same: it is not looked at again, to keep the run quick.
                    Ahead to_home = System.Math.Abs(Crossing.Turned(degrees: home_way - world.Heading)) < 0.5f ? facing : world.Look(way: home_way);
                    CrossingStep step = deed.Step(x: world.X, z: world.Z, heading: world.Heading, y: world.Y, ahead_speed: world.AheadSpeed, home_x: level.HomeX, home_z: level.HomeZ, on_ground: world.OnGround, home_met: world.HomeMet, facing: facing, to_home: to_home);
                    if (step.Done) {
                        home_met = true;
                        climbs = world.Climbs;
                        return level.Name + " met Home at frame " + frame + ", jumps " + jumps + ", stops " + stops + ", climbs " + climbs;
                    }
                    want = world.Heading + step.Turn;
                    if (step.Motion == CrossingMotion.Keep) {
                        motion = ground_motion;
                    } else {
                        motion = step.Motion;
                        if (world.OnGround && step.Motion != CrossingMotion.Jump) {
                            ground_motion = step.Motion;
                        }
                        jumps += step.Motion == CrossingMotion.Jump ? 1 : 0;
                        stops += step.Motion == CrossingMotion.Stop ? 1 : 0;
                    }
                }
                world.Frame(motion: motion, want: want);
                if (world.TakenAway) {
                    home_met = false;
                    climbs = world.Climbs;
                    return level.Name + " taken away at frame " + frame + ", last at x " + world.X.ToString("F2") + " z " + world.Z.ToString("F2");
                }
            }
            climbs = world.Climbs;
            home_met = false;
            return level.Name + " ran out of time, at x " + world.X.ToString("F2") + " y " + world.Y.ToString("F2") + " z " + world.Z.ToString("F2") + ", jumps " + jumps + ", stops " + stops;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [Test]
        public void Level1_TheNpcMeetsHome() {
            string said = run(number: 1, out bool home_met, out int climbs);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
        }

        [Test]
        public void Level2_TheNpcMeetsHome() {
            string said = run(number: 2, out bool home_met, out int climbs);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
            Assert.That(climbs, Is.GreaterThanOrEqualTo(1), said);
        }

        [Test]
        public void Level3_TheNpcMeetsHome() {
            string said = run(number: 3, out bool home_met, out int climbs);
            TestContext.Out.WriteLine(said);
            Assert.That(home_met, Is.True, said);
        }
    }
}
