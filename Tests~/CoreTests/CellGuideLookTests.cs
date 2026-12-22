// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide looks around before it ends, when no edge is in view (TASK-077, §11.7.6).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CellGuideLookTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor of 2 by 2 cells with every cell round it seen: there is no edge to go to.
        static CellMap noEdgeMap() {
            var map = new CellMap(-32, 32, -16, 16, -16, 80);
            map.Learn(box: new float[] { 1f, -1f, 1f, 2f, 1f, 2f });
            for (int i = -3; i <= 4; i++) {
                for (int j = -3; j <= 4; j++) {
                    map.MarkSeen(i: i, k: 0, j: j);
                }
            }
            return map;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_WithNoEdgeInView_TurnsTheBodyAndGivesTheReason() {
            var guide = new CellGuide(map: noEdgeMap());
            WalkButtons held = guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(held, Is.EqualTo(WalkButtons.Right));
            Assert.That(guide.Note, Does.Contain("no_edge_in_view"));
            Assert.That(guide.Ended, Is.False);
        }

        [Test]
        public void Next_HomeNotKnown_AsksToTurnUntilItFacesOneThirtyFiveDegreesAndThenWaits() {
            var guide = new CellGuide(map: noEdgeMap());
            WalkButtons at_start = guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            WalkButtons not_yet = at_start;
            for (int frame = 1; frame < 50; frame++) {
                not_yet = guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            WalkButtons facing = not_yet;
            for (int frame = 50; frame < 100; frame++) {
                facing = guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 135f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                Assert.That(guide.Ended, Is.False, "frame " + frame);
            }
            Assert.That(at_start, Is.EqualTo(WalkButtons.Right).Or.EqualTo(WalkButtons.Left));
            Assert.That(not_yet, Is.EqualTo(at_start), "it stopped asking before it faced the way");
            Assert.That(facing, Is.EqualTo(WalkButtons.None));
        }

        [Test]
        public void Next_HomeSeenAndNoWayKnown_EndsOnlyAfterTheTurn() {
            var guide = new CellGuide(map: noEdgeMap());
            guide.SeeHome(home_x: 0f, home_z: 28.75f);
            for (int frame = 0; frame < 100; frame++) {
                guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            Assert.That(guide.Ended, Is.False, "it ended before it faced the way it asked for");
            for (int frame = 100; frame < 300 && !guide.Ended; frame++) {
                guide.Next(x: 0.5f, y: CellGuide.FEET, z: 0.5f, heading: 135f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
            }
            Assert.That(guide.Ended, Is.True);
        }
    }
}
