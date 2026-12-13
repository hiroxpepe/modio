// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye looks down at the feet (TASK-093, §11.7.11): the eye at 0.5, 1.6, 0.5, heading 0, reach 5,
    /// half_yaw 60, half_pitch 45, over the floor { 0, -1, 0, 20, 1, 20 } (its top at 0).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class FeetLookTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        static bool sees(int i, int k, int j, bool look_down, float reach = 5f) {
            return SeenCells.Contains(0.5f, 1.6f, 0.5f, 0f, reach, 60f, 45f, i, k, j, look_down: look_down);
        }

        static CellMap block() {
            return new CellMap(-32, 32, -16, 16, -16, 80);
        }

        static void markNine(CellMap map, int k) {
            for (int a = -1; a <= 1; a++) {
                for (int b = -1; b <= 1; b++) {
                    map.MarkSeen(a, k, b);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Contains_WithLookDown_SeesTheCellUnderTheFeet() {
            Assert.That(sees(0, -1, 0, look_down: true), Is.True);
            Assert.That(sees(0, -1, 0, look_down: false), Is.False);
        }

        [Test]
        public void Contains_WithLookDown_SeesACellBehindTheFeet() {
            Assert.That(sees(0, -1, -1, look_down: true), Is.True);
            Assert.That(sees(0, -1, -1, look_down: false), Is.False);
        }

        [Test]
        public void Contains_WithLookDown_DoesNotSeeACellBehindAtTheLevel() {
            Assert.That(sees(0, 1, -3, look_down: true), Is.False);
        }

        [Test]
        public void Contains_WithLookDown_DoesNotSeeACellPastTheReach() {
            Assert.That(sees(0, -1, 0, look_down: true, reach: 1f), Is.False);
        }

        [Test]
        public void Mark_WithLookDown_MarksTheNineCellsUnderTheFeet() {
            var truth = block();
            truth.Learn(new float[] { 0f, -1f, 0f, 20f, 1f, 20f });
            var on = block();
            SeenCells.Mark(truth: truth, map: on, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 5f, half_yaw: 60f, half_pitch: 45f, seen: null, look_down: true);
            for (int a = -1; a <= 1; a++) {
                for (int b = -1; b <= 1; b++) {
                    Assert.That(on.IsSeen(a, -1, b), Is.True, a + " " + b);
                }
            }
            var off = block();
            SeenCells.Mark(truth: truth, map: off, eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 5f, half_yaw: 60f, half_pitch: 45f, seen: null, look_down: false);
            Assert.That(off.IsSeen(0, -1, 0), Is.False);
        }

        [Test]
        public void Look_WithLookDown_GivesTheMapTheFloorUnderTheFeet() {
            var world = new float[,] { { 0f, -1f, 0f, 20f, 1f, 20f } };
            var level = block();
            var eye_level = new CellEye(map: level, world: world);
            eye_level.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 5f, half_yaw: 60f, half_pitch: 45f);
            Assert.That(level.StandHeight(0, 0, 0), Is.Null);
            var down = block();
            var eye_down = new CellEye(map: down, world: world);
            eye_down.Look(eye_x: 0.5f, eye_y: 1.6f, eye_z: 0.5f, heading_degrees: 0f, reach: 5f, half_yaw: 60f, half_pitch: 45f, look_down: true);
            Assert.That(down.StandHeight(0, 0, 0), Is.Not.Null);
        }

        [Test]
        public void Needed_IsTrueOnTheGroundWhenACellAtTheFeetIsNotSeen() {
            Assert.That(new FeetLook().Needed(block(), 0.5f, 0f, 0.5f, true), Is.True);
        }

        [Test]
        public void Needed_IsFalseInTheAir() {
            Assert.That(new FeetLook().Needed(block(), 0.5f, 0f, 0.5f, false), Is.False);
        }

        [Test]
        public void Needed_IsFalseWhenTheNineCellsAreSeen() {
            var map = block();
            markNine(map, -1);
            Assert.That(new FeetLook().Needed(map, 0.5f, 0f, 0.5f, true), Is.False);
        }

        [Test]
        public void Needed_IsTrueWhenOneOfTheNineIsNotSeen() {
            var map = block();
            markNine(map, -1);
            var one = block();
            for (int a = -1; a <= 1; a++) {
                for (int b = -1; b <= 1; b++) {
                    if (a != 1 || b != 1) {
                        one.MarkSeen(a, -1, b);
                    }
                }
            }
            Assert.That(new FeetLook().Needed(one, 0.5f, 0f, 0.5f, true), Is.True);
        }

        [Test]
        public void Needed_IsAskedOnceForACell() {
            var look = new FeetLook();
            var map = block();
            Assert.That(look.Needed(map, 0.5f, 0f, 0.5f, true), Is.True);
            Assert.That(look.Needed(map, 0.5f, 0f, 0.5f, true), Is.False);
        }

        [Test]
        public void Needed_IsAskedAgainForAnotherCell() {
            var look = new FeetLook();
            var map = block();
            Assert.That(look.Needed(map, 0.5f, 0f, 0.5f, true), Is.True);
            Assert.That(look.Needed(map, 2.5f, 0f, 0.5f, true), Is.True);
        }

        [Test]
        public void Needed_UsesTheLayerUnderTheFeet() {
            var low = block();
            markNine(low, -4);
            Assert.That(new FeetLook().Needed(low, 0.5f, -3.5f, 0.5f, true), Is.False);
            var high = block();
            markNine(high, -1);
            Assert.That(new FeetLook().Needed(high, 0.5f, -3.5f, 0.5f, true), Is.True);
        }

        [Test]
        public void Needed_MakesNoGarbage() {
            var look = new FeetLook();
            var map = block();
            look.Needed(map, 0.5f, 0f, 0.5f, true);
            long before = System.GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                look.Needed(map, 0.5f, 0f, 0.5f, true);
            }
            Assert.That(System.GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        [Test]
        public void Reason_IsFeetNotSeen() {
            Assert.That(FeetLook.REASON, Is.EqualTo("feet_not_seen"));
        }
    }
}
