// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A new run begins with its own seed, and the doors are carried from run to run (TASK-086, rules C and D).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SharedMindBeginTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [SetUp]
        public void Reset_BeforeEachTest() {
            SharedMind.Reset();
        }

        [TearDown]
        public void Reset_AfterEachTest() {
            SharedMind.Reset();
        }

        [Test, Description("The first time, the mind starts at the pair of the seed, and its seed is the seed of the ticks")]
        public void Begin_TheFirstTime_StartsAtThePairOfTheSeed() {
            StubMind first = SharedMind.Begin(clock: 5);
            Assert.That(first.Seed, Is.EqualTo(5u));
            Assert.That(first.Fear, Is.EqualTo(0.9f).Within(NEAR));
            Assert.That(first.Fatigue, Is.EqualTo(0.4f).Within(NEAR));
            SharedMind.Reset();
            StubMind second = SharedMind.Begin(clock: 4);
            Assert.That(second.Fear, Is.EqualTo(0.3f).Within(NEAR));
            Assert.That(second.Fatigue, Is.EqualTo(0.6f).Within(NEAR));
        }

        [Test, Description("The second time, it is the same mind with the same doors and a new seed (rule C)")]
        public void Begin_TheSecondTime_CarriesTheDoors() {
            StubMind first = SharedMind.Begin(clock: 4);
            first.Fall();
            StubMind second = SharedMind.Begin(clock: 7);
            Assert.That(second, Is.SameAs(first));
            Assert.That(second.Fear, Is.EqualTo(0.5f).Within(NEAR));
            Assert.That(second.Seed, Is.EqualTo(7u));
        }

        [Test, Description("Each call gives the seed of its own clock")]
        public void Begin_GivesANewSeedEachTime() {
            Assert.That(SharedMind.Begin(clock: 5).Seed, Is.EqualTo(5u));
            Assert.That(SharedMind.Begin(clock: 9).Seed, Is.EqualTo(9u));
        }

        [Test, Description("After the first call, a call makes no garbage")]
        public void Begin_MakesNoGarbage() {
            SharedMind.Begin(clock: 1);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                SharedMind.Begin(clock: n + 2L);
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }
    }
}
