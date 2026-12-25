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

        // The decision table of docs/modio_spec.md 13.39.4: play, log, present, then watch, panels, no limit, log to the repository.
        [TestCase(false, false, false, false, false, false, false)]
        [TestCase(false, true, false, false, false, false, false)]
        [TestCase(false, false, true, false, false, false, false)]
        [TestCase(false, true, true, false, false, false, false)]
        [TestCase(true, false, false, true, true, true, false)]
        [TestCase(true, true, false, true, true, true, true)]
        [TestCase(true, false, true, false, false, false, false)]
        [TestCase(true, true, true, false, false, false, false)]
        public void Of_GivesTheWatchRunThePanelsTheLimitAndThePlaceOfTheLog(bool play, bool log, bool present, bool watch, bool panels, bool no_limit, bool to_repository) {
            WatchPlan plan = WatchPlan.Of(play: play, log: log, present: present, measured: false);
            Assert.That(plan.Watch, Is.EqualTo(watch), "watch run");
            Assert.That(plan.Panels, Is.EqualTo(panels), "panels");
            Assert.That(plan.NoLimit, Is.EqualTo(no_limit), "no limit");
            Assert.That(plan.LogToRepository, Is.EqualTo(to_repository), "log to the repository");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Of_WhenTheNpcPartWasThereBefore_ChangesNothingOfAToolRun(bool log) {
            WatchPlan plan = WatchPlan.Of(play: true, log: log, present: true, measured: false);
            Assert.That(plan.Watch || plan.Panels || plan.NoLimit || plan.LogToRepository, Is.False);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void Of_WhileAGameIsMeasured_PutsNoNpcOnTheBody(bool log, bool present) {
            WatchPlan plan = WatchPlan.Of(play: true, log: log, present: present, measured: true);
            Assert.That(plan.Watch || plan.Panels || plan.NoLimit || plan.LogToRepository, Is.False);
        }

        [Test]
        public void None_ChangesNothing() {
            WatchPlan plan = WatchPlan.None;
            Assert.That(plan.Watch || plan.Panels || plan.NoLimit || plan.LogToRepository, Is.False);
        }

        // Rows 11 to 14 of 13.39.7 and 13.39.5: ended, end, play (the tick), part gone, seconds waited, then over.
        [TestCase(false, 0, true, false, 0f, false)]
        [TestCase(false, 0, false, false, 0f, true)]
        [TestCase(true, 2, true, false, 0f, true)]
        [TestCase(true, 3, true, false, 0f, true)]
        [TestCase(true, 1, true, false, 0f, false)]
        [TestCase(true, 1, true, false, 4.9f, false)]
        [TestCase(true, 1, true, false, 5f, true)]
        [TestCase(true, 1, true, true, 0.2f, true)]
        [TestCase(true, 1, false, false, 0f, true)]
        [TestCase(false, 0, true, true, 0f, true)]
        public void Over_IsTrueWhenTheWatchRunIsToEnd(bool ended, int end, bool play, bool part_gone, float waited, bool over) {
            Assert.That(WatchPlan.Over(ended: ended, end: end, play: play, part_gone: part_gone, waited: waited), Is.EqualTo(over));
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
            WatchPlan.Of(play: true, log: true, present: false, measured: false);
            WatchPlan.Over(ended: false, end: 0, play: true, part_gone: false, waited: 0f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            bool any = false;
            for (int at = 0; at < 1000; at++) {
                WatchPlan plan = WatchPlan.Of(play: (at & 1) == 0, log: (at & 2) == 0, present: (at & 4) != 0, measured: false);
                any |= plan.Panels | WatchPlan.Over(ended: (at & 8) != 0, end: at & 3, play: (at & 16) != 0, part_gone: (at & 32) != 0, waited: at * 0.01f);
            }
            long taken = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(any, Is.True);
            Assert.That(taken, Is.EqualTo(0L));
        }
    }
}
