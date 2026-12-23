// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The one order of the choice, which the guide and the route simulator both call (docs/route_sim_spec.md 2 and 7, test 1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class RouteChoiceTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The floor of the body, a floor beside it, one over a gap, and a box far off, so that there is air that is not seen.</summary>
        static readonly float[] START = { 0f, 0f, 2f, 4f, 1f, 4f }, LEFT = { -4f, 0f, 2f, 4f, 1f, 4f }, OVER = { 0f, 0f, 11f, 4f, 1f, 10f }, FAR = { 20f, 0f, 30f, 1f, 1f, 1f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("rows 1 to 5 come before a turn: with a new top the first answer is the move to it")]
        public void Pick_WithANewTop_IsAMoveAtOnce() {
            RouteChoice choice = make(out int body, START, LEFT);
            Assert.That(choice.Pick(leaf: body, heading: 0f, held: out WalkButtons held), Is.EqualTo(RouteChoice.Answer.Move));
            Assert.That(held, Is.EqualTo(WalkButtons.None));
            Assert.That(choice.Row, Is.EqualTo(NextMove.TOP));
            Assert.That(choice.Tops, Is.EqualTo(1));
            Assert.That(choice.Way.Count, Is.InRange(1, 2));
        }

        [Test, Description("row 6 comes before the rows 7 to 10, and the end only after all of them")]
        public void Pick_WithNoNewTop_TurnsFirst_ThenPlaces_ThenNothing() {
            RouteChoice choice = make(out int body, START, FAR);
            RouteChoice.Answer answer = choice.Pick(leaf: body, heading: 0f, held: out WalkButtons held);
            Assert.That(answer, Is.EqualTo(RouteChoice.Answer.Turn));
            Assert.That(held, Is.EqualTo(WalkButtons.Left).Or.EqualTo(WalkButtons.Right));
            float heading = 0f;
            int places = 0;
            for (int call = 0; call < 5000 && answer != RouteChoice.Answer.Nothing; call++) {
                LookRound.Aim aim = choice.Round.Turn(leaf: body, heading: heading, held: out held);
                if (aim != LookRound.Aim.On) {
                    answer = choice.Pick(leaf: body, heading: heading, held: out held);
                    places += answer == RouteChoice.Answer.Move ? 1 : 0;
                }
                heading += held == WalkButtons.Right ? 5f : held == WalkButtons.Left ? -5f : 0f;
            }
            Assert.That(answer, Is.EqualTo(RouteChoice.Answer.Nothing));
            Assert.That(places, Is.GreaterThan(0), "the places on the floor come before the end");
        }

        [Test, Description("row 11: a jump over the line of no is given when nothing else is there")]
        public void Pick_WithMuchFear_GivesTheJumpAtTheEnd() {
            RouteChoice choice = make(out int body, START, OVER);
            choice.Begin(x: -0.5f, z: 1.5f, heading: 0f, mind: afraid(), time: 0.0);
            choice.Round.LookHalfYaw = 180f;
            int places = 0;
            do {
                Assert.That(choice.Pick(leaf: body, heading: 0f, held: out _), Is.EqualTo(RouteChoice.Answer.Move));
            } while (choice.Row == NextMove.PLACE && ++places < 50);
            Assert.That(choice.Way[choice.Way.Count - 1].Move, Is.EqualTo(CellMove.Jump));
        }

        [Test, Description("what is kept: a top that is stood on is not new, and forward is the heading of the first call")]
        public void StandOnAndBegin_KeepTheTopAndForward() {
            Known know = seen(START, LEFT);
            var trail = new Trail(tree: know.Truth, known: know);
            RouteChoice choice = over(trail: trail, know: know, body: out int body);
            choice.Begin(x: -0.5f, z: 1.5f, heading: 90f, mind: null, time: 0.0);
            choice.Begin(x: 1.5f, z: 1.5f, heading: 0f, mind: null, time: 0.1);
            choice.StandOn(leaf: body);
            Assert.That(trail.StoodTops.Count, Is.EqualTo(1));
            Assert.That(trail.Stood.Has(leaf: body), Is.True);
            Assert.That(trail.Forward.Reached, Is.EqualTo(1.5f).Within(0.001f));
        }

        [Test, Description("Home is put on the top under it, and the tops that were used up are free one time")]
        public void SeeHome_KeepsTheLeafAndFreesTheTopsOneTime() {
            Known know = seen(START, LEFT);
            var trail = new Trail(tree: know.Truth, known: know);
            RouteChoice choice = over(trail: trail, know: know, body: out int body);
            trail.UsedTops.Set(key: 5);
            choice.SeeHome(home_x: -0.5f, home_z: 1.5f, home_y: 2f);
            Assert.That(trail.HomeKnown, Is.True);
            Assert.That(trail.HomeLeaf, Is.EqualTo(body));
            Assert.That(trail.UsedTops.Count, Is.EqualTo(0));
            trail.UsedTops.Set(key: 5);
            choice.SeeHome(home_x: -0.5f, home_z: 1.5f, home_y: 2f);
            Assert.That(trail.UsedTops.Count, Is.EqualTo(1));
        }

        [Test, Description("route_sim_spec 11.2 row 4: with the early pick off the look round is made to its end before the first move")]
        public void Pick_WithTheEarlyPickOff_LooksAllRoundFirst() {
            RouteChoice choice = make(out int body, START, LEFT);
            choice.Off = NextMove.Rules.Early;
            float heading = 0f, turned = 0f;
            RouteChoice.Answer answer = choice.Pick(leaf: body, heading: heading, held: out WalkButtons held);
            Assert.That(answer, Is.EqualTo(RouteChoice.Answer.Turn));
            for (int call = 0; call < 1000 && answer == RouteChoice.Answer.Turn; call++) {
                heading += held == WalkButtons.Right ? 1f : -1f;
                turned++;
                if (choice.Round.Turn(leaf: body, heading: heading, held: out held) != LookRound.Aim.On) {
                    answer = choice.Pick(leaf: body, heading: heading, held: out held);
                }
            }
            Assert.That(answer, Is.EqualTo(RouteChoice.Answer.Move));
            Assert.That(turned, Is.InRange(120f, 360f));
        }

        [Test, Description("no garbage")]
        public void Pick_ManyTimes_MakesNoGarbage() {
            RouteChoice choice = make(out int body, START, LEFT, OVER);
            choice.Pick(leaf: body, heading: 0f, held: out _);
            choice.Begin(x: -0.5f, z: 1.5f, heading: 0f, mind: null, time: 0.0);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int call = 0; call < 50; call++) {
                choice.Begin(x: -0.5f, z: 1.5f, heading: 0f, mind: null, time: call);
                choice.StandOn(leaf: body);
                choice.Pick(leaf: body, heading: 0f, held: out _);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(choice.Way.Count, Is.GreaterThan(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A mind over the line of no for a jump.</summary>
        static StubMind afraid() {
            var mind = new StubMind();
            mind.Affect(need: "fear", delta: 0.45f);
            return mind;
        }

        /// <summary>The boxes with every floor seen.</summary>
        static Known seen(params float[][] boxes) {
            Known know = GuideMindTests.Make(boxes: NextMoveTests.Rig.Of(boxes: boxes));
            NextMoveTests.Rig.SeeAll(know: know);
            return know;
        }

        static RouteChoice over(Trail trail, Known know, out int body) {
            var joins = new Joins(tree: know.Truth);
            var ways = new Ways(tree: know.Truth, joins: joins);
            body = joins.NearFloor(x: -0.5f, feet: 1f, z: 1.5f);
            return new RouteChoice(trail: trail, tree: know.Truth, table: new StepTable(tree: know.Truth, ways: ways), ways: ways, joins: joins);
        }

        static RouteChoice make(out int body, params float[][] boxes) {
            Known know = seen(boxes);
            RouteChoice choice = over(trail: new Trail(tree: know.Truth, known: know), know: know, body: out body);
            choice.StandOn(leaf: body);
            return choice;
        }
    }
}
