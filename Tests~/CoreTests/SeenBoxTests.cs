// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A found box is cut to the range that was seen (TASK-068, §11.7.2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class SeenBoxTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Clip_CutsAFloorToTheReach() {
            float[]? cut = SeenBox.Clip(new float[] { 0f, -1f, 16f, 20f, 1f, 40f }, 0f, 0f, 5f);
            Assert.That(cut, Is.Not.Null);
            float[] want = { 0f, -1f, 0.5f, 10f, 1f, 9f };
            for (int i = 0; i < want.Length; i++) {
                Assert.That(cut![i], Is.EqualTo(want[i]).Within(0.001f), "number " + i);
            }
        }

        [Test]
        public void Clip_GivesNothingForABoxOutOfReach() {
            Assert.That(SeenBox.Clip(new float[] { 20f, 0f, 0f, 2f, 1f, 2f }, 0f, 0f, 5f), Is.Null);
        }

        [Test]
        public void Clip_KeepsABoxThatIsInsideTheReach() {
            float[]? cut = SeenBox.Clip(new float[] { 1f, 0f, 1f, 2f, 1f, 2f }, 0f, 0f, 5f);
            Assert.That(cut, Is.Not.Null);
            float[] want = { 1f, 0f, 1f, 2f, 1f, 2f };
            for (int i = 0; i < want.Length; i++) {
                Assert.That(cut![i], Is.EqualTo(want[i]).Within(0.001f), "number " + i);
            }
        }
    }
}
