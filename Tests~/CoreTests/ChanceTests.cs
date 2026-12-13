// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The seed and the number of the chance (docs/route_points_spec.md 5, rule D; TASK-085).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ChanceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("The seed is never 0, since 0 is the mark of no chance")]
        public void SeedOf_NeverGivesZero() {
            foreach (long ticks in new[] { 0L, -1L, 0x100000001L, long.MinValue, long.MaxValue }) {
                Assert.That(Chance.SeedOf(ticks: ticks), Is.Not.EqualTo(0u), $"ticks {ticks}");
            }
            Assert.That(Chance.SeedOf(ticks: 5L), Is.EqualTo(5u));
            Assert.That(Chance.SeedOf(ticks: 0x100000001L), Is.EqualTo(1u));
            Assert.That(Chance.SeedOf(ticks: 0L), Is.EqualTo(1u));
        }

        [Test, Description("The number is from 0 up to but not including 1")]
        public void Unit_IsFromZeroToBelowOne() {
            foreach (uint seed in new[] { 1u, 7u, uint.MaxValue }) {
                for (int cell = 0; cell < 100; cell++) {
                    for (int step = 0; step < 64; step++) {
                        double unit = Chance.Unit(seed: seed, cell: cell, step: step);
                        Assert.That(unit, Is.GreaterThanOrEqualTo(0.0).And.LessThan(1.0), $"seed {seed} cell {cell} step {step}");
                    }
                }
            }
        }

        [Test, Description("The same inputs give the same number")]
        public void Unit_GivesTheSameNumberForTheSameInputs() {
            Assert.That(Chance.Unit(seed: 12345u, cell: 17, step: 5), Is.EqualTo(Chance.Unit(seed: 12345u, cell: 17, step: 5)));
        }

        [Test, Description("Another seed gives another number for nearly every cell")]
        public void Unit_ChangesWithTheSeed() {
            int different = 0;
            for (int cell = 0; cell < 100; cell++) {
                if (Chance.Unit(seed: 1u, cell: cell, step: 0) != Chance.Unit(seed: 2u, cell: cell, step: 0)) {
                    different++;
                }
            }
            Assert.That(different, Is.GreaterThanOrEqualTo(95));
        }

        [Test, Description("The steps of one cell give nearly all different numbers")]
        public void Unit_ChangesWithTheStep() {
            var seen = new HashSet<double>();
            for (int step = 0; step < 64; step++) {
                seen.Add(Chance.Unit(seed: 7u, cell: 3, step: step));
            }
            Assert.That(seen.Count, Is.GreaterThanOrEqualTo(60));
        }

        [Test, Description("The numbers are not bent to one side: the mean is from 0.4 to 0.6")]
        public void Unit_IsNotBentToOneSide() {
            double sum = 0.0;
            for (int cell = 0; cell < 1000; cell++) {
                sum += Chance.Unit(seed: 7u, cell: cell, step: 0);
            }
            Assert.That(sum / 1000.0, Is.GreaterThan(0.4).And.LessThan(0.6));
        }
    }
}
