// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The habits of the look: the side taken on a tie, and the turn to the side of Home (TASK-088, docs/route_points_spec.md 5, Look-2 and Look-4).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LookHabitTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A look that has seen all the directions but the two beside the heading 0: the turns 45 and minus 45.
        static Look twoSidesLeft() {
            var look = new Look();
            look.Cover(heading_degrees: 0f, half_yaw: 0f);
            look.Cover(heading_degrees: 90f, half_yaw: 0f);
            look.Cover(heading_degrees: 180f, half_yaw: 45f);
            look.Cover(heading_degrees: 270f, half_yaw: 0f);
            return look;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("On a tie the look turns right at the start")]
        public void Next_OnATie_TurnsRight() {
            var turn = twoSidesLeft().Next(heading_degrees: 0f, edge_in_view: false, home_in_view: false);
            Assert.That(turn, Is.EqualTo(45f).Within(0.01f));
        }

        [Test, Description("With the left side on a tie the look turns left")]
        public void Next_WithLeftOnTie_TakesTheLeftSide() {
            var look = twoSidesLeft();
            look.LeftOnTie = true;
            var turn = look.Next(heading_degrees: 0f, edge_in_view: false, home_in_view: false);
            Assert.That(turn, Is.EqualTo(-45f).Within(0.01f));
        }

        [Test, Description("With a direction to look to first, the nearest unseen direction to it is taken")]
        public void Next_WithToward_TakesTheDirectionNearestToIt() {
            var look = new Look();
            var turn = look.Next(heading_degrees: 0f, edge_in_view: false, home_in_view: false, toward: 90f);
            Assert.That(turn, Is.EqualTo(90f).Within(0.01f));
        }

        [Test, Description("With no direction to look to first the look is as before")]
        public void Next_WithNoToward_IsAsBefore() {
            var look = new Look();
            var turn = look.Next(heading_degrees: 0f, edge_in_view: false, home_in_view: false);
            Assert.That(turn, Is.EqualTo(0f).Within(0.01f));
        }
    }
}
