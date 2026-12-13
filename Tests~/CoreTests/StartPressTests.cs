// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The NPC body presses Start only at Home and after the clear (TASK-066, §11.7).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StartPressTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Due_AtHomeAndBeaten_IsTrue() {
            Assert.That(StartPress.Due(at_home: true, beaten: true), Is.True);
        }

        [Test]
        public void Due_NotAtHomeOrNotBeaten_IsFalse() {
            Assert.That(StartPress.Due(at_home: true, beaten: false), Is.False);
            Assert.That(StartPress.Due(at_home: false, beaten: true), Is.False);
        }
    }
}
