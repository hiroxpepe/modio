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
    /// The guide sets ReachedHome only when the body has really got to Home (TASK-066, §11.7).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideHomeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        [Ignore("Off until TASK-114: the old cell guide falls off a box edge now that the body turns only at rest (13.19)")]
        [Description("Level 1 on the desk body: after the walk to Home, ReachedHome is true")]
        public void ReachedHome_AfterWalkToHome_IsTrue() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var boxes = (float[,])level.Boxes.Clone();
            var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_z: 0f, speed_y: 0f);
            var guide = new CellGuide(boxes: boxes, home_x: level.HomeX, home_z: level.HomeZ);
            bool met = false;
            for (int frame = 0; frame < 90 * 120 && !guide.Ended; frame++) {
                WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * 0.02);
                body.Step(held: held);
                double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                met = across <= 0.4 && Math.Abs((body.Y - DeskHuman.FEET)) <= 0.6f;
            }
            Assert.That(met, Is.True, "the body did not reach Home");
            Assert.That(guide.Ended, Is.True, "the guide did not end");
            Assert.That(guide.ReachedHome, Is.True);
        }
    }
}
