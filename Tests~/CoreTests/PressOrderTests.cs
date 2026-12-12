// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The Start presses from Title to Ending (TASK-067, §11.7). The order is the one in germio.json.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PressOrderTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Start_AtTitle_ChoosesLevelOne() {
            var plan = PressOrder.Plan();

            Assert.That(plan.Count, Is.EqualTo(5));
            Assert.That(plan[0].Scene, Is.EqualTo("title"));
            Assert.That(plan[0].Signal, Is.EqualTo("signal_btn_start_pressed"));
        }
    }
}
