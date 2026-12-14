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
    /// The doors of a first run (TASK-086, docs/route_points_spec.md 5, rule C): four pairs, none at the middle.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StubMindStartTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("Entries 0 to 3 give the four pairs")]
        public void StartDoors_GivesTheFourPairs() {
            Assert.That(StubMind.StartDoors(entry: 0).Fear, Is.EqualTo(0.3f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 0).Fatigue, Is.EqualTo(0.6f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 1).Fear, Is.EqualTo(0.9f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 1).Fatigue, Is.EqualTo(0.4f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 2).Fear, Is.EqualTo(0.5f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 2).Fatigue, Is.EqualTo(0.85f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 3).Fear, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 3).Fatigue, Is.EqualTo(0.3f).Within(NEAR));
        }

        [Test, Description("An entry past 3 is taken as entry and 3: 4 is 0, and -1 is 3")]
        public void StartDoors_TakesTheEntryAndThree() {
            Assert.That(StubMind.StartDoors(entry: 4).Fear, Is.EqualTo(0.3f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 4).Fatigue, Is.EqualTo(0.6f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: -1).Fear, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: -1).Fatigue, Is.EqualTo(0.3f).Within(NEAR));
        }

        [Test, Description("In no pair are both doors at the middle")]
        public void StartDoors_IsNeverAtTheMiddleOnBothDoors() {
            for (int entry = 0; entry < 4; entry++) {
                RouteDoors doors = StubMind.StartDoors(entry: entry);
                bool both = Math.Abs(doors.Fear - 0.5f) < NEAR && Math.Abs(doors.Fatigue - 0.5f) < NEAR;
                Assert.That(both, Is.False, "entry " + entry);
            }
        }

        [Test, Description("Entries 0 to 3 give a Curiosity of 0.7, 0.3, 0.5 and 0.6, and Start sets it")]
        public void StartDoors_GiveACuriosityForEachEntry() {
            Assert.That(StubMind.StartDoors(entry: 0).Curiosity, Is.EqualTo(0.7f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 1).Curiosity, Is.EqualTo(0.3f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 2).Curiosity, Is.EqualTo(0.5f).Within(NEAR));
            Assert.That(StubMind.StartDoors(entry: 3).Curiosity, Is.EqualTo(0.6f).Within(NEAR));
            var mind = new StubMind();
            mind.Start(entry: 1);
            Assert.That(mind.Curiosity, Is.EqualTo(0.3f).Within(NEAR));
        }

        [Test, Description("Start sets the doors of the mind to the pair of the entry")]
        public void Start_SetsTheDoors() {
            var mind = new StubMind();
            mind.Start(entry: 1);
            Assert.That(mind.Fear, Is.EqualTo(0.9f).Within(NEAR));
            Assert.That(mind.Fatigue, Is.EqualTo(0.4f).Within(NEAR));
        }

        [Test, Description("A new mind has no seed")]
        public void Seed_AtTheStart_IsZero() {
            Assert.That(new StubMind().Seed, Is.EqualTo(0u));
        }
    }
}
