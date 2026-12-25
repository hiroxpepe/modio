// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// Which buttons are down at which time, for the measure in Unity.
    /// </summary>
    [TestFixture]
    public class ButtonPlanTests {
        static readonly string[] NAMES = { "a", "b", "up" };

        static ButtonPlan read(string text) {
            return ButtonPlan.Read(text: text, index: x => Array.IndexOf(NAMES, x));
        }

        [TestCase(0f, 0)]
        [TestCase(0.5f, 1)]
        [TestCase(1.2f, 5)]
        [TestCase(2f, 4)]
        [TestCase(3f, 0)]
        public void Held_GoesByTheTime(float time, int want) {
            Assert.That(read("a 0.5-2, up 1-3").Held(time: time), Is.EqualTo(want));
        }

        [Test]
        public void Held_OneButtonMoreThanOneTime() {
            ButtonPlan plan = read("b 0-0.1, b 1-1.1");
            Assert.That((plan.Held(time: 0.05f), plan.Held(time: 0.5f), plan.Held(time: 1.05f)), Is.EqualTo((2, 0, 2)));
        }

        [Test]
        public void Read_Nothing_IsNoButton() {
            Assert.That(read("").Held(time: 1f), Is.EqualTo(0));
        }

        [TestCase("jump 0-1")]
        [TestCase("a")]
        [TestCase("a 1")]
        [TestCase("a 2-1")]
        public void Read_WhatIsNoPlan_IsAnError(string text) {
            Assert.That(() => read(text), Throws.TypeOf<FormatException>());
        }

        [Test]
        public void Held_MakesNothing() {
            ButtonPlan plan = read("a 0.5-2, up 1-3");
            int held = plan.Held(time: 1f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { held += plan.Held(time: i * 0.01f); }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
            Assert.That(held, Is.GreaterThan(0));
        }
    }
}
