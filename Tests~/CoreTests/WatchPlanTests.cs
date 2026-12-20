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
    /// The mode to watch the NPC: what the two choices of the editor give, and where the log goes (docs/modio_spec.md 13.39).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WatchPlanTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [TestCase(false, false, false, false, false)]
        [TestCase(true, false, true, true, false)]
        [TestCase(false, true, false, false, true)]
        [TestCase(true, true, true, true, true)]
        public void Of_GivesThePanelsTheLimitAndThePlaceOfTheLog(bool play, bool log, bool panels, bool no_limit, bool to_repository) {
            WatchPlan plan = WatchPlan.Of(play: play, log: log);
            Assert.That(plan.Panels, Is.EqualTo(panels), "panels");
            Assert.That(plan.NoLimit, Is.EqualTo(no_limit), "no limit");
            Assert.That(plan.LogToRepository, Is.EqualTo(to_repository), "log to the repository");
        }

        [Test]
        public void Folder_OfADay_IsNamedByTheDay() {
            Assert.That(WatchPlan.Folder(clock: new DateTime(2026, 12, 20, 13, 5, 9).Ticks), Is.EqualTo("Measures~/2026-12-20_watch"));
        }

        [Test]
        public void Folder_OfASmallMonthAndDay_HasTwoDigits() {
            Assert.That(WatchPlan.Folder(clock: new DateTime(2026, 1, 5, 0, 0, 0).Ticks), Is.EqualTo("Measures~/2026-01-05_watch"));
        }

        [Test]
        public void Folder_OfTwoClocksOfTheSameDay_IsTheSame() {
            string morning = WatchPlan.Folder(clock: new DateTime(2026, 12, 20, 0, 0, 0).Ticks);
            string night = WatchPlan.Folder(clock: new DateTime(2026, 12, 20, 23, 59, 59).Ticks);
            Assert.That(night, Is.EqualTo(morning));
        }

        [Test]
        public void Folder_OfTwoDays_IsNotTheSame() {
            string one = WatchPlan.Folder(clock: new DateTime(2026, 12, 20, 23, 59, 59).Ticks);
            string next = WatchPlan.Folder(clock: new DateTime(2026, 12, 21, 0, 0, 0).Ticks);
            Assert.That(next, Is.Not.EqualTo(one));
        }

        [Test]
        public void Of_AskedManyTimes_TakesNoMemory() {
            WatchPlan.Of(play: true, log: true);
            long before = GC.GetAllocatedBytesForCurrentThread();
            bool any = false;
            for (int at = 0; at < 1000; at++) {
                WatchPlan plan = WatchPlan.Of(play: (at & 1) == 0, log: (at & 2) == 0);
                any |= plan.Panels;
            }
            long taken = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(any, Is.True);
            Assert.That(taken, Is.EqualTo(0L));
        }
    }
}
