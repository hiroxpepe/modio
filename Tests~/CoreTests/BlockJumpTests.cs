// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using NUnit.Framework;
using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A block on the way is climbed and not jumped over (docs/modio_spec.md 13.45).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class BlockJumpTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 20f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test]
        public void Find_OverABlockOf1mAcrossTheWay_HasAClimbAndNoJumpBeforeIt() {
            using var rig = new Rig(boxes: Block(rise: 1f));
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.Way.Exists(step => step.Move == CellMove.Climb), Is.True);
            Assert.That(rig.JumpBeforeTheClimb(), Is.False);
        }

        [Test]
        public void Steps_BeforeABlockOf1m_HaveNoJump() {
            using var rig = new Rig(boxes: Block(rise: 1f));
            Assert.That(rig.Has(move: CellMove.Climb), Is.True);
            Assert.That(rig.Has(move: CellMove.Jump), Is.False);
        }

        [Test]
        public void Steps_BeforeABlockOf05m_HaveNoJump() {
            using var rig = new Rig(boxes: Block(rise: 0.5f));
            Assert.That(rig.Has(move: CellMove.Climb), Is.True);
            Assert.That(rig.Has(move: CellMove.Jump), Is.False);
        }

        [Test]
        public void Find_OverABlockOf05mAcrossTheWay_HasAClimbAndNoJumpBeforeIt() {
            using var rig = new Rig(boxes: Block(rise: 0.5f));
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.Way.Exists(step => step.Move == CellMove.Climb), Is.True);
            Assert.That(rig.JumpBeforeTheClimb(), Is.False);
        }

        [Test]
        public void Steps_BeforeAWallOf15m_StillHaveAJumpUp() {
            using var rig = new Rig(boxes: Block(rise: 1.5f), body_z: 2f);
            Assert.That(rig.HasJumpUp(), Is.True);
        }

        [Test]
        public void Steps_AtAGapOf2mBetweenTwoFloors_StillHaveAJumpAcross() {
            float[,] boxes = { { 0f, 1f, 2f, 16f, 0.5f, 4f }, { 0f, 1f, 8f, 16f, 0.5f, 4f } };
            using var rig = new Rig(boxes: boxes, body_z: 3.5f);
            Assert.That(rig.Has(move: CellMove.Jump, leaf: rig.Joins.NearFloor(x: 0f, feet: 1.5f, z: 6.75f)), Is.True);
        }

        [Test]
        public void Steps_AtAGapOf2mBeforeAHigherFloor_StillHaveAJumpAcross() {
            float[,] boxes = { { 0f, 1f, 2f, 16f, 0.5f, 4f }, { 0f, 1.5f, 8f, 16f, 0.5f, 4f } };
            using var rig = new Rig(boxes: boxes, body_z: 3.5f);
            Assert.That(rig.Has(move: CellMove.Jump, leaf: rig.Joins.NearFloor(x: 0f, feet: 2f, z: 6.75f)), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A floor of 16 m by 10 m, and a block across all of it, 1 m thick, of the rise given.
        static float[,] Block(float rise) {
            return new float[,] { { 0f, 1f, 5f, 16f, 0.5f, 10f }, { 0f, 1.5f, 4.5f, 16f, rise, 1f } };
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The boxes given, all seen, with a body leaf 0.5 m in front of the block and goal leaves behind it.</summary>
        sealed class Rig : System.IDisposable {
            public Search Search { get; }
            public Ways Ways { get; }
            public Joins Joins { get; }
            public Tree Tree { get; }
            public List<Step> Way { get; } = new List<Step>();
            public int Body { get; }
            public int Goal { get; }

            public Rig(float[,] boxes, float body_z = 2.5f) {
                Known know = GuideMindTests.Make(boxes: boxes);
                foreach (float z in new[] { 2f, 5f, 8f }) {
                    know.Look(eye_x: 0f, eye_y: 6f, eye_z: z, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                }
                Tree tree = know.Truth;
                Tree = tree;
                Joins = new Joins(tree: tree);
                Ways = new Ways(tree: tree, joins: Joins);
                Search = new Search(tree: tree, table: new StepTable(tree: tree, ways: Ways), seen: know.Seen);
                Body = Joins.NearFloor(x: 0f, feet: 1.5f, z: body_z);
                Goal = Joins.NearFloor(x: 0f, feet: 1.5f, z: 8f);
            }

            /// <summary>True when the way has a jump before its first climb (a jump from the top of a block is not one).</summary>
            public bool JumpBeforeTheClimb() {
                foreach (Step step in Way) {
                    if (step.Move == CellMove.Climb) {
                        return false;
                    }
                    if (step.Move == CellMove.Jump) {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>True when a step from the body is a jump to a leaf that is higher than the body by over 1 m.</summary>
            public bool HasJumpUp() {
                var steps = new Step[Ways.MOST_STEPS];
                var costs = new float[Ways.MOST_STEPS];
                int count = Ways.Steps(leaf: Body, steps: steps, costs: costs);
                for (int n = 0; n < count; n++) {
                    if (steps[n].Move == CellMove.Jump && Tree.LowUp(leaf: steps[n].Leaf) > Tree.LowUp(leaf: Body) + 1f) {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>True when a step from the body has the move.</summary>
            public bool Has(CellMove move) {
                var steps = new Step[Ways.MOST_STEPS];
                var costs = new float[Ways.MOST_STEPS];
                int count = Ways.Steps(leaf: Body, steps: steps, costs: costs);
                for (int n = 0; n < count; n++) {
                    if (steps[n].Move == move) {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>True when a step from the body has the move and goes to the leaf.</summary>
            public bool Has(CellMove move, int leaf) {
                var steps = new Step[Ways.MOST_STEPS];
                var costs = new float[Ways.MOST_STEPS];
                int count = Ways.Steps(leaf: Body, steps: steps, costs: costs);
                for (int n = 0; n < count; n++) {
                    if (steps[n].Move == move && steps[n].Leaf == leaf) {
                        return true;
                    }
                }
                return false;
            }

            public void Dispose() {
            }
        }
    }
}
