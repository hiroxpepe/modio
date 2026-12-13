// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The factor of the felt cost (docs/route_points_spec.md 5, rules A and B).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class FeltCostTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Factor_IsOneAtTheMiddleAndUnder([Values(-1f, 0f, 0.3f, 0.5f)] float door) {
            Assert.That(FeltCost.Factor(door: door), Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void Factor_RisesInAStraightLineToTheTop() {
            Assert.That(FeltCost.Factor(door: 0.75f), Is.EqualTo(1.5).Within(1e-9));
            Assert.That(FeltCost.Factor(door: 1f), Is.EqualTo(1.0 + FeltCost.MOST_RISE).Within(1e-9));
            Assert.That(FeltCost.MOST_RISE, Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void Factor_NeverGoesUnderOneOrPastTheEnd([Values(-5f, 0f, 0.6f, 0.9f, 1f, 1.7f, float.NaN, float.PositiveInfinity)] float door) {
            double factor = FeltCost.Factor(door: door);
            Assert.That(factor, Is.GreaterThanOrEqualTo(1.0));
            Assert.That(factor, Is.LessThanOrEqualTo(1.0 + FeltCost.MOST_RISE));
        }

        [Test]
        public void Of_RaisesAJumpAndADropByFearOnly() {
            var doors = new RouteDoors(fear: 1f, fatigue: 0.5f);
            Assert.That(FeltCost.Of(move: CellMove.Jump, doors: doors), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Drop, doors: doors), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Climb, doors: doors), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Run, doors: doors), Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void Of_RaisesAClimbByFatigueOnly() {
            var doors = new RouteDoors(fear: 0.5f, fatigue: 1f);
            Assert.That(FeltCost.Of(move: CellMove.Climb, doors: doors), Is.EqualTo(2.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Jump, doors: doors), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Drop, doors: doors), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(FeltCost.Of(move: CellMove.Run, doors: doors), Is.EqualTo(1.0).Within(1e-9));
        }

        [Test]
        public void Of_IsOneForEveryMoveAtTheMiddle([Values(CellMove.Run, CellMove.Climb, CellMove.Drop, CellMove.Jump)] CellMove move) {
            Assert.That(FeltCost.Of(move: move, doors: RouteDoors.Middle), Is.EqualTo(1.0).Within(1e-9));
        }
    }
}
