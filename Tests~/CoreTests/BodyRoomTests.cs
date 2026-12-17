// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using NUnit.Framework;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map asks the room of the body with one height, 0.8, and no count of cells (TASK-090, §11.1.1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class BodyRoomTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor with its top at the height, and a box over it with its bottom at the other height.
        static CellMap mapOf(float floor_top, float roof_bottom) {
            return new CellMap(boxes: new float[,] {
                { 0.5f, 0f, 0.5f, 6f, floor_top, 6f },
                { 0.5f, roof_bottom, 0.5f, 2f, 1f, 2f }
            });
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test, Description("A gap of 1.0 under a box: the body (0.8 high) stands there")]
        public void StandPlace_UnderABoxWithAGapOf1_IsTheTopOfTheFloor() {
            var map = mapOf(floor_top: 1f, roof_bottom: 2f);
            float? stand = map.StandPlace(i: 0, k: 1, j: 0, x: out _, z: out _);
            Assert.That(stand, Is.Not.Null);
            Assert.That(stand!.Value, Is.EqualTo(1f).Within(0.001f));
        }

        [Test, Description("A gap of 0.7 under a box: the body does not stand there")]
        public void StandPlace_UnderABoxWithAGapOf07_IsNull() {
            var map = mapOf(floor_top: 1f, roof_bottom: 1.7f);
            Assert.That(map.StandPlace(i: 0, k: 1, j: 0, x: out _, z: out _), Is.Null);
        }

        [Test, Description("A floor with its top at 1.25 and a gap of 0.85: the body stands at 1.25")]
        public void StandPlace_OnAFloorAt125WithAGapOf085_IsTheTop() {
            var map = mapOf(floor_top: 1.25f, roof_bottom: 2.1f);
            float? stand = map.StandPlace(i: 0, k: 1, j: 0, x: out _, z: out _);
            Assert.That(stand, Is.Not.Null);
            Assert.That(stand!.Value, Is.EqualTo(1.25f).Within(0.001f));
        }

        [Test, Description("The body meets a box over its head only when the gap is under its height")]
        public void Meets_TheBoxOverTheHead_DependsOnTheGap() {
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 2f).Meets(x: 0.5f, z: 0.5f, feet: 1f), Is.False, "gap 1.0");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 1.7f).Meets(x: 0.5f, z: 0.5f, feet: 1f), Is.True, "gap 0.7");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 5f).Meets(x: 0.5f, z: 0.5f, feet: 1f), Is.False, "the floor is under the feet");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 1.7f).Meets(x: 3f, z: 3f, feet: 1f), Is.False, "the box is not over this place");
        }

        [Test, Description("A cell fits the body when it is not solid and the box over it is 0.8 or more up")]
        public void Fits_ACellUnderABox_DependsOnTheGap() {
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 2f).Fits(i: 0, k: 1, j: 0), Is.True, "gap 1.0");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 1.7f).Fits(i: 0, k: 1, j: 0), Is.False, "gap 0.7");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 5f).Fits(i: 0, k: 1, j: 0), Is.True, "open");
            Assert.That(mapOf(floor_top: 1f, roof_bottom: 5f).Fits(i: 0, k: 0, j: 0), Is.False, "a solid cell");
        }

        [Test, Description("A run goes on into the cell under a box with a gap of 1.0")]
        public void Steps_BesideACellUnderABox_HasARunIntoIt() {
            var map = mapOf(floor_top: 1f, roof_bottom: 2f);
            var steps = new CellStep[CellWay.MOST_STEPS];
            var costs = new double[CellWay.MOST_STEPS];
            int count = CellWay.Steps(map: map, i: -1, k: 1, j: 0, steps: steps, costs: costs);
            bool run = false;
            for (int n = 0; n < count; n++) {
                run |= steps[n].Move == CellMove.Run && steps[n].I == 0 && steps[n].K == 1 && steps[n].J == 0;
            }
            Assert.That(run, Is.True, "no run into the cell under the box");
        }

        [Test, Description("Level_3, the place of the two stops on the PC: the cell of the body is a place to stand in")]
        public void StandPlace_Level3UnderTheBox_IsTheFloor() {
            var map = new CellMap(boxes: DeskLevel.Of(number: 3).Boxes);
            float? stand = map.StandPlace(i: -3, k: 5, j: 24, x: out _, z: out _);
            Assert.That(stand, Is.Not.Null);
            Assert.That(stand!.Value, Is.EqualTo(5f).Within(0.001f));
        }

        [Test, Description("Level_3: a body lost under the box (as on the PC) gives buttons again")]
        public void Next_Level3UnderTheBox_GivesAButton() {
            DeskLevel level = DeskLevel.Of(number: 3);
            var guide = new CellGuide(boxes: (float[,])level.Boxes.Clone(), home_x: level.HomeX, home_z: level.HomeZ);
            bool button = false;
            for (int frame = 0; frame < 20 && !button; frame++) {
                WalkButtons held = guide.Next(x: -2.58f, y: 5.06f, z: 24.47f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: frame * 0.02);
                button = held != WalkButtons.None;
            }
            Assert.That(button, Is.True, "the guide gives no button");
        }

        [Test, Description("The room of the body is asked with no garbage")]
        public void Meets_StandPlace_Fits_MakeNoGarbage() {
            var map = mapOf(floor_top: 1f, roof_bottom: 2f);
            map.Meets(x: 0.5f, z: 0.5f, feet: 1f);
            map.StandPlace(i: 0, k: 1, j: 0, x: out _, z: out _);
            map.Fits(i: 0, k: 1, j: 0);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 1000; n++) {
                map.Meets(x: 0.5f, z: 0.5f, feet: 1f);
                map.StandPlace(i: 0, k: 1, j: 0, x: out _, z: out _);
                map.Fits(i: 0, k: 1, j: 0);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }
    }
}
