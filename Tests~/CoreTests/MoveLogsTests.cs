// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The one log of a whole play: it goes on when an NPC is made again, and has a file name of its own (docs/npc_log_spec.md 14; TASK-124).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MoveLogsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A time: 2026-12-19 10:15:30.</summary>
        static readonly long CLOCK = new DateTime(2026, 12, 19, 10, 15, 30, DateTimeKind.Utc).Ticks;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Set up

        [SetUp]
        public void SetUp() {
            MoveLogs.Forget();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The log of a play

        [Test, Description("The second call gives the same log, so what the first NPC wrote is still there")]
        public void Take_Twice_GivesTheSameLog() {
            MoveLog first = MoveLogs.Take(clock: CLOCK);
            first.Watch(npc: 1, role: 1);
            first.Add(record: new MoveRecord { Npc = 1, Frame = 1 });
            MoveLog second = MoveLogs.Take(clock: CLOCK + 5);
            Assert.That(second, Is.SameAs(first));
            Assert.That(second.Count, Is.EqualTo(1));
        }

        [Test, Description("Three lives of one NPC, each with a frame number that starts again, come out in the order they were taken, all of them")]
        public void Take_ThreeLives_KeepEveryFrameInOrder() {
            for (int life = 0; life < 3; life++) {
                MoveLog log = MoveLogs.Take(clock: CLOCK);
                log.Watch(npc: 1, role: 1);
                for (int frame = 0; frame < 1000; frame++) {
                    log.Add(record: new MoveRecord { Npc = 1, Frame = frame, Seconds = life });
                }
            }
            MoveLog all = MoveLogs.Take(clock: CLOCK);
            Assert.That(all.Count, Is.EqualTo(3000));
            Assert.That(all.Total, Is.EqualTo(3000));
            Assert.That(all.At(index: 0).Seconds, Is.EqualTo(0f));
            Assert.That(all.At(index: 1999).Seconds, Is.EqualTo(1f));
            Assert.That(all.At(index: 2999).Frame, Is.EqualTo(999));
        }

        [Test, Description("Forget starts a new play: the next log is empty and is not the old one")]
        public void Forget_StartsAnEmptyLog() {
            MoveLog old = MoveLogs.Take(clock: CLOCK);
            old.Watch(npc: 1, role: 1);
            old.Add(record: new MoveRecord { Npc = 1 });
            MoveLogs.Forget();
            MoveLog fresh = MoveLogs.Take(clock: CLOCK + 1);
            Assert.That(fresh, Is.Not.SameAs(old));
            Assert.That(fresh.Count, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The file name

        [Test, Description("The file name has the time of the first call, and does not change in the play")]
        public void FileName_HasTheTimeOfTheFirstCall() {
            MoveLogs.Take(clock: CLOCK);
            Assert.That(MoveLogs.FileName, Is.EqualTo("modio_move_20261219_101530.log"));
            MoveLogs.Take(clock: CLOCK + TimeSpan.TicksPerSecond * 40);
            Assert.That(MoveLogs.FileName, Is.EqualTo("modio_move_20261219_101530.log"));
        }

        [Test, Description("Another play has another file name, and before any log the name is empty")]
        public void FileName_AnotherPlay_HasAnotherName() {
            Assert.That(MoveLogs.FileName, Is.EqualTo(""));
            MoveLogs.Take(clock: CLOCK);
            MoveLogs.Forget();
            Assert.That(MoveLogs.FileName, Is.EqualTo(""));
            MoveLogs.Take(clock: CLOCK + TimeSpan.TicksPerSecond * 90);
            Assert.That(MoveLogs.FileName, Is.EqualTo("modio_move_20261219_101700.log"));
        }
    }
}
