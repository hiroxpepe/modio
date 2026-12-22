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
    /// The mind and the way over the leaves (docs/modio_spec.md 13.4): fear sends the way round a gap, and time brings the jump back.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RouteMindTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How near two numbers of a mind are the same.</summary>
        const float NEAR = 0.001f;

        /// <summary>Where Home is, past the gap.</summary>
        const float HOME_X = 0.5f, HOME_Z = 14.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>Two floors with a gap of 3 m between them, and no way round.</summary>
        static readonly float[,] GAP = { { 2f, 0f, 3f, 7f, 1f, 6f }, { 2f, 0f, 12f, 7f, 1f, 6f } };

        /// <summary>Two floors with a gap of 3 m between them, and a floor at the right that goes round the gap.</summary>
        static readonly float[,] TWO_WAYS = {
            { 2f, 0f, 3f, 7f, 1f, 6f },
            { 2f, 0f, 12f, 7f, 1f, 6f },
            { 7f, 0f, 7.5f, 3f, 1f, 15f }
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The doors of the search

        [Test]
        public void Find_AfterTwoFalls_GoesRoundTheGap_AndTimeBringsTheJumpBack() {
            Search search = searchOf(boxes: TWO_WAYS, start: out int start);
            var mind = new StubMind();
            Assert.That(jumpsAt(search: search, start: start, doors: mind.Doors), Is.EqualTo(1));
            mind.Fall();
            mind.Fall();
            Assert.That(jumpsAt(search: search, start: start, doors: mind.Doors), Is.EqualTo(0));
            mind.Pass(seconds: 300f);
            Assert.That(jumpsAt(search: search, start: start, doors: mind.Doors), Is.EqualTo(1));
        }

        [Test]
        public void Find_WithFatigueAtTheTop_StillJumps() {
            Assert.That(jumpsAt(search: searchOf(boxes: TWO_WAYS, start: out int start), start: start, doors: new RouteDoors(fear: 0.5f, fatigue: 1f)), Is.EqualTo(1));
        }

        [Test]
        public void Find_WithFearUnderTheLine_JumpsStill_AtAHigherCost() {
            Search search = searchOf(boxes: GAP, start: out int start);
            jumpsAt(search: search, start: start, doors: new RouteDoors(fear: 0.5f, fatigue: 0.5f));
            double calm = search.WayCost;
            Assert.That(jumpsAt(search: search, start: start, doors: new RouteDoors(fear: 0.75f, fatigue: 0.5f)), Is.EqualTo(1));
            Assert.That(search.WayCost, Is.GreaterThan(calm + 0.1));
        }

        [Test]
        public void Find_WithTheDoorsAtTheTop_DoesNotChangeTheDoors() {
            Search search = searchOf(boxes: TWO_WAYS, start: out int start);
            jumpsAt(search: search, start: start, doors: new RouteDoors(fear: 1f, fatigue: 1f));
            Assert.That(search.Doors.Fear, Is.EqualTo(1f));
            Assert.That(search.Doors.Fatigue, Is.EqualTo(1f));
        }

        [TestCase(1), TestCase(2), TestCase(3)]
        public void Find_OnEachDeskLevel_WithTheDoorsAtTheEnds_GetsToHome(int number) {
            DeskLevel level = DeskLevel.Of(number: number);
            Known know = GuideMindTests.Make(boxes: level.Boxes);
            var search = new Search(tree: know.Truth, table: new StepTable(tree: know.Truth, ways: new Ways(tree: know.Truth, joins: new Joins(tree: know.Truth))), seen: null);
            int start = new Joins(tree: know.Truth).NearFloor(x: 0f, feet: 0f, z: 0f);
            foreach (float end in new[] { 0f, 1f }) {
                search.Doors = new RouteDoors(fear: end, fatigue: end);
                Assert.That(search.Find(leaf: start, goal_x: level.HomeX, goal_z: level.HomeZ, way: null), Is.True, "doors at " + end);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide

        [Test]
        public void Get_AfterTwoFalls_GivesTheFearToTheNextGuide_WhichGoesRound() {
            SharedMind.Reset();
            Guide first = guideOf(mind: SharedMind.Get());
            plan(guide: first, time: 0.0);
            int steps = stepsOf(guide: first);
            SharedMind.Get().Fall();
            SharedMind.Get().Fall();
            Guide next = guideOf(mind: SharedMind.Get());
            plan(guide: next, time: 0.0);
            Assert.That(next.Note, Does.Contain("doors fear 90 fatigue 50"));
            Assert.That(stepsOf(guide: next), Is.GreaterThan(steps));
            SharedMind.Reset();
        }

        [Test]
        public void Next_AfterTimeBetweenTwoCalls_GivesTheTimeToTheMind() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.4f);
            Guide guide = guideOf(mind: mind);
            plan(guide: guide, time: 0.0);
            plan(guide: guide, time: 100.0);
            Assert.That(mind.Fear, Is.EqualTo(0.7f).Within(NEAR));
        }

        [Test]
        public void Next_OnAFloorUnderABoxOfLevelThree_GivesAWay() {
            float[,] boxes = DeskLevel.Of(number: 3).Boxes;
            Known know = GuideMindTests.Make(boxes: boxes);
            float x = -2.58f, y = 5f + Guide.FEET, z = 24.47f;
            for (int side = 0; side < 8; side++) {
                know.Look(eye_x: x, eye_y: y + 0.7f, eye_z: z, heading_degrees: side * 45f, reach: 20f, half_yaw: 90f, half_pitch: 45f, look_down: true);
            }
            var guide = new Guide(known: know);
            guide.SeeHome(home_x: DeskLevel.Of(number: 3).HomeX, home_z: DeskLevel.Of(number: 3).HomeZ);
            guide.Next(x: x, y: y, z: z, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.Note, Does.Contain("way "));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A search over the whole world of the boxes, and the leaf of the start on the first floor.</summary>
        static Search searchOf(float[,] boxes, out int start) {
            Tree tree = GuideMindTests.Make(boxes: boxes).Truth;
            start = tree.Find(x: 0.5f, y: 1.5f, z: 0.5f);
            return new Search(tree: tree, table: new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree))), seen: null);
        }

        /// <summary>How many jumps the way from the first floor to Home has, with the doors.</summary>
        static int jumpsAt(Search search, int start, RouteDoors doors) {
            search.Doors = doors;
            var way = new List<Step>();
            Assert.That(search.Find(leaf: start, goal_x: HOME_X, goal_z: HOME_Z, way: way), Is.True);
            int jumps = 0;
            foreach (Step step in way) {
                jumps += step.Move == CellMove.Jump ? 1 : 0;
            }
            return jumps;
        }

        /// <summary>A guide that has seen the whole world of the two ways, with Home past the gap.</summary>
        static Guide guideOf(StubMind mind) {
            Known know = GuideMindTests.Make(boxes: TWO_WAYS);
            for (int side = 0; side < 8; side++) {
                know.Look(eye_x: 0.5f, eye_y: 3f, eye_z: 0.5f, heading_degrees: side * 45f, reach: 30f, half_yaw: 90f, half_pitch: 80f, look_down: true);
                know.Look(eye_x: 0.5f, eye_y: 3f, eye_z: 13.5f, heading_degrees: side * 45f, reach: 30f, half_yaw: 90f, half_pitch: 80f, look_down: true);
            }
            var guide = new Guide(known: know) { Mind = mind };
            guide.SeeHome(home_x: HOME_X, home_z: HOME_Z);
            return guide;
        }

        /// <summary>One plan of the guide with the body at rest at the start.</summary>
        static void plan(Guide guide, double time) {
            guide.Next(x: 0.5f, y: 1f + Guide.FEET, z: 0.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: time);
        }

        /// <summary>How many steps the way of the guide has.</summary>
        static int stepsOf(Guide guide) {
            var record = new MoveRecord();
            guide.Fill(record: ref record);
            return record.StepCount;
        }
    }
}
