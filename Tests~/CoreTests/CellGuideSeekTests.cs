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
    /// The guide, with only what the eye has seen, gets to Home in the three levels, with no turn of
    /// the body to look round (TASK-077).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideSeekTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The reach of the eye in these runs. The real body looks 30 m (checked on the PC). At 16 m the body walks off an edge it has not seen in the third level; at 20 m and more it does not.</summary>
        const float REACH = 20f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        [Description("The map starts empty; each frame the eye gives it the boxes in reach and marks the cells in sight; Home is known only when seen")]
        public void Next_KnowingOnlyWhatItSaw_GetsToHome(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            var boxes = (float[,])level.Boxes.Clone();
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            var eye = new CellEye(map: map, world: boxes);
            var guide = new CellGuide(map: map);
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            bool met = false;
            bool behind_seen = false;
            bool looked = false;
            string notes = "";
            for (int frame = 0; frame < 90 * 120 && !met; frame++) {
                eye.Look(eye_x: body.X, eye_y: body.Y + 1.6f, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: 90f, half_pitch: 45f);
                if (!looked) {
                    looked = true;
                    behind_seen = map.IsSeen(0, 0, -3);
                }
                if (!guide.HomeKnown && eye.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                    guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                }
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.Note.Length > 0) {
                    notes += guide.Note + " @(" + body.X.ToString("F2") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F2") + ")\n";
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "fell away\n" + notes);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET) - home_feet) <= 0.6f;
            }
            Assert.That(behind_seen, Is.False, "a cell behind the body was marked as seen at the first look");
            Assert.That(met, Is.True, "ended at (" + body.X + ", " + body.Y + ", " + body.Z + ") learned=" + eye.BoxCount + "\n" + notes);
        }
    }
}
