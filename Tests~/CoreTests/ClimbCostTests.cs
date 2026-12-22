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
    /// The cost of a climb is a part of its real time, so that a block on the way is climbed and not gone round, and a rise over the most is a wall (docs/modio_spec.md 13.44 and 13.47).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ClimbCostTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 20f;
        const float NEAR_COST = 0.002f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test]
        public void Find_OverABlockOf1m_WhenTheWayRoundIsAbout5mLonger_BeginsWithAClimb() {
            using var rig = new Rig(rise: 1f, width: 6f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.True);
        }

        [Test]
        public void Find_OverABlockOf1m_WhenTheWayRoundIsAbout3mLonger_BeginsWithAClimb() {
            using var rig = new Rig(rise: 1f, width: 3f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.True);
        }

        [Test]
        public void Find_OverABlockOf1mAcross_BeginsWithAClimb() {
            using var rig = new Rig(rise: 1f, width: 1f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.True);
        }

        [Test]
        public void Find_OverABlockOf4mAcross_BeginsWithAClimb() {
            using var rig = new Rig(rise: 1f, width: 4f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.True);
        }

        [Test]
        public void Find_ABlockOf1m3mToTheSideOfTheLine_HasNoClimb() {
            using var rig = new Rig(rise: 1f, width: 1f, across: 3f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.False);
        }

        [Test]
        public void Find_ABlockOf15mAcross_HasNoClimb() {
            using var rig = new Rig(rise: 1.5f, width: 1f);
            Assert.That(rig.Search.FindLeaf(leaf: rig.Body, goal_leaf: rig.Goal, way: rig.Way), Is.True);
            Assert.That(rig.HasClimb(), Is.False);
        }

        [Test]
        public void Steps_AtAWallOf15m_HaveNoClimb() {
            using var rig = new Rig(rise: 1.5f, width: 16f);
            Assert.That(rig.ClimbCost(), Is.LessThan(0f));
        }

        [Test]
        public void Steps_AtAClimbOf05m_CostLessThanAClimbOf1m_ByTheRiseOverTheSpeed() {
            using var low = new Rig(rise: 0.5f, width: 16f);
            using var high = new Rig(rise: 1f, width: 16f);
            Assert.That(low.ClimbCost(), Is.GreaterThan(0f));
            Assert.That(high.ClimbCost() - low.ClimbCost(), Is.EqualTo(Ways.CLIMB_LIKE * 0.5f / Ways.CLIMB_SPEED).Within(NEAR_COST));
        }

        [Test]
        public void Steps_AtAClimbOf1m_CostAPartOfTheLeadAndTheRiseOverTheSpeed() {
            using var rig = new Rig(rise: 1f, width: 16f);
            Assert.That(rig.ClimbCost(), Is.EqualTo(Ways.CLIMB_LIKE * (Ways.CLIMB_LEAD + (1f / Ways.CLIMB_SPEED))).Within(NEAR_COST));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A floor of 16 m by 10 m, a wall across it of the rise and the width given, and a goal floor leaf behind the wall, all seen.</summary>
        sealed class Rig : System.IDisposable {
            public Search Search { get; }
            public Ways Ways { get; }
            public List<Step> Way { get; } = new List<Step>();
            public int Body { get; }
            public int Goal { get; }

            public Rig(float rise, float width, float across = 0f) {
                float[,] boxes = { { 0f, 1f, 5f, 16f, 0.5f, 10f }, { across, 1.5f, 4.5f, width, rise, 1f } };
                Known know = GuideMindTests.Make(boxes: boxes);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 2f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 8f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                know.Look(eye_x: 0f, eye_y: 6f, eye_z: 5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 80f);
                Tree tree = know.Truth;
                var joins = new Joins(tree: tree);
                Ways = new Ways(tree: tree, joins: joins);
                Search = new Search(tree: tree, table: new StepTable(tree: tree, ways: Ways), seen: know.Seen);
                Body = joins.NearFloor(x: 0f, feet: 1.5f, z: 3.5f);
                Goal = joins.NearFloor(x: 0f, feet: 1.5f, z: 8f);
            }

            /// <summary>True when the way that was found has a climb.</summary>
            public bool HasClimb() {
                foreach (Step step in Way) {
                    if (step.Move == CellMove.Climb) {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>The cost of the climb that is a step from the body, or -1 when there is none.</summary>
            public float ClimbCost() {
                var steps = new Step[Ways.MOST_STEPS];
                var costs = new float[Ways.MOST_STEPS];
                int count = Ways.Steps(leaf: Body, steps: steps, costs: costs);
                for (int n = 0; n < count; n++) {
                    if (steps[n].Move == CellMove.Climb) {
                        return costs[n];
                    }
                }
                return -1f;
            }

            public void Dispose() {
            }
        }
    }
}
