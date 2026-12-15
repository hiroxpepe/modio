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
    /// How far the faces of the boxes are from the steps of 1, 0.5 and 0.25 (docs/modio_spec.md 12.2; TASK-105).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class BoxStepsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float TOLERANCE = 0.0001f, ALLOWED = 0.05f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("On a multiple of the step the gap is 0")]
        public void Gap_OnAMultiple_IsZero() {
            Assert.That(BoxSteps.Gap(value: 1.5f, step: 0.25f), Is.EqualTo(0f).Within(TOLERANCE));
            Assert.That(BoxSteps.Gap(value: -0.75f, step: 0.25f), Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("Between two multiples the gap is the distance to the nearest")]
        public void Gap_BetweenMultiples_IsTheDistanceToTheNearest() {
            Assert.That(BoxSteps.Gap(value: 0.62f, step: 0.25f), Is.EqualTo(0.12f).Within(TOLERANCE));
            Assert.That(BoxSteps.Gap(value: -1.519f, step: 0.25f), Is.EqualTo(0.019f).Within(TOLERANCE));
        }

        [Test, Description("Half way between two multiples the gap is half the step")]
        public void Gap_HalfWayBetween_IsHalfTheStep() {
            Assert.That(BoxSteps.Gap(value: 0.125f, step: 0.25f), Is.EqualTo(0.125f).Within(TOLERANCE));
        }

        [Test, Description("A value on a multiple of 1 is of the class ON_ONE")]
        public void Class_OnOne_IsOnOne() {
            Assert.That(BoxSteps.Class(value: 3.0f, allowed: ALLOWED), Is.EqualTo(BoxSteps.ON_ONE));
            Assert.That(BoxSteps.Class(value: 1.501f, allowed: 0.01f), Is.EqualTo(BoxSteps.ON_HALF));
        }

        [Test, Description("A value on a multiple of 0.5 and of no 1 is of the class ON_HALF")]
        public void Class_OnHalf_IsOnHalf() {
            Assert.That(BoxSteps.Class(value: 2.5f, allowed: ALLOWED), Is.EqualTo(BoxSteps.ON_HALF));
        }

        [Test, Description("A value on a multiple of 0.25 and of no 0.5 is of the class ON_QUARTER")]
        public void Class_OnQuarter_IsOnQuarter() {
            Assert.That(BoxSteps.Class(value: 2.25f, allowed: ALLOWED), Is.EqualTo(BoxSteps.ON_QUARTER));
            Assert.That(BoxSteps.Class(value: 2.26f, allowed: ALLOWED), Is.EqualTo(BoxSteps.ON_QUARTER));
        }

        [Test, Description("A value that is on no step is OFF")]
        public void Class_Between_IsOff() {
            Assert.That(BoxSteps.Class(value: 2.4f, allowed: ALLOWED), Is.EqualTo(BoxSteps.OFF));
        }

        [Test, Description("A box on the steps has its 6 faces counted in their classes")]
        public void Count_OfOneBox_CountsTheSixFaces() {
            var counts = new int[4];
            BoxSteps.Count(boxes: new float[,] { { 0.5f, 0.25f, 0.5f, 1f, 1f, 1f } }, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Assert.That(counts, Is.EqualTo(new[] { 0, 4, 0, 2 }));
            Assert.That(biggest, Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("A box with two faces off gives them in OFF and the biggest gap")]
        public void Count_WithAnOffFace_GivesTheWorstGap() {
            var counts = new int[4];
            BoxSteps.Count(boxes: new float[,] { { 0.6f, 0f, 0.5f, 1f, 1f, 1f } }, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Assert.That(counts, Is.EqualTo(new[] { 2, 4, 0, 0 }));
            Assert.That(biggest, Is.EqualTo(0.1f).Within(TOLERANCE));
        }

        [Test, Description("Two boxes add up")]
        public void Count_OfTwoBoxes_AddsUp() {
            var counts = new int[4];
            BoxSteps.Count(boxes: new float[,] { { 0.5f, 0.25f, 0.5f, 1f, 1f, 1f }, { 0.6f, 0f, 0.5f, 1f, 1f, 1f } }, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Assert.That(counts, Is.EqualTo(new[] { 2, 8, 0, 2 }));
            Assert.That(biggest, Is.EqualTo(0.1f).Within(TOLERANCE));
        }

        [Test, Description("The counts are set to 0 before the call counts")]
        public void Count_ClearsTheCountsFirst() {
            var counts = new[] { 99, 99, 99, 99 };
            BoxSteps.Count(boxes: new float[,] { { 0.5f, 0.25f, 0.5f, 1f, 1f, 1f } }, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Assert.That(counts, Is.EqualTo(new[] { 0, 4, 0, 2 }));
        }

        [Test, Description("With no box every count is 0")]
        public void Count_OfNoBoxes_IsAllZero() {
            var counts = new[] { 99, 99, 99, 99 };
            BoxSteps.Count(boxes: new float[0, 6], allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Assert.That(counts, Is.EqualTo(new[] { 0, 0, 0, 0 }));
            Assert.That(biggest, Is.EqualTo(0f).Within(TOLERANCE));
        }

        [Test, Description("The boxes of the three desk levels are all on steps of 0.25")]
        public void Count_OfTheDeskLevels_AreAllOnQuarterSteps() {
            for (int number = 1; number <= 3; number++) {
                var counts = new int[4];
                BoxSteps.Count(boxes: DeskLevel.Of(number: number).Boxes, allowed: ALLOWED, counts: counts, biggest: out float biggest);
                Assert.That(counts[BoxSteps.OFF], Is.EqualTo(0), "level " + number);
                Assert.That(counts[BoxSteps.ON_ONE] + counts[BoxSteps.ON_HALF] + counts[BoxSteps.ON_QUARTER], Is.GreaterThan(0), "level " + number);
                Assert.That(biggest, Is.LessThan(TOLERANCE), "level " + number);
            }
        }

        [Test, Description("Many calls make no garbage")]
        public void Count_ManyCalls_MakeNoGarbage() {
            var counts = new int[4];
            var boxes = new float[,] { { 0.5f, 0.25f, 0.5f, 1f, 1f, 1f }, { 0.6f, 0f, 0.5f, 1f, 1f, 1f } };
            BoxSteps.Count(boxes: boxes, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                BoxSteps.Count(boxes: boxes, allowed: ALLOWED, counts: counts, biggest: out biggest);
                BoxSteps.Class(value: 2.4f, allowed: ALLOWED);
                BoxSteps.Gap(value: 0.62f, step: 0.25f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }
    }
}
