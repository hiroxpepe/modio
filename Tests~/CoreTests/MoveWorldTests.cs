// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The place of the body to the box under it, for the log (docs/npc_log_spec.md 15; TASK-124).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class MoveWorldTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The box that is stood on

        [Test, Description("On a box: the gap of the feet is 0 and each edge is as far as the body is from it")]
        public void Fill_OnTheBox_GivesTheEdges() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 0f, ahead_speed: 0f);
            Assert.That(record.UnderID, Is.EqualTo(7));
            Assert.That(record.UnderGap, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(record.EdgeLowAcross, Is.EqualTo(3f).Within(0.0001f));
            Assert.That(record.EdgeHighAcross, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(record.EdgeLowAhead, Is.EqualTo(2f).Within(0.0001f));
            Assert.That(record.EdgeHighAhead, Is.EqualTo(2f).Within(0.0001f));
        }

        [Test, Description("The way to the edge goes along the speed: across, ahead, and on a slant; with no speed it is -1")]
        public void Fill_Speed_GivesTheWayToTheEdge() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 3f, ahead_speed: 0f);
            Assert.That(record.EdgeAlong, Is.EqualTo(1f).Within(0.0001f));
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 0f, ahead_speed: -2f);
            Assert.That(record.EdgeAlong, Is.EqualTo(2f).Within(0.0001f));
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 1f, ahead_speed: 1f);
            Assert.That(record.EdgeAlong, Is.EqualTo(1.41421f).Within(0.0001f));
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 0f, ahead_speed: 0f);
            Assert.That(record.EdgeAlong, Is.EqualTo(-1f));
        }

        [Test, Description("A body that is off the top of the box has a number under 0 for that edge and 0 for the way")]
        public void Fill_OffTheBox_IsUnderZero() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 7, x: 2.5f, feet: 1f, z: 0f, across_speed: 1f, ahead_speed: 0f);
            Assert.That(record.EdgeHighAcross, Is.EqualTo(-0.5f).Within(0.0001f));
            Assert.That(record.EdgeAlong, Is.EqualTo(0f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The box under the body in the air

        [Test, Description("In the air the box under the body is the highest top that is not over the feet, and the gap is the height over it")]
        public void Fill_InTheAir_FindsTheBoxUnder() {
            var world = new MoveWorld(boxes: new float[,] { { 0f, 0f, 0f, 4f, 1f, 4f }, { 0f, 1f, 0f, 2f, 1f, 2f }, { 9f, 0f, 9f, 2f, 5f, 2f } }, ids: new[] { 10, 11, 12 });
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 0, x: 0.5f, feet: 3.5f, z: 0.5f, across_speed: 0f, ahead_speed: 0f);
            Assert.That(record.UnderID, Is.EqualTo(11));
            Assert.That(record.UnderGap, Is.EqualTo(1.5f).Within(0.0001f));
            world.Fill(record: ref record, standing: 0, x: 1.5f, feet: 3.5f, z: 0.5f, across_speed: 0f, ahead_speed: 0f);
            Assert.That(record.UnderID, Is.EqualTo(10));
            Assert.That(record.UnderGap, Is.EqualTo(2.5f).Within(0.0001f));
        }

        [Test, Description("With no box under the body, the id and the numbers are 0, and the way is -1")]
        public void Fill_NoBoxUnder_IsEmpty() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord { UnderID = 5, UnderGap = 9f, EdgeAlong = 4f };
            world.Fill(record: ref record, standing: 0, x: 50f, feet: 3f, z: 0f, across_speed: 1f, ahead_speed: 0f);
            Assert.That(record.UnderID, Is.EqualTo(0));
            Assert.That(record.UnderGap, Is.EqualTo(0f));
            Assert.That(record.EdgeAlong, Is.EqualTo(-1f));
        }

        [Test, Description("A piece that is stood on but is not a box of the world (the id is not known) is treated as the air: the box under is used")]
        public void Fill_UnknownPiece_UsesTheBoxUnder() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 999, x: 0f, feet: 1f, z: 0f, across_speed: 0f, ahead_speed: 0f);
            Assert.That(record.UnderID, Is.EqualTo(7));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The table

        [Test, Description("The table gives back the id and the six numbers of each box")]
        public void Table_GivesBackTheBoxes() {
            MoveWorld world = square();
            Assert.That(world.Count, Is.EqualTo(1));
            Assert.That(world.IDAt(index: 0), Is.EqualTo(7));
            Assert.That(world.NumberAt(index: 0, part: 3), Is.EqualTo(4f));
            Assert.That(world.NumberAt(index: 0, part: 4), Is.EqualTo(1f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Garbage

        [Test, Description("10000 calls of Fill make no garbage")]
        public void Fill_TenThousandCalls_MakeNoGarbage() {
            MoveWorld world = square();
            MoveRecord record = new MoveRecord();
            world.Fill(record: ref record, standing: 7, x: 1f, feet: 1f, z: 0f, across_speed: 1f, ahead_speed: 1f);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 10000; call++) {
                world.Fill(record: ref record, standing: call % 2 == 0 ? 7 : 0, x: 1f, feet: 1f, z: 0f, across_speed: 1f, ahead_speed: 1f);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // One box 4 by 1 by 4 with its base at the origin and the id 7.
        static MoveWorld square() {
            return new MoveWorld(boxes: new float[,] { { 0f, 0f, 0f, 4f, 1f, 4f } }, ids: new[] { 7 });
        }
    }
}
