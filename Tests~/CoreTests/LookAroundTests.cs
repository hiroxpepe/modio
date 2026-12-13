// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The body looks around only with a reason, and only once in a place (TASK-073, §11.7.6).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LookAroundTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Next_GivesNothingWhenAnEdgeIsInView() {
            Assert.That(new LookAround().Next(0f, edge_in_view: true, home_in_view: false), Is.Null);
        }

        [Test]
        public void Next_GivesNothingWhenHomeIsInView() {
            Assert.That(new LookAround().Next(0f, edge_in_view: false, home_in_view: true), Is.Null);
        }

        [Test]
        public void Next_TurnsToTheNearestDirectionThatIsNotSeen() {
            var look = new LookAround();
            look.Cover(0f, 60f);
            float? turn = look.Next(0f, edge_in_view: false, home_in_view: false);
            Assert.That(turn, Is.Not.Null);
            Assert.That(turn!.Value, Is.EqualTo(90f).Within(0.001f));
        }

        [Test]
        public void Next_TurnsTheShorterWayRound() {
            var look = new LookAround();
            look.Cover(0f, 60f);
            float? turn = look.Next(300f, edge_in_view: false, home_in_view: false);
            Assert.That(turn, Is.Not.Null);
            Assert.That(turn!.Value, Is.EqualTo(-30f).Within(0.001f));
        }

        [Test]
        public void Done_IsTrueAfterFourCoversAtRightAngles() {
            var look = new LookAround();
            look.Cover(0f, 60f);
            look.Cover(90f, 60f);
            look.Cover(180f, 60f);
            look.Cover(270f, 60f);
            Assert.That(look.Done, Is.True);
            Assert.That(look.Next(0f, edge_in_view: false, home_in_view: false), Is.Null);
        }

        [Test]
        public void NewPlace_ClearsTheMarks() {
            var look = new LookAround();
            look.Cover(0f, 60f);
            look.Cover(90f, 60f);
            look.Cover(180f, 60f);
            look.Cover(270f, 60f);
            Assert.That(look.Done, Is.True);
            look.NewPlace();
            Assert.That(look.Done, Is.False);
            Assert.That(look.Next(0f, edge_in_view: false, home_in_view: false), Is.Not.Null);
        }
    }
}
