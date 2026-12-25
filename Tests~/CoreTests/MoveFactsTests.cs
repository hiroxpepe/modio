// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// The numbers of a move, out of places that the test writes. No body is made here.
    /// </summary>
    [TestFixture]
    public class MoveFactsTests {
        static MoveFacts play() {
            MoveFacts facts = new();
            facts.Begin(x: 1f, y: 2f, z: 3f, look: 350f);
            facts.Step(x: 1f, y: 3.77f, z: 3f, look: 5f, speed: 0f);
            facts.Step(x: 4f, y: 1.5f, z: 7f, look: 5f, speed: 4.8f);
            facts.Step(x: 1f, y: 2f, z: 4f, look: 355f, speed: 1f);
            return facts;
        }

        [TestCase(MoveKind.Rise, 1.77f)]
        [TestCase(MoveKind.Drop, 0.5f)]
        [TestCase(MoveKind.Far, 5f)]
        [TestCase(MoveKind.Speed, 4.8f)]
        [TestCase(MoveKind.Look, 25f)]
        public void Of_IsTheMostOfTheWholeMove(MoveKind kind, float want) {
            Assert.That(play().Of(kind: kind), Is.EqualTo(want).Within(0.001f));
        }

        [Test]
        public void Begin_ForgetsTheMoveBefore() {
            MoveFacts facts = play();
            facts.Begin(x: 0f, y: 0f, z: 0f, look: 0f);
            foreach (MoveKind kind in Enum.GetValues(typeof(MoveKind))) {
                Assert.That(facts.Of(kind: kind), Is.EqualTo(0f), kind.ToString());
            }
        }

        [Test]
        public void Step_MakesNothing() {
            MoveFacts facts = play();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { facts.Step(x: i, y: i, z: i, look: i, speed: i); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(facts.Speed, Is.EqualTo(999f));
        }
    }
}
