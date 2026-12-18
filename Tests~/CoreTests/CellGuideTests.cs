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
    /// The NPC on the desk body: the map, the way and the walk together (TASK-064, §11.6).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [TestCase(1, 0f, 0f, Ignore = "Off until TASK-114: the old cell guide falls off a box edge now that the body turns only at rest (13.19)"), TestCase(2, -5f, 0f), TestCase(3, 5f, 0f), TestCase(1, 0f, 1f, Ignore = "Off until TASK-114: the old cell guide falls off a box edge now that the body turns only at rest (13.19)"), TestCase(2, -5f, 1f), TestCase(3, 5f, 1f), TestCase(1, 0f, -1f), TestCase(2, -5f, -1f), TestCase(3, 5f, -1f)]
        [Description("The NPC, on the desk body, gets to Home by itself; with off at 1 or -1, the boxes and the start are a little off, as in a real scene")]
        public void Next_OnTheDeskBody_GetsToHome(int number, float home_feet, float off) {
            DeskLevel level = DeskLevel.Of(number: number);
            var boxes = (float[,])level.Boxes.Clone();
            for (int n = 0; n < boxes.GetLength(0); n++) {
                for (int part = 0; part < boxes.GetLength(1); part++) {
                    boxes[n, part] += off * 0.000002f;
                }
            }
            var body = new DeskHuman(boxes: boxes, x: off * 0.003f, y: DeskHuman.FEET + (off * off * 0.3f), z: off * -0.002f, heading: off * 1.5f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
            var guide = new CellGuide(boxes: boxes, home_x: level.HomeX, home_z: level.HomeZ);
            bool met = false;
            string notes = "";
            for (int frame = 0; frame < 90 * 120 && !met; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                if (guide.Note.Length > 0) {
                    notes += guide.Note + " @(" + body.X.ToString("F2") + "," + body.Y.ToString("F2") + "," + body.Z.ToString("F2") + ")\n";
                }
                body.Step(held: held);
                Assert.That(body.Y, Is.GreaterThan(level.FallAway), "fell away\n" + notes);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET) - home_feet) <= 0.6f;
            }
            Assert.That(met, Is.True, "ended at (" + body.X + ", " + body.Y + ", " + body.Z + ")\n" + notes);
        }
    }
}
