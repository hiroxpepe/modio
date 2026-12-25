// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;
using Modio.TestBed.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// Is a step the same in all rounds.
    /// </summary>
    [TestFixture]
    public class RoundMarksTests {
        [Test]
        public void Changed_HasOnlyWhatIsNotTheSameInAllRounds() {
            RoundMarks marks = new(names: new[] { "walk", "run", "jump" });
            foreach (bool run in new[] { true, false, true }) {
                marks.Add(step: 0, good: true);
                marks.Add(step: 1, good: run);
                marks.Add(step: 2, good: false);
            }
            Assert.That(marks.Changed(), Is.EqualTo(new[] { "run 2 of 3" }));
            Assert.That(marks.Good(), Is.EqualTo(1));
        }

        [Test]
        public void Good_AStepThatWasNotPlayed_IsNotGood() {
            RoundMarks marks = new(names: new[] { "walk" });
            Assert.That((marks.Good(), marks.Changed().Count), Is.EqualTo((0, 0)));
        }
    }
}
