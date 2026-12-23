// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;
using Modio.Simulator;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The seeds, the groups and the report of the route simulator (docs/route_sim_spec.md 4 and 7), from facts that the test gives.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RouteLevelTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A floor of 4 m by 4 m: 16 panels of 1 m.</summary>
        static readonly float[,] FLOOR = { { 2f, 0f, 2f, 4f, 0.5f, 4f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("test 13: the four starts of the mind come by chance, each in 20 to 30 of 100 of 300 runs, and the groups of three do not all have three others")]
        public void SeedOf_ThreeHundredRuns_HaveEachStartOfTheMind() {
            var entries = new int[4];
            int alike = 0;
            for (int number = 1; number <= 300; number++) {
                entries[RouteLevel.SeedOf(number: number) & 3u]++;
                if (number % 3 == 0) {
                    uint one = RouteLevel.SeedOf(number: number - 2) & 3u, two = RouteLevel.SeedOf(number: number - 1) & 3u, three = RouteLevel.SeedOf(number: number) & 3u;
                    alike += one == two || one == three || two == three ? 1 : 0;
                }
            }
            Assert.That(entries, Is.All.InRange(60, 90));
            Assert.That(alike, Is.InRange(50, 75), "by chance it is 62 of 100");
            Assert.That(RouteLevel.SeedOf(number: 7), Is.EqualTo(RouteLevel.SeedOf(number: 7)));
        }

        [Test, Description("test 9: of 10 runs 7 go to one top at the first move")]
        public void StartOf_SevenOfTen_IsSeventy() {
            RouteLevel level = make();
            for (int number = 1; number <= 10; number++) {
                level.Add(run: facts(number: number, reached: true, path: new[] { 0 }, tops: new[] { number <= 7 ? 5 : number }));
            }
            Assert.That(level.StartOf(move: 0, tops: out float tops), Is.EqualTo(70f).Within(0.01f));
            Assert.That(tops, Is.EqualTo(2f));
            Assert.That(level.StartOf(move: 1, tops: out _), Is.EqualTo(0f), "no run has a second move");
        }

        [Test, Description("4 row 3 and 5 rows 5 and 6: the middle pair of each three runs; the runs left over are out")]
        public void Groups_OfSevenRuns_AreTwo() {
            RouteLevel level = make();
            foreach (int[] path in new[] { new[] { 0, 1 }, new[] { 0, 1 }, new[] { 2, 3 }, new[] { 4, 5 }, new[] { 6, 7 }, new[] { 4, 5 }, new[] { 9 } }) {
                level.Add(run: facts(number: level.Runs.Count + 1, reached: true, path: path, tops: new[] { 1 }));
            }
            Assert.That(level.Groups(runs: level.Runs), Is.EqualTo(new[] { 1f, 1f }));
            Assert.That(level.Report(), Does.Contain("different by 0.75 or more: 100 in 100 of 2 groups, the middle group 1.00"));
        }

        [Test, Description("4: the first two lines say what the report is not, and a run that is not there is named with its seed")]
        public void Report_NamesWhatItIsNot_AndTheRunsThatAreNotThere() {
            RouteLevel level = make();
            level.Add(run: facts(number: 1, reached: true, path: new[] { 0 }, tops: new[] { 1, 2 }));
            level.Add(run: facts(number: 2, reached: false, path: new[] { 0 }, tops: new int[RouteRun.MOST_MOVES]));
            string report = level.Report();
            Assert.That(report, Does.StartWith(RouteLevel.WARNING));
            Assert.That(report, Does.Contain("not checked against the PC"));
            Assert.That(report, Does.Contain("runs 2 | home 1 | moves 2 151 300 | different by 0.75 or more: none"));
            Assert.That(report, Does.Contain("not there: run 2 seed 2 moves 300 a loop"));
            Assert.That(level.Report(is_checked: true), Does.Not.Contain("not checked"));
        }

        [Test, Description("11: the report names the rules that are off, and how many tops each class has in a pick")]
        public void Report_NamesTheRulesThatAreOff_AndTheClasses() {
            RouteLevel level = make();
            level.Off = NextMove.Rules.Rows | NextMove.Rules.Room;
            var cuts = new int[RouteRun.CUTS];
            cuts[(int)NextMove.Cut.Behind] = 3;
            cuts[(int)NextMove.Cut.Picked] = 4;
            level.Add(run: new RouteFacts(number: 1, seed: 1u, reached: true, moves: new RouteMove[1], path: new HashSet<int> { 0 }, again: 0f, picks: 2, cuts: cuts));
            string report = level.Report();
            Assert.That(report, Does.Contain("rules off: Rows, Room"));
            Assert.That(report, Does.Contain("tops in a pick | Behind: 1.50 | Picked: 2.00"));
            Assert.That(make().Report(), Does.Not.Contain("rules off"));
        }

        [Test, Description("11.3: the panels that are in both runs of a pair, by the floor, over the run that has less")]
        public void SameOn_TwoFloors_IsByTheFloor() {
            var cells = new PlaneCells(boxes: new float[,] { { 2f, 0f, 2f, 4f, 0.5f, 4f }, { 12f, 0f, 2f, 4f, 0.5f, 4f } });
            var level = new RouteLevel(name: "Level_9", cells: cells);
            int first = on(cells: cells, plane: 0, number: 0), other = on(cells: cells, plane: 1, number: 0), more = on(cells: cells, plane: 1, number: 1);
            level.Add(run: facts(number: 1, reached: true, path: new[] { first, other }, tops: new[] { 1 }));
            level.Add(run: facts(number: 2, reached: true, path: new[] { first, other }, tops: new[] { 1 }));
            level.Add(run: facts(number: 3, reached: true, path: new[] { first, more }, tops: new[] { 1 }));
            float[] same = level.SameOn();
            Assert.That(same[0], Is.EqualTo(0.5f).Within(0.001f), "in each of the 3 pairs");
            Assert.That(same[1], Is.EqualTo(0.5f / 3f).Within(0.001f), "in 1 of the 3 pairs");
            Assert.That(level.Report(), Does.Contain("the same: 0.67 of a run | floor 0 at 2.0,2.0: 0.50 | floor 1 at 12.0,2.0: 0.17"));
        }

        [Test, Description("11.3: the groups one more time, with the floors that each run has to be on left out")]
        public void Report_WithTheEndsLeftOut_IsOfTheWayBetween() {
            var cells = new PlaneCells(boxes: new float[,] { { 2f, 0f, 2f, 4f, 0.5f, 4f }, { 12f, 0f, 2f, 4f, 0.5f, 4f } });
            var level = new RouteLevel(name: "Level_9", cells: cells);
            for (int number = 0; number < 3; number++) {
                level.Add(run: facts(number: number + 1, reached: true, path: new[] { on(cells: cells, plane: 0, number: 0), on(cells: cells, plane: 1, number: number) }, tops: new[] { 1 }));
            }
            Assert.That(level.Report(), Does.Contain("different by 0.75 or more: 0 in 100 of 1 groups, the middle group 0.50"));
            Assert.That(level.Report(), Does.Not.Contain("between"), "no ends are set");
            level.Ends.Add(0);
            Assert.That(level.Report(), Does.Contain("between the start and the goal: different by 0.75 or more: 100 in 100 of 1 groups, the middle group 1.00"));
        }

        [Test]
        public void Report_WithNoRun_SaysSo() {
            Assert.That(make().Report(), Does.Contain("Level_9 no runs"));
        }

        [Test, Description("5 row 1: a log with no boxes, no Home or no place on the ground is an error that names it")]
        public void World_OfALogThatLacksAPart_IsAnError() {
            const string BOXES = "boxes 1 ; 1:2.000,0.000,2.000,4.000,0.500,4.000", MARKS = "marks leaves=1 seconds=0.000 home=2.000,1.100,3.500 found=none";
            const string RECORD = "n1 f1 r1 dt0.0200 p0.500,0.555,0.500 h45.000 v0.000 u0.000 g1 bnone/none G03 s0";
            Assert.That(() => RouteLog.World(name: "a.log", lines: new[] { MARKS, RECORD }, home: null), Throws.InstanceOf<System.IO.InvalidDataException>().With.Message.Contains("a.log"));
            Assert.That(() => RouteLog.World(name: "a.log", lines: new[] { BOXES, RECORD }, home: null), Throws.InstanceOf<System.IO.InvalidDataException>());
            Assert.That(() => RouteLog.World(name: "a.log", lines: new[] { BOXES, MARKS }, home: null), Throws.InstanceOf<System.IO.InvalidDataException>());
            RouteWorld world = RouteLog.World(name: "a.log", lines: new[] { MARKS, BOXES, RECORD }, home: null);
            Assert.That((world.X, world.Z, world.Heading), Is.EqualTo((0.5f, 0.5f, 45f)));
            Assert.That(world.Feet, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(world.Goal.Z, Is.EqualTo(3.5f));
            Assert.That(RouteLog.World(name: "a.log", lines: new[] { BOXES, RECORD }, home: new[] { 1f, 1f, 1f }).Goal.X, Is.EqualTo(1f));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The panel of the floor with the number, in order.</summary>
        static int on(PlaneCells cells, int plane, int number) {
            for (int cell = 0; cell < cells.Count; cell++) {
                if (cells.Plane(cell: cell) == plane && number-- == 0) {
                    return cell;
                }
            }
            return -1;
        }

        static RouteLevel make() {
            return new RouteLevel(name: "Level_9", cells: new PlaneCells(boxes: FLOOR));
        }

        /// <summary>The facts of a run with these panels, whose moves go to these tops, each picked from 2.</summary>
        static RouteFacts facts(int number, bool reached, int[] path, int[] tops) {
            var moves = new RouteMove[tops.Length];
            for (int at = 0; at < moves.Length; at++) {
                moves[at] = new RouteMove(row: 5, tops: 2, step: new Step(move: CellMove.Run, leaf: 0, length: 0f), top: tops[at]);
            }
            return new RouteFacts(number: number, seed: (uint)number, reached: reached, moves: moves, path: new HashSet<int>(path), again: 0f);
        }
    }
}
