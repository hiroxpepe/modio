// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The room of a jump as a yes or a no (docs/modio_spec.md 13.23 and 13.25), and that no jump is left out for being far or dear
    /// (13.25 rule 9).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class WaysRoomTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 65536;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("13.23, test 2: the needed room is room, a little less is not")]
        public void HasRoom_AtTheNeededRoom_IsTrue_AndAtALittleLess_IsFalse([Values(2f, 3.1f, 4.9f)] float speed) {
            float need = Ways.StopWay(speed: speed) + Ways.EDGE_ROOM;
            Assert.That(Ways.HasRoom(room: need, margin: Ways.MARGIN_WANT, speed: speed), Is.True);
            Assert.That(Ways.HasRoom(room: need + 0.01f, margin: Ways.MARGIN_WANT, speed: speed), Is.True);
            Assert.That(Ways.HasRoom(room: need - 0.01f, margin: Ways.MARGIN_WANT, speed: speed), Is.False);
        }

        [Test, Description("13.25, test 7: a landing 0.25 m from an edge has no margin, one 0.75 m from it has")]
        public void HasRoom_WithLittleMargin_IsFalse() {
            Assert.That(Ways.HasRoom(room: 8f, margin: 0.25f, speed: 3f), Is.False);
            Assert.That(Ways.HasRoom(room: 8f, margin: 0.75f, speed: 3f), Is.True);
        }

        [Test, Description("13.23, test 3: a gap with a landing of little room only has its jumps still, with the mark of no room; a wide far floor has jumps with room")]
        public void Steps_OverAGap_HaveTheMarkOfRoom() {
            Assert.That(jumpsOver(far_end: 6f, with_room: out int narrow), Is.GreaterThan(0));
            Assert.That(narrow, Is.EqualTo(0));
            Assert.That(jumpsOver(far_end: 12f, with_room: out int wide), Is.GreaterThan(wide));
            Assert.That(wide, Is.GreaterThan(0));
        }

        [Test, Description("13.4.4 row 5: a run, a climb and a drop always have room")]
        public void Steps_ThatAreNoJump_HaveRoom() {
            Tree tree = levelThree();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var rooms = new bool[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: -5.75f, y: 2.75f, z: 9.25f), steps: steps, rooms: rooms);
            int others = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move != CellMove.Jump) {
                    others++;
                    Assert.That(rooms[n], Is.True);
                }
            }
            Assert.That(others, Is.GreaterThan(0));
        }

        [Test, Description("13.25 rule 9: a leaf with more than 64 jumps gives all of them")]
        public void Steps_FromALeafWithManyJumps_GivesMoreThanSixtyFour() {
            Tree tree = levelThree();
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: -5.75f, y: 2.75f, z: 9.25f), steps: steps, rooms: new bool[Ways.MOST_STEPS]);
            int jumps = 0;
            for (int n = 0; n < count; n++) {
                jumps += steps[n].Move == CellMove.Jump ? 1 : 0;
            }
            Assert.That(jumps, Is.GreaterThan(64));
            Assert.That(count, Is.LessThan(Ways.MOST_STEPS), "the arrays have room for all");
        }

        [Test, Description("13.4.4: on each level no leaf fills the arrays, so no step is left out")]
        public void Table_OfEachLevel_LeavesNoStepOut([Values(1, 2, 3)] int level) {
            Tree tree = GuideMindTests.Make(boxes: DeskLevel.Of(number: level).Boxes).Truth;
            var table = new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
            Assert.That(table.MostSteps, Is.GreaterThan(64).And.LessThan(Ways.MOST_STEPS));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The tree of the boxes of Level_3.</summary>
        static Tree levelThree() {
            return new Tree(boxes: DeskLevel.Of(number: 3).Boxes, low_across: -10, high_across: 10, low_up: -3, high_up: 12, low_ahead: -4, high_ahead: 34, most_nodes: POOL);
        }

        /// <summary>How many jumps go from the floor of x 0 to 3 over a gap to the floor of x 5 to far_end, and how many of them have room.</summary>
        static int jumpsOver(float far_end, out int with_room) {
            var tree = new Tree(
                boxes: new float[,] { { 1.5f, 0f, 1.5f, 3f, 1f, 3f }, { (5f + far_end) / 2f, 0f, 1.5f, far_end - 5f, 1f, 3f } },
                low_across: 0, high_across: (int)far_end, low_up: 0, high_up: 4, low_ahead: 0, high_ahead: 3, most_nodes: POOL);
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var steps = new Step[Ways.MOST_STEPS];
            var rooms = new bool[Ways.MOST_STEPS];
            int count = ways.Steps(leaf: tree.Find(x: 2.5f, y: 1.5f, z: 1.5f), steps: steps, rooms: rooms);
            int jumps = 0;
            with_room = 0;
            for (int n = 0; n < count; n++) {
                if (steps[n].Move == CellMove.Jump) {
                    jumps++;
                    with_room += rooms[n] ? 1 : 0;
                }
            }
            return jumps;
        }
    }
}
