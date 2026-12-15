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
    /// The end of a run that the game tells (docs/modio_spec.md 11.7.16; TASK-102).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RunJudgeTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("Home is a clear")]
        public void Decide_HomeReached_IsClear() {
            Assert.That(RunJudge.Decide(home_reached: true, fall_count: 0, seconds: 3f, limit: 60f), Is.EqualTo(RunEnd.Clear));
        }

        [Test, Description("Home and a fall in the same frame: the clear wins")]
        public void Decide_HomeReachedWithAFallAtTheSameTime_IsClear() {
            Assert.That(RunJudge.Decide(home_reached: true, fall_count: 2, seconds: 3f, limit: 60f), Is.EqualTo(RunEnd.Clear));
        }

        [Test, Description("A fall is a fall")]
        public void Decide_AFall_IsFell() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 1, seconds: 3f, limit: 60f), Is.EqualTo(RunEnd.Fell));
        }

        [Test, Description("A fall wins over the limit")]
        public void Decide_AFallAfterTheLimit_IsFell() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 1, seconds: 100f, limit: 60f), Is.EqualTo(RunEnd.Fell));
        }

        [Test, Description("The seconds equal to the limit are over")]
        public void Decide_SecondsEqualToTheLimit_IsOver() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 60f, limit: 60f), Is.EqualTo(RunEnd.Over));
        }

        [Test, Description("Just under the limit the run goes on")]
        public void Decide_SecondsJustUnderTheLimit_IsRunning() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 59.999f, limit: 60f), Is.EqualTo(RunEnd.Running));
        }

        [Test, Description("Nothing yet: running")]
        public void Decide_NothingYet_IsRunning() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 3f, limit: 60f), Is.EqualTo(RunEnd.Running));
        }

        [Test, Description("A limit of 0 is no limit")]
        public void Decide_LimitOfZero_NeverIsOver() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 1000f, limit: 0f), Is.EqualTo(RunEnd.Running));
        }

        [Test, Description("A limit below 0 is no limit")]
        public void Decide_LimitBelowZero_NeverIsOver() {
            Assert.That(RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 1000f, limit: -1f), Is.EqualTo(RunEnd.Running));
        }

        [Test, Description("Seconds below 0 are running, even at Home")]
        public void Decide_SecondsBelowZero_IsRunning() {
            Assert.That(RunJudge.Decide(home_reached: true, fall_count: 0, seconds: -1f, limit: 60f), Is.EqualTo(RunEnd.Running));
        }

        [Test, Description("The numbers of the ends are the ones of the spec")]
        public void RunEnd_HasTheNumbersOfTheSpec() {
            Assert.That((int)RunEnd.Running, Is.EqualTo(0));
            Assert.That((int)RunEnd.Clear, Is.EqualTo(1));
            Assert.That((int)RunEnd.Fell, Is.EqualTo(2));
            Assert.That((int)RunEnd.Over, Is.EqualTo(3));
        }

        [Test, Description("The judge makes no garbage")]
        public void Decide_MakesNoGarbage() {
            RunJudge.Decide(home_reached: false, fall_count: 0, seconds: 1f, limit: 60f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) {
                RunJudge.Decide(home_reached: i % 2 == 0, fall_count: i % 3, seconds: i * 0.1f, limit: 60f);
            }
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(bytes, Is.EqualTo(0L));
        }
    }
}
