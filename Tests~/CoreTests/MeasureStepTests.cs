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

        static MeasureStep read(string line) {
            return MeasureStep.Read(line: line, events: EVENTS, index: x => Array.IndexOf(BUTTONS, x));
        }

        [Test]
        public void Read_GivesAllParts() {
            MeasureStep step = read("take a piece | 1.5 0.02 24.25 180 | 5 | b 0.2-1.2, up 1-5 | Climbed Collected | rise 1-2 | danger");
            Assert.That(step.Name, Is.EqualTo("take a piece"));
            Assert.That(step.Place, Is.EqualTo(new[] { 1.5f, 0.02f, 24.25f, 180f }));
            Assert.That((step.Seconds, step.Buttons.Held(time: 1.1f), step.Events, step.Moves.Length, step.Danger), Is.EqualTo((5f, 6, 5, 1, true)));
        }

        [Test]
        public void Read_TheLastFourMayBeEmpty() {
            MeasureStep step = read("stand | 0 0 0 0 | 5 | | | |");
            Assert.That((step.Name, step.Buttons.Held(time: 1f), step.Events, step.Moves.Length, step.Danger), Is.EqualTo(("stand", 0, 0, 0, false)));
        }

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
