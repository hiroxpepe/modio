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
    /// The one stub mind that lives through all the levels (TASK-082, docs/route_points_spec.md 5, rule C).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SharedMindTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The two-way map of CellSearchDoorsTests: a jump over a gap of 3 m (11 steps), or a way round (14 steps).
        static CellGuide twoWayGuide() {
            var boxes = new float[,] {
                { 2f, -0.5f, 3f, 7f, 0.5f, 6f },
                { 2f, -0.5f, 12f, 7f, 0.5f, 6f },
                { 7f, -0.5f, 7.5f, 3f, 0.5f, 15f }
            };
            return new CellGuide(boxes: boxes, home_x: 0.5f, home_z: 14.5f);
        }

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

        [Test, Description("Get gives the same mind each time")]
        public void Get_GivesTheSameMindEachTime() {
            Assert.That(SharedMind.Get(), Is.SameAs(SharedMind.Get()));
        }

        [Test, Description("The mind starts at the middle")]
        public void Get_StartsAtTheMiddle() {
            Assert.That(SharedMind.Get().Fear, Is.EqualTo(0.5f));
            Assert.That(SharedMind.Get().Fatigue, Is.EqualTo(0.5f));
        }

        [Test, Description("What was done to the mind is kept for the next call")]
        public void Get_KeepsWhatWasDone() {
            SharedMind.Get().Fall();
            Assert.That(SharedMind.Get().Fear, Is.EqualTo(0.7f).Within(NEAR));
        }

        [Test, Description("Reset drops the mind: the next one is new and at the middle")]
        public void Reset_GivesANewMindAtTheMiddle() {
            StubMind old = SharedMind.Get();
            old.Fall();
            SharedMind.Reset();
            Assert.That(SharedMind.Get(), Is.Not.SameAs(old));
            Assert.That(SharedMind.Get().Fear, Is.EqualTo(0.5f));
        }

        [Test, Description("Get makes no garbage after the first call")]
        public void Get_MakesNoGarbage() {
            SharedMind.Get();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                if (SharedMind.Get().Fear > 2f) {
                    Assert.Fail();
                }
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.That(after - before, Is.EqualTo(0L));
        }

        [Test, Description("The doors a run leaves are the doors of the next guide: after two falls it goes round the gap")]
        public void Get_CarriesTheDoorsToTheNextGuide() {
            var first = twoWayGuide();
            first.Mind = SharedMind.Get();
            first.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(first.Note, Does.Contain("way 11"));
            SharedMind.Get().Fall();
            SharedMind.Get().Fall();
            var next = twoWayGuide();
            next.Mind = SharedMind.Get();
            next.Next(x: 0.5f, y: 0.055f, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(next.Note, Does.Contain("way 14"));
            Assert.That(next.Note, Does.Contain("doors fear 90 fatigue 50;"));
        }
    }
}
