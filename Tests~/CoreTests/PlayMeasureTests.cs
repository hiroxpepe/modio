// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// What is measured in play: the memory that is made in a frame, and how many frames there are in a second.
    /// </summary>
    [TestFixture]
    public class PlayMeasureTests {
        [Test]
        public void Step_AddsUp() {
            PlayMeasure measure = new(seconds: 1f, skip: 0);
            Assert.That(measure.Step(seconds: 0.25f, made: 0), Is.False);
            Assert.That(measure.Step(seconds: 0.25f, made: 40), Is.False);
            Assert.That(measure.Step(seconds: 0.5f, made: 100), Is.True);
            Assert.That((measure.Frames, measure.Dirty, measure.Most, measure.Total), Is.EqualTo((3, 2, 100L, 140L)));
            Assert.That(measure.Rate, Is.EqualTo(3f).Within(0.001f));
            Assert.That(measure.Slowest, Is.EqualTo(0.5f));
        }

        [Test]
        public void Clear_BeginsAgain_AndLeavesOutTheFramesAfterIt() {
            PlayMeasure measure = new(seconds: 1f, skip: 2);
            Assert.That(measure.Step(seconds: 9f, made: 999), Is.False);
            Assert.That(measure.Step(seconds: 9f, made: 999), Is.False);
            Assert.That(measure.Step(seconds: 1f, made: 0), Is.True);
            Assert.That((measure.Frames, measure.Dirty, measure.Total), Is.EqualTo((1, 0, 0L)));
            measure.Clear();
            Assert.That((measure.Frames, measure.Rate), Is.EqualTo((0, 0f)));
            Assert.That(measure.Step(seconds: 9f, made: 999), Is.False);
        }
    }
}
