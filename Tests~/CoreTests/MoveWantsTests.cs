// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// What the numbers of a move have to be, and what is said when they are not.
    /// </summary>
    [TestFixture]
    public class MoveWantsTests {
        static MoveFacts jump(float rise) {
            MoveFacts facts = new();
            facts.Begin(x: 0f, y: 0f, z: 0f, look: 0f);
            facts.Step(x: 0f, y: rise, z: 0f, look: 0f, speed: 3.25f);
            return facts;
        }

        [TestCase(1.72f)]
        [TestCase(1.77f)]
        [TestCase(1.82f)]
        public void Misses_IsEmpty_WhenAllIsRight(float rise) {
            Assert.That(MoveWants.Read(text: "rise 1.72-1.82, speed 3.2-5.05").Misses(facts: jump(rise)), Is.Empty);
        }

        [Test]
        public void Misses_SaysTheNumberAndWhatItHadToBe() {
            Assert.That(MoveWants.Read(text: "rise 1.72-1.82, speed 4-5").Misses(facts: jump(0.98f)), Is.EqualTo("rise 0.98 and not 1.72-1.82, speed 3.25 and not 4.00-5.00"));
        }

        [Test]
        public void Read_Nothing_AsksForNothing() {
            MoveWants wants = MoveWants.Read(text: "");
            Assert.That(wants.Length, Is.EqualTo(0));
            Assert.That(wants.Misses(facts: jump(9f)), Is.Empty);
        }

        [TestCase("high 1-2")]
        [TestCase("rise")]
        [TestCase("rise 1")]
        [TestCase("rise 2-1")]
        [TestCase("rise a-b")]
        public void Read_WhatIsNoWant_IsAnError(string text) {
            Assert.That(() => MoveWants.Read(text: text), Throws.TypeOf<FormatException>());
        }
    }
}
