// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// One line of the table of a game.
    /// </summary>
    [TestFixture]
    public class MeasureStepTests {
        static readonly string[] EVENTS = { "Climbed", "Pushed", "Collected" };
        static readonly string[] BUTTONS = { "a", "b", "up" };
        static readonly string[] STARTS = { "danger", "key" };

        static MeasureStep read(string line) {
            return MeasureStep.Read(line: line, events: EVENTS, starts: STARTS, index: x => Array.IndexOf(BUTTONS, x));
        }

        [Test]
        public void Read_GivesAllParts() {
            MeasureStep step = read("take a piece | 1.5 0.02 24.25 180 | 5 | b 0.2-1.2, up 1-5 | Climbed Collected | rise 1-2 | danger");
            Assert.That(step.Name, Is.EqualTo("take a piece"));
            Assert.That(step.Place, Is.EqualTo(new[] { 1.5f, 0.02f, 24.25f, 180f }));
            Assert.That((step.Seconds, step.Buttons.Held(time: 1.1f), step.Events, step.Moves.Length, step.Start), Is.EqualTo((5f, 6, 5, 1, "danger")));
        }

        [Test]
        public void Read_TheLastFourMayBeEmpty() {
            MeasureStep step = read("stand | 0 0 0 0 | 5 | | | |");
            Assert.That((step.Name, step.Buttons.Held(time: 1f), step.Events, step.Moves.Length, step.Start), Is.EqualTo(("stand", 0, 0, 0, "")));
        }

        [Test]
        public void Misses_SaysWhatIsLeft_AndWhatWasNotToBeDone() {
            MeasureStep step = read("no climb | 0 0 0 0 | 5 | | Pushed !Climbed | | key");
            Assert.That((step.Events, step.NotWanted), Is.EqualTo((2, 1)));
            Assert.That(step.Misses(done: 2, events: EVENTS), Is.EqualTo(""));
            Assert.That(step.Misses(done: 6, events: EVENTS), Is.EqualTo(""));
            Assert.That(step.Misses(done: 0, events: EVENTS), Is.EqualTo("no Pushed "));
            Assert.That(step.Misses(done: 3, events: EVENTS), Is.EqualTo("Climbed was not to be "));
            Assert.That(step.Misses(done: 1, events: EVENTS), Is.EqualTo("no Pushed Climbed was not to be "));
        }

        [TestCase("stand | 0 0 0 0 | 5 | | !Jumped | |")]
        [TestCase("stand | 0 0 0 0 | 5 | | Climbed !Climbed | |")]
        [TestCase("stand | 0 0 0 0 | 5")]
        [TestCase(" | 0 0 0 0 | 5 | | | |")]
        [TestCase("stand | 0 0 0 | 5 | | | |")]
        [TestCase("stand | 0 0 a 0 | 5 | | | |")]
        [TestCase("stand | 0 0 0 0 | 0 | | | |")]
        [TestCase("stand | 0 0 0 0 | 5 | jump 0-1 | | |")]
        [TestCase("stand | 0 0 0 0 | 5 | | Jumped | |")]
        [TestCase("stand | 0 0 0 0 | 5 | | | high 1-2 |")]
        [TestCase("stand | 0 0 0 0 | 5 | | | | safe")]
        public void Read_WhatIsNoStep_IsAnError_ThatNamesTheLine(string line) {
            Assert.That(() => read(line), Throws.TypeOf<FormatException>().With.Message.Contains(line));
        }
    }
}
