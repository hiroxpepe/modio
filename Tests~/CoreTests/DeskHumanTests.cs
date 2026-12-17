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
    /// The body on the desk, checked against the play of the master (TASK-062, §11.5): jump by jump,
    /// from where the body of the master was, with the same buttons at the same times.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class DeskHumanTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>The 10 jumps of the master, from the trace of 2026-12-12 (germio TASK-110).</summary>
        static readonly MasterJump[] MASTER = {
            new MasterJump(level: 1, start: new[] { 0f, 0.055f, 7.782f, 0f, 0f, 0f, 4.781f },
                times: new[] { 0f, 0.007f, 0.366f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 1.125f, 0f, -0.215f, 13.042f }),
            new MasterJump(level: 1, start: new[] { 0f, 0.055f, 17.041f, 0f, 0f, 0f, 3.906f },
                times: new[] { 0f, 0.009f, 0.425f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 1.075f, 0f, 0.054f, 21.187f }),
            new MasterJump(level: 2, start: new[] { 0.003f, 0.055f, 6.731f, 0f, 0f, 0f, 3.163f },
                times: new[] { 0f, 0.006f, 0.288f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 1.029f, 0.003f, -0.214f, 11.675f }),
            new MasterJump(level: 2, start: new[] { 0.003f, -0.195f, 11.906f, 0f, 0f, -0.002f, 3.13f },
                times: new[] { 0f, 0.009f, 0.183f, 0.45f, 0.976f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run, WalkButtons.Run, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 1.117f, 0.003f, -2.446f, 17.33f }),
            new MasterJump(level: 2, start: new[] { 0.003f, -2.445f, 17.594f, 0f, 0f, 0f, 4.929f },
                times: new[] { 0f, 0.008f, 0.142f, 0.317f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run, WalkButtons.Run },
                end: new[] { 0.892f, 0.003f, -3.464f, 21.932f }),
            new MasterJump(level: 2, start: new[] { 0.003f, -3.445f, 22.246f, 0f, 0f, 0f, 4.811f },
                times: new[] { 0f, 0.008f, 0.142f, 0.258f, 0.809f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run, WalkButtons.Run, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 1f, 0.003f, -4.957f, 26.961f }),
            new MasterJump(level: 3, start: new[] { -0.952f, 1.051f, 3.074f, 324.952f, -2.56f, -0.196f, 3.65f },
                times: new[] { 0f, 0.009f, 0.325f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 0.866f, -3.174f, 1.554f, 6.242f }),
            new MasterJump(level: 3, start: new[] { -4.425f, 1.555f, 11.091f, 2.957f, 0.206f, 0f, 3.982f },
                times: new[] { 0f, 0.009f, 0.367f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 0.842f, -4.254f, 2.555f, 14.392f }),
            new MasterJump(level: 3, start: new[] { -4.164f, 2.555f, 16.134f, 2.957f, 0.238f, 0f, 4.604f },
                times: new[] { 0f, 0.008f, 0.458f, 0.592f, 0.675f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run, WalkButtons.Run, WalkButtons.Up | WalkButtons.Run },
                end: new[] { 0.858f, -3.961f, 3.809f, 20.065f }),
            new MasterJump(level: 3, start: new[] { -3.939f, 3.805f, 20.485f, 2.957f, 0.242f, 0f, 4.687f },
                times: new[] { 0f, 0.009f, 0.517f, 0.609f, 0.734f },
                held: new[] { WalkButtons.Up | WalkButtons.Run, WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump, WalkButtons.Up | WalkButtons.Run, WalkButtons.Run, WalkButtons.Right | WalkButtons.Run },
                end: new[] { 0.967f, -3.711f, 5.049f, 24.908f }),
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The play of the master

        [Test, Description("From rest, a run of 0.75 seconds goes as far as the run of the master")]
        public void Step_RunFromRest_GoesAsFarAsTheMaster() {
            var body = new DeskHuman(boxes: DeskLevel.Of(number: 1).Boxes, x: 0f, y: 0.055f, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            for (int frame = 0; frame < 90; frame++) {
                body.Step(held: WalkButtons.Up | WalkButtons.Run);
            }
            Assert.That(body.Z, Is.EqualTo(3.01f).Within(0.25f));
        }

        [Test, Description("Each jump of the master, given to the desk body, comes down where the master did")]
        public void Step_TheJumpsOfTheMaster_ComeDownWhereTheMasterDid() {
            for (int n = 0; n < MASTER.Length; n++) {
                MasterJump jump = MASTER[n];
                float[] start = jump.Start;
                var body = new DeskHuman(boxes: DeskLevel.Of(number: jump.Level).Boxes, x: start[0], y: start[1], z: start[2], heading: start[3], speed_x: start[4], speed_y: start[5], speed_z: start[6]);
                int frames = (int)Math.Round(jump.End[0] * 120f);
                for (int frame = 0; frame < frames; frame++) {
                    float time = frame / 120f;
                    WalkButtons held = WalkButtons.None;
                    for (int at = 0; at < jump.Times.Length; at++) {
                        if (jump.Times[at] <= time) {
                            held = jump.Held[at];
                        }
                    }
                    body.Step(held: held);
                }
                double across = Math.Sqrt(Math.Pow(body.X - jump.End[1], 2) + Math.Pow(body.Z - jump.End[3], 2));
                Assert.That(across, Is.LessThanOrEqualTo(0.5), "jump " + (n + 1) + " ends at (" + body.X + ", " + body.Y + ", " + body.Z + ")");
                Assert.That(body.Y, Is.EqualTo(jump.End[2]).Within(0.25f), "jump " + (n + 1) + " ends at (" + body.X + ", " + body.Y + ", " + body.Z + ")");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The moves

        [Test, Description("A run into the face of a block, from 1.1 away, climbs it")]
        public void Step_RunIntoABlock_ClimbsIt() {
            var body = new DeskHuman(boxes: DeskLevel.Of(number: 2).Boxes, x: -0.5f, y: 0.055f, z: 0.9f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            bool up = false;
            for (int frame = 0; frame < 360; frame++) {
                body.Step(held: WalkButtons.Up | WalkButtons.Run);
                if (Math.Abs(body.Y - 1.055f) <= 0.06f && body.Z >= 2f) {
                    up = true;
                }
            }
            Assert.That(up, Is.True, "ends at (" + body.X + ", " + body.Y + ", " + body.Z + ")");
        }

        [Test, Description("With up let go on the ground, the body stops at once")]
        public void Step_UpLetGo_StopsAtOnce() {
            var body = new DeskHuman(boxes: DeskLevel.Of(number: 1).Boxes, x: 0f, y: 0.055f, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            for (int frame = 0; frame < 60; frame++) {
                body.Step(held: WalkButtons.Up | WalkButtons.Run);
            }
            for (int frame = 0; frame < 12; frame++) {
                body.Step(held: WalkButtons.None);
            }
            Assert.That(body.Speed, Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Classes

        /// <summary>One jump of the master: where it started, the buttons by time, and where it ended.</summary>
        sealed class MasterJump {
            public MasterJump(int level, float[] start, float[] times, WalkButtons[] held, float[] end) {
                Level = level;
                Start = start;
                Times = times;
                Held = held;
                End = end;
            }

            /// <summary>The level.</summary>
            public int Level { get; }

            /// <summary>x, y, z, the way in degrees, and the speed (x, y, z), one frame before b.</summary>
            public float[] Start { get; }

            /// <summary>The time of each change of the buttons, from the start.</summary>
            public float[] Times { get; }

            /// <summary>The buttons held from each of those times.</summary>
            public WalkButtons[] Held { get; }

            /// <summary>The time the body came to the ground, and where it was then (x, y, z).</summary>
            public float[] End { get; }
        }
    }
}
