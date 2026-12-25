// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Linq;
using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// The size of the cat, its hand, and the names of its bones.
    /// </summary>
    [TestFixture]
    public class BodyRulesTests {
        [Test]
        public void Misses_TheRightBody_SaysNothing() {
            Assert.That(BodyRules.Misses(high: 0.8f, side: 0.15f, hand_high: 0.4f, hand_out: 0.29f, bones: BodyRules.BONES), Is.EqualTo(""));
        }

        [TestCase(0.9f, 0.15f, 0.4f, 0.29f, "body high 0.900 and not 0.800\n")]
        [TestCase(0.8f, 0.2f, 0.4f, 0.29f, "body side 0.200 and not 0.150\n")]
        [TestCase(0.8f, 0.15f, 0.4675f, 0.29f, "hand high 0.468 and not 0.400\n")]
        [TestCase(0.8f, 0.15f, 0.4f, 0.1f, "hand out 0.100 and not 0.290\n")]
        public void Misses_NamesWhatIsNotRight(float high, float side, float hand_high, float hand_out, string text) {
            Assert.That(BodyRules.Misses(high: high, side: side, hand_high: hand_high, hand_out: hand_out, bones: BodyRules.BONES), Is.EqualTo(text));
        }

        [Test]
        public void Misses_NamesTheBonesThatAreNotThere() {
            Assert.That(BodyRules.BONES.Distinct().Count(), Is.EqualTo(19));
            string[] some = BodyRules.BONES.Where(x => x != "Tail_1" && x != "Head").Append("Hat").ToArray();
            Assert.That(BodyRules.Misses(high: 0.8f, side: 0.15f, hand_high: 0.4f, hand_out: 0.29f, bones: some), Is.EqualTo("no bone Head\nno bone Tail_1\n"));
        }
    }
}
