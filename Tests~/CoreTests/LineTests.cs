// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The line of no (docs/route_points_spec.md 5, rules E and B).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LineTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("The line of each give: 0.8, 0.9 and then 1, and 1 for any give past the last")]
        public void Limit_IsTheLineOfEachGive() {
            Assert.That(Line.Limit(give: -1), Is.EqualTo(0.8f));
            Assert.That(Line.Limit(give: 0), Is.EqualTo(0.8f));
            Assert.That(Line.Limit(give: 1), Is.EqualTo(0.9f));
            Assert.That(Line.Limit(give: 2), Is.EqualTo(1f));
            Assert.That(Line.Limit(give: 3), Is.EqualTo(1f));
            Assert.That(Line.Limit(give: 100), Is.EqualTo(1f));
        }

        [Test, Description("A run is let in at every door and every give")]
        public void Lets_ARunIsAlwaysLetIn() {
            foreach (float door in new[] { 0f, 1f }) {
                for (int give = 0; give <= 2; give++) {
                    Assert.That(Line.Lets(move: CellMove.Run, doors: new RouteDoors(fear: door, fatigue: door), give: give), Is.True, $"door {door} give {give}");
                }
            }
        }

        [Test, Description("A jump and a drop follow the fear only: 0.8 is let in and 0.81 is put out")]
        public void Lets_AJumpAndADropFollowFearOnly() {
            foreach (CellMove move in new[] { CellMove.Jump, CellMove.Drop }) {
                Assert.That(Line.Lets(move: move, doors: new RouteDoors(fear: 0.8f, fatigue: 0.5f), give: 0), Is.True, move.ToString());
                Assert.That(Line.Lets(move: move, doors: new RouteDoors(fear: 0.81f, fatigue: 0.5f), give: 0), Is.False, move.ToString());
                Assert.That(Line.Lets(move: move, doors: new RouteDoors(fear: 0.5f, fatigue: 1f), give: 0), Is.True, move.ToString());
            }
        }

        [Test, Description("A climb follows the fatigue only: 0.8 is let in and 0.81 is put out")]
        public void Lets_AClimbFollowsFatigueOnly() {
            Assert.That(Line.Lets(move: CellMove.Climb, doors: new RouteDoors(fear: 0.5f, fatigue: 0.8f), give: 0), Is.True);
            Assert.That(Line.Lets(move: CellMove.Climb, doors: new RouteDoors(fear: 0.5f, fatigue: 0.81f), give: 0), Is.False);
            Assert.That(Line.Lets(move: CellMove.Climb, doors: new RouteDoors(fear: 1f, fatigue: 0.5f), give: 0), Is.True);
        }

        [Test, Description("Each give moves the line back: a fear of 0.9 is let in at give 1, and a fear of 1 at give 2")]
        public void Lets_EachGiveMovesTheLine() {
            Assert.That(Line.Lets(move: CellMove.Jump, doors: new RouteDoors(fear: 0.9f, fatigue: 0.5f), give: 0), Is.False);
            Assert.That(Line.Lets(move: CellMove.Jump, doors: new RouteDoors(fear: 0.9f, fatigue: 0.5f), give: 1), Is.True);
            Assert.That(Line.Lets(move: CellMove.Jump, doors: new RouteDoors(fear: 1f, fatigue: 0.5f), give: 1), Is.False);
            Assert.That(Line.Lets(move: CellMove.Jump, doors: new RouteDoors(fear: 1f, fatigue: 0.5f), give: 2), Is.True);
        }

        [Test, Description("At the last give, and past it, every move is let in, even with both doors at the top")]
        public void Lets_AtTheLastGiveEveryMoveIsLetIn() {
            foreach (int give in new[] { 2, 5 }) {
                foreach (CellMove move in new[] { CellMove.Run, CellMove.Climb, CellMove.Drop, CellMove.Jump }) {
                    Assert.That(Line.Lets(move: move, doors: new RouteDoors(fear: 1f, fatigue: 1f), give: give), Is.True, $"{move} give {give}");
                }
            }
        }

        [Test, Description("A door that is not a number lets the move in")]
        public void Lets_ADoorThatIsNotANumberLetsTheMoveIn() {
            var doors = new RouteDoors(fear: float.NaN, fatigue: float.NaN);
            foreach (CellMove move in new[] { CellMove.Run, CellMove.Climb, CellMove.Drop, CellMove.Jump }) {
                Assert.That(Line.Lets(move: move, doors: doors, give: 0), Is.True, move.ToString());
            }
        }
    }
}
