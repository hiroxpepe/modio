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
    /// The word for the way a run ended (docs/modio_spec.md 13.39.11).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RunWordTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [TestCase(1, false, "clear")]
        [TestCase(2, false, "fell")]
        [TestCase(3, false, "over")]
        [TestCase(1, true, "clear")]
        [TestCase(2, true, "fell")]
        [TestCase(0, false, "stopped")]
        [TestCase(0, true, "tick-off")]
        [TestCase(7, false, "stopped")]
        [TestCase(7, true, "tick-off")]
        [TestCase(-1, false, "stopped")]
        public void Of_GivesTheWordOfTheEnd(int end, bool tick_off, string word) {
            Assert.That(RunWord.Of(end: end, tick_off: tick_off), Is.EqualTo(word));
        }

        [Test]
        public void Of_AskedManyTimes_TakesNoMemory() {
            RunWord.Of(end: 1, tick_off: false);
            long before = GC.GetAllocatedBytesForCurrentThread();
            int length = 0;
            for (int at = 0; at < 1000; at++) {
                length += RunWord.Of(end: at & 3, tick_off: (at & 4) != 0).Length;
            }
            long taken = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(length, Is.GreaterThan(0));
            Assert.That(taken, Is.EqualTo(0L));
        }
    }
}
