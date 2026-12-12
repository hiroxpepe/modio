// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The flight of a jump, from how long b is held (TASK-061, §11.5). The data is the 10 jumps of
    /// the master in Level_1 to Level_3 (the trace of 2026-12-12): each was b, y and up.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class JumpFlightTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>Each row: the hold of b, how far the feet went up, where they came down (over the start), the time in the air (-1: the body took hold of a face).</summary>
        static readonly float[,] MASTER = {
            { 0.35f, 1.61f, 0f, -1f },
            { 0.41f, 1.70f, -0.01f, 1.07f },
            { 0.27f, 1.49f, 0f, -1f },
            { 0.17f, 1.13f, -2.25f, 1.11f },
            { 0.13f, 0.98f, 0f, -1f },
            { 0.13f, 1.06f, 0f, -1f },
            { 0.31f, 1.42f, 0.51f, 0.86f },
            { 0.35f, 1.61f, 1.01f, 0.83f },
            { 0.44f, 1.74f, 1.25f, 0.85f },
            { 0.50f, 1.77f, 1.24f, 0.96f },
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The play of the master

        [Test, Description("How far the feet go up, for each of the 10 jumps of the master")]
        public void Peak_ForTheJumpsOfTheMaster_IsWhatTheBodyDid() {
            for (int n = 0; n < MASTER.GetLength(0); n++) {
                Assert.That(JumpFlight.Peak(hold: MASTER[n, 0]), Is.EqualTo(MASTER[n, 1]).Within(0.15f), "jump " + (n + 1));
            }
        }

        [Test, Description("The time in the air, for the 6 jumps of the master with no hold of a face")]
        public void AirTime_ForTheJumpsOfTheMaster_IsWhatTheBodyDid() {
            int checked_rows = 0;
            for (int n = 0; n < MASTER.GetLength(0); n++) {
                if (MASTER[n, 3] < 0f) {
                    continue;
                }
                Assert.That(JumpFlight.AirTime(hold: MASTER[n, 0], rise: MASTER[n, 2]), Is.EqualTo(MASTER[n, 3]).Within(0.1f), "jump " + (n + 1));
                checked_rows++;
            }
            Assert.That(checked_rows, Is.EqualTo(6));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The ends

        [Test, Description("A jump with no hold does not get up 1 m")]
        public void AirTime_OverThePeak_IsNotThere() {
            Assert.That(JumpFlight.AirTime(hold: 0f, rise: 1f), Is.EqualTo(-1f));
        }

        [Test, Description("The hold worked out from a time in the air is the hold that gave it")]
        public void HoldFor_GivesBackTheHold() {
            foreach (float hold in new[] { 0.1f, 0.3f, 0.5f }) {
                foreach (float rise in new[] { -2f, 0f, 0.5f }) {
                    float air_time = JumpFlight.AirTime(hold: hold, rise: rise);
                    Assert.That(JumpFlight.HoldFor(air_time: air_time, rise: rise), Is.EqualTo(hold).Within(0.005f), "hold " + hold + " rise " + rise);
                }
            }
        }

        [Test, Description("With b let go now, the flight goes on for the lag, then the body comes down from there")]
        public void TimeLeft_WithACut_IsTheLagAndTheFall() {
            float want = 0.05f + (float)System.Math.Sqrt(2 * 0.1377 / 9.81);
            Assert.That(JumpFlight.TimeLeft(speed_up: 3f, over: 0f, cut: true), Is.EqualTo(want).Within(0.005f));
        }

        [Test, Description("With no cut, the time left is the whole flight; under the height and going down, it is 0")]
        public void TimeLeft_WithNoCut_IsTheWholeFlight() {
            Assert.That(JumpFlight.TimeLeft(speed_up: 3f, over: 0f, cut: false), Is.EqualTo(2f * 3f / 9.81f).Within(0.005f));
            Assert.That(JumpFlight.TimeLeft(speed_up: -1f, over: -0.5f, cut: false), Is.EqualTo(0f));
        }

        [Test, Description("A time out of reach gives the nearest end; a rise out of reach gives -1")]
        public void HoldFor_OutOfReach_GivesTheNearestEnd() {
            Assert.That(JumpFlight.HoldFor(air_time: 0f, rise: 0f), Is.EqualTo(0f));
            Assert.That(JumpFlight.HoldFor(air_time: 9f, rise: 0f), Is.EqualTo(JumpFlight.FULL_HOLD));
            Assert.That(JumpFlight.HoldFor(air_time: 1f, rise: 2f), Is.EqualTo(-1f));
        }
    }
}
