// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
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
    /// The pick of the next place (docs/modio_spec.md 13.4; TASK-156). The body is a leaf here, and nothing moves it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class NextMoveTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many seeds a chance is read with.</summary>
        const int SEEDS = 200;

        /// <summary>The floor of the body: across -2 to 2, ahead 0 to 4, its top at 1.</summary>
        static readonly float[] START = { 0f, 0f, 2f, 4f, 1f, 4f };

        /// <summary>A floor at the left that is run to, and a long one at the right that is run to.</summary>
        static readonly float[] LEFT = { -4f, 0f, 2f, 4f, 1f, 4f }, RIGHT = { 6f, 0f, 2f, 8f, 1f, 4f };

        /// <summary>A floor over a gap of 2 m ahead with much room, and one with little room.</summary>
        static readonly float[] OVER = { 0f, 0f, 11f, 4f, 1f, 10f }, SHORT = { 0f, 0f, 6.5f, 1f, 1f, 1f };

        /// <summary>A block of 1 m on the floor of the body.</summary>
        static readonly float[] ON_FLOOR = { 0.5f, 1f, 2.5f, 1f, 1f, 1f };

        /// <summary>A high floor of 1 m more, next to the floor of the body, ahead.</summary>
        static readonly float[] HIGH = { 0f, 0f, 6f, 4f, 2f, 4f };

        /// <summary>A floor behind the one of the body.</summary>
        static readonly float[] REAR = { 0f, 0f, -2f, 4f, 1f, 4f };

        /// <summary>A box far off that nothing goes to: with it there is air round the floor of the body that is not seen.</summary>
        static readonly float[] FAR = { 20f, 0f, 30f, 1f, 1f, 1f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The chance (13.4.6)

        [Test, Description("test 1: a near floor and a far one, both new and both run to, have the same chance")]
        public void Find_TwoNewTops_AreTakenAsOftenAsEachOther() {
            using var rig = new Rig(START, LEFT, RIGHT);
            Assert.That(rig.PartTo(box: LEFT), Is.InRange(0.4f, 0.6f));
            Assert.That(rig.PartTo(box: RIGHT), Is.InRange(0.4f, 0.6f));
        }

        [Test, Description("test 1a: with Fear 0.8 a jump has 2 tickets and a run has 10")]
        public void Find_ARunAndAJump_WithMuchFear_TakesTheRunMoreOften() {
            using var rig = new Rig(START, LEFT, OVER);
            rig.Next.Doors = new RouteDoors(fear: 0.8f, fatigue: 0f);
            Assert.That(rig.PartTo(box: OVER), Is.InRange(0.10f, 0.25f));
            rig.Next.Doors = new RouteDoors(fear: 0f, fatigue: 0f);
            Assert.That(rig.PartTo(box: OVER), Is.InRange(0.4f, 0.6f), "with no fear");
        }

        [Test, Description("test 2: a floor with half the crossings or less has the chance of the other")]
        public void Find_ATopWithFewCrossings_IsTakenAsOften() {
            float[] slim = { -4f, 0f, 0.5f, 4f, 1f, 1f };
            using var rig = new Rig(START, slim, RIGHT);
            Assert.That(rig.CrossingsTo(box: RIGHT) * 2, Is.LessThanOrEqualTo(rig.CrossingsTo(box: slim)), "the narrow floor is cut in small leaves");
            Assert.That(rig.PartTo(box: slim), Is.InRange(0.4f, 0.6f));
        }

        [Test, Description("test 3: a half of the side that is cut in leaves of 0.25 m is not left from more than the other half")]
        public void Find_ASideCutSmallInOneHalf_IsLeftFromByTheArea() {
            using var rig = new Rig(START, RIGHT, new float[] { 1.625f, 0.5f, 0.625f, 0.25f, 0.5f, 0.25f });
            int low = 0, all = 0;
            for (uint seed = 1; seed <= SEEDS; seed++) {
                rig.Next.Seed = seed;
                Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
                int from = rig.Way.Count == 2 ? rig.Way[0].Leaf : rig.Body;
                rig.Tree.Stand(leaf: from, x: out _, z: out float z);
                low += z < 2f ? 1 : 0;
                all++;
            }
            Assert.That(low / (float)all, Is.InRange(0.4f, 0.6f));
        }

        [Test, Description("test 10: a seed gives its picks again, and the number of the pick goes on")]
        public void Find_WithOneSeed_GivesTheSamePicks_AndAnotherPickTheNextTime() {
            Assert.That(run(seed: 7), Is.EqualTo(run(seed: 7)));
            Assert.That(run(seed: 7), Is.Not.EqualTo(run(seed: 8)));
            Assert.That(new HashSet<int>(run(seed: 7)).Count, Is.GreaterThan(3));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The rows (13.4.5)

        [Test, Description("row 1 and test 9: Home on the top of the body is walked to, with no step")]
        public void Find_HomeOnTheTopOfTheBody_IsRowOne() {
            using var rig = new Rig(START, LEFT);
            rig.SeeHome(x: -1.5f, feet: 1f, z: 3.5f);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.HOME));
            Assert.That(rig.Way.Count, Is.EqualTo(0));
        }

        [Test, Description("row 2 and test 9: the top of Home, one crossing away, is taken before every other top")]
        public void Find_TheTopOfHomeIsNext_IsRowTwo() {
            using var rig = new Rig(START, LEFT, RIGHT);
            rig.SeeHome(x: 8.5f, feet: 1f, z: 2.5f);
            Assert.That(rig.PartTo(box: RIGHT), Is.EqualTo(1f));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.HOME_TOP));
        }

        [Test, Description("row 3: before Home is seen a near block comes first; after it, it is one of the tops")]
        public void Find_ANearBlock_IsRowThreeTillHomeIsSeen() {
            using var rig = new Rig(START, LEFT, RIGHT, ON_FLOOR);
            Assert.That(rig.PartTo(box: ON_FLOOR), Is.EqualTo(1f));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.BLOCK));
            Assert.That(rig.Way[rig.Way.Count - 1].Move, Is.EqualTo(CellMove.Climb));
            rig.SeeHome(x: 0f, feet: 1f, z: 50f);
            Assert.That(rig.PartTo(box: ON_FLOOR), Is.LessThan(1f));
        }

        [Test, Description("row 4: a higher top comes first when the mind wants to climb, and not when it does not")]
        public void Find_AHigherTop_IsRowFourWhenItIsWanted() {
            using var rig = new Rig(START, LEFT, HIGH);
            rig.Next.Wants = true;
            Assert.That(rig.PartTo(box: HIGH), Is.EqualTo(1f));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.HIGHER));
            rig.Next.Wants = false;
            Assert.That(rig.PartTo(box: HIGH), Is.LessThan(0.9f));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.TOP));
        }

        [Test, Description("row 7: with no top to go to, a place with a leaf beside it that is not seen, one time each, 1 m or more from the others")]
        public void FindLater_WithNoTop_IsAPlaceOneTimeEach() {
            using var rig = new Rig(START, FAR);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
            int places = 0;
            var stands = new List<(float X, float Z)>();
            while (rig.Next.FindLater(leaf: rig.Body, give: 0, way: rig.Way) && places < 100) {
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE));
                rig.Tree.Stand(leaf: rig.Way[0].Leaf, x: out float x, z: out float z);
                foreach ((float X, float Z) other in stands) {
                    Assert.That(Flat.Distance(from_x: x, from_z: z, to_x: other.X, to_z: other.Z), Is.GreaterThan(1f));
                }
                stands.Add((x, z));
                places++;
            }
            Assert.That(places, Is.InRange(1, 16), "and then none is left");
        }

        [Test, Description("row 8 and test 5: a jump with little room is taken only when no move with room is there")]
        public void Find_AJumpWithLittleRoom_IsNotTaken_AndLaterItIs() {
            using var rig = new Rig(START, LEFT, SHORT);
            Assert.That(rig.PartTo(box: SHORT), Is.EqualTo(0f));
            rig.Stood(box: LEFT);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
            rig.UseUpPlaces();
            Assert.That(rig.TopOfTheWay(), Is.EqualTo(rig.KeyOf(box: SHORT)));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.TIGHT));
        }

        [Test, Description("row 9: a new top behind comes after those that are forward")]
        public void Find_ATopBehind_IsRowNine() {
            float[] behind = { 0f, 0f, -3f, 4f, 1f, 6f };
            using var rig = new Rig(START, behind);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.Forward.Reach(x: 0f, z: 3.5f);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
            rig.UseUpPlaces();
            Assert.That(rig.TopOfTheWay(), Is.EqualTo(rig.KeyOf(box: behind)));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.NOT_FORWARD));
        }

        [Test, Description("13.4.4 row 6: after Home is seen a top on the other side of Home is not forward")]
        public void Find_WithHomeSeen_TheSideOfHomeIsForward() {
            using var rig = new Rig(START, LEFT, RIGHT);
            rig.SeeHome(x: 30f, feet: 1f, z: 2.5f);
            Assert.That(rig.PartTo(box: RIGHT), Is.EqualTo(1f));
            Assert.That(rig.PartTo(box: LEFT), Is.EqualTo(0f));
        }

        [Test, Description("row 10 and test 7: back to a top that was stood on, and the top that is left is not gone to again")]
        public void FindLater_ADeadEnd_GoesBack_AndIsUsedUp() {
            using var rig = new Rig(START, LEFT);
            rig.Stood(box: LEFT);
            rig.UseUpPlaces();
            Assert.That(rig.TopOfTheWay(), Is.EqualTo(rig.KeyOf(box: LEFT)));
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.BACK));
            Assert.That(rig.Trail.UsedTops.Has(key: rig.KeyOf(box: START)), Is.True);
            int left = rig.LeafOn(x: -4f, feet: 1f, z: 2.5f);
            Assert.That(rig.Next.Find(leaf: left, give: 0, way: rig.Way), Is.False);
            while (rig.Next.FindLater(leaf: left, give: 0, way: rig.Way)) {
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE), "the start is used up");
            }
        }

        [Test, Description("test 6: from a block down to its floor is not to go back, and the block is not used up")]
        public void Find_OnABlockWithNothingElse_GoesDownToTheFloor() {
            using var rig = new Rig(START, ON_FLOOR);
            rig.Stood(box: START);
            int block = rig.LeafOn(x: 0.5f, feet: 2f, z: 2.5f);
            rig.Trail.StoodTops.Set(key: rig.KeyOf(box: ON_FLOOR));
            Assert.That(rig.Next.Find(leaf: block, give: 0, way: rig.Way), Is.True);
            Assert.That(rig.Way[rig.Way.Count - 1].Move, Is.EqualTo(CellMove.Drop));
            Assert.That(rig.Trail.UsedTops.Count, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // What can be gone to (13.4.4)

        [Test, Description("row 1 of 13.4.4: a top that is not seen is not gone to")]
        public void Find_ATopThatIsNotSeen_IsNone() {
            using var rig = new Rig(see: false, START, LEFT);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
        }

        [Test, Description("row 3 of 13.4.4: over the line a jump is not in the pick, and after the line is moved back it is")]
        public void Find_AJumpOverTheLineOfNo_ComesWithTheGive() {
            using var rig = new Rig(START, OVER);
            rig.Next.Doors = new RouteDoors(fear: 0.95f, fatigue: 0f);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 2, way: rig.Way), Is.True);
        }

        [Test, Description("row 4 of 13.4.4: a top that was given up, one that is used up, and a leaf that is blocked are never gone to")]
        public void Find_GivenUpUsedUpOrBlocked_IsNone() {
            using var rig = new Rig(START, LEFT);
            rig.Trail.FailedTops.Set(key: rig.KeyOf(box: LEFT));
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.False);
            using var used = new Rig(START, LEFT);
            used.Trail.UsedTops.Set(key: used.KeyOf(box: LEFT));
            Assert.That(used.Next.Find(leaf: used.Body, give: 0, way: used.Way), Is.False);
            using var blocked = new Rig(START, LEFT);
            for (int guard = 0; guard < 500 && blocked.Next.Find(leaf: blocked.Body, give: 0, way: blocked.Way); guard++) {
                blocked.Trail.Blocked.Set(leaf: blocked.Way[blocked.Way.Count - 1].Leaf);
            }
            Assert.That(blocked.Next.Find(leaf: blocked.Body, give: 0, way: blocked.Way), Is.False, "every leaf was taken out one by one");
        }

        [Test, Description("test 8: a wall between the body and the only side to leave from: no move over that line, but a place at the side of the wall, and then the move")]
        public void Find_AWallOnTheLine_IsGoneRound() {
            float[] slim = { 3f, 0f, 2f, 2f, 1f, 1f }, wall = { 0f, 1f, 2f, 0.5f, 3f, 2f };
            using var rig = new Rig(START, slim, wall);
            int leaf = rig.LeafOn(x: -1.5f, feet: 1f, z: 2.5f);
            Assert.That(rig.Next.Find(leaf: leaf, give: 0, way: rig.Way), Is.False);
            bool found = false;
            for (int guard = 0; guard < 20 && !found; guard++) {
                Assert.That(rig.Next.FindLater(leaf: leaf, give: 0, way: rig.Way), Is.True);
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE));
                leaf = rig.Way[0].Leaf;
                found = rig.Next.Find(leaf: leaf, give: 0, way: rig.Way);
            }
            Assert.That(found, Is.True);
            Assert.That(rig.TopOf(way: rig.Way), Is.EqualTo(rig.KeyOf(box: slim)), string.Join(",", rig.Way.ConvertAll(s => s.Move + ":" + s.Leaf)) + " row " + rig.Next.Row + " keys " + rig.KeyOf(box: START) + " " + rig.KeyOf(box: slim) + " " + rig.KeyOf(box: wall));
        }

        [Test, Description("13.4.7 row 2a: on the top of Home, with two walls in the way, the places are walked to till Home is in line, and the top is not left")]
        public void FindLater_HomeBehindTwoWalls_IsGotToOnThisTop([Values(1u, 2u, 3u, 4u, 5u)] uint seed) {
            float[] wide = { 0f, 0f, 6f, 12f, 1f, 12f }, first = { -1.5f, 1f, 5f, 9f, 3f, 0.5f }, second = { 2f, 1f, 8f, 8f, 3f, 0.5f }, side = { 9f, 0f, 2f, 6f, 1f, 4f };
            using var rig = new Rig(wide, first, second, side);
            rig.Stood(box: side);
            rig.SeeHome(x: 0.5f, feet: 1f, z: 10.5f);
            rig.Next.Seed = seed;
            int leaf = rig.Body;
            for (int guard = 0; guard < 150 && rig.Next.Row != NextMove.HOME; guard++) {
                if (rig.Next.Find(leaf: leaf, give: 0, way: rig.Way)) {
                    continue;
                }
                Assert.That(rig.Next.FindLater(leaf: leaf, give: 0, way: rig.Way), Is.True);
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE), "the top of Home is left");
                leaf = rig.Way[0].Leaf;
            }
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.HOME));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // No garbage

        [Test, Description("route_sim_spec 11.1: each top is in one class, and the last one that a step comes to counts")]
        public void CutOf_AfterAPick_SaysWhyATopIsOut() {
            using var rig = new Rig(START, LEFT, RIGHT, REAR);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.Forward.Reach(x: -0.5f, z: 1.5f);
            rig.Stood(box: RIGHT);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
            Assert.That(cut(rig: rig, box: LEFT), Is.EqualTo(NextMove.Cut.Picked));
            Assert.That(cut(rig: rig, box: RIGHT), Is.EqualTo(NextMove.Cut.Stood));
            Assert.That(cut(rig: rig, box: REAR), Is.EqualTo(NextMove.Cut.Behind));
            Assert.That(cut(rig: rig, box: START), Is.EqualTo(NextMove.Cut.None), "the top of the body");
            rig.Trail.UsedTops.Set(key: rig.KeyOf(box: LEFT));
            rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
            Assert.That(cut(rig: rig, box: LEFT), Is.EqualTo(NextMove.Cut.Used));
        }

        [Test, Description("route_sim_spec 11.1: what a row before leaves, and what is over the line of no")]
        public void CutOf_ARowBefore_AndADoor_AreNamed() {
            using var rig = new Rig(START, LEFT, ON_FLOOR, OVER);
            rig.Next.Doors = new RouteDoors(fear: 0.9f, fatigue: 0f);
            Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.BLOCK));
            Assert.That(cut(rig: rig, box: ON_FLOOR), Is.EqualTo(NextMove.Cut.Picked));
            Assert.That(cut(rig: rig, box: LEFT), Is.EqualTo(NextMove.Cut.Later));
            Assert.That(cut(rig: rig, box: OVER), Is.EqualTo(NextMove.Cut.Door));
        }

        [Test, Description("route_sim_spec 11.1: a leaf to leave from that is not seen, and one with a wall before it, are two classes")]
        public void CutOf_TheLeafToLeaveFrom_IsNotSeen_OrNotInLine() {
            float[] wall = { -1f, 1f, 2f, 0.25f, 3f, 4f };
            using var rig = new Rig(START, LEFT, wall);
            rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
            Assert.That(cut(rig: rig, box: LEFT), Is.EqualTo(NextMove.Cut.Line));
            using var dark = new Rig(see: false, START, LEFT);
            dark.SeeOn(box: LEFT);
            dark.Next.Find(leaf: dark.Body, give: 0, way: dark.Way);
            Assert.That(cut(rig: dark, box: LEFT), Is.EqualTo(NextMove.Cut.Start));
        }

        [Test, Description("route_sim_spec 11.2 row 5: with the line of no off, a jump of much Fear is in the pick with 1 ticket")]
        public void Find_WithTheLineOfNoOff_HasTheJump() {
            int jumps = 0;
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                using var rig = new Rig(START, LEFT, OVER);
                rig.Next.Doors = new RouteDoors(fear: 0.95f, fatigue: 0f);
                rig.Next.Seed = seed;
                rig.Next.Off = NextMove.Rules.Doors;
                rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
                Assert.That(rig.Next.Tops, Is.EqualTo(2));
                jumps += rig.Way[rig.Way.Count - 1].Move == CellMove.Jump ? 1 : 0;
            }
            Assert.That(jumps, Is.InRange(5, 35), "1 ticket of 11");
        }

        [Test, Description("route_sim_spec 11.2 row 6: with the straight walk off, a place of the top comes first, one time, and places by chance")]
        public void Find_WithTheStraightWalkOff_GoesToAPlaceFirst_OneTime() {
            var places = new HashSet<int>();
            for (uint seed = 1u; seed <= 20u; seed++) {
                using var rig = new Rig(START, LEFT);
                rig.Next.Seed = seed;
                rig.Next.Off = NextMove.Rules.Straight;
                Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE));
                Assert.That(rig.Way.Count, Is.EqualTo(1));
                int place = rig.Way[0].Leaf;
                Assert.That(rig.Tree.TopKey(leaf: place), Is.EqualTo(rig.Tree.TopKey(leaf: rig.Body)), "on the top of the body");
                places.Add(place);
                Assert.That(rig.Next.Find(leaf: place, give: 0, way: rig.Way), Is.True);
                Assert.That(rig.Next.Row, Is.EqualTo(NextMove.TOP), "then the top at the left");
            }
            Assert.That(places.Count, Is.GreaterThan(4));
        }

        [Test, Description("route_sim_spec 11.2 row 6: on the top of Home too, and a small top has no place")]
        public void Find_WithTheStraightWalkOff_OnTheTopOfHome_AndOnABlock() {
            using var rig = new Rig(START, ON_FLOOR);
            rig.Next.Off = NextMove.Rules.Straight;
            rig.SeeHome(x: -1.5f, feet: 1f, z: 3.75f);
            rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.PLACE));
            rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
            Assert.That(rig.Next.Row, Is.EqualTo(NextMove.HOME));
            using var small = new Rig(START, ON_FLOOR);
            small.Next.Off = NextMove.Rules.Straight;
            small.Next.Find(leaf: small.LeafOn(x: 0.5f, feet: 2f, z: 2.5f), give: 0, way: small.Way);
            Assert.That(small.Next.Row, Is.Not.EqualTo(NextMove.PLACE));
        }

        [Test, Description("route_sim_spec 11.2: with a rule taken off, the tops that it took out are in the pick")]
        public void Find_WithARuleOff_HasTheTopsOfIt() {
            using var rig = new Rig(START, LEFT, ON_FLOOR, REAR);
            rig.Trail.Forward.Set(heading_degrees: 0f);
            rig.Trail.Forward.Reach(x: -0.5f, z: 1.5f);
            int tops(NextMove.Rules off) {
                rig.Next.Off = off;
                rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
                return rig.Next.Tops;
            }
            Assert.That(tops(off: NextMove.Rules.None), Is.EqualTo(1), "the block only");
            Assert.That(tops(off: NextMove.Rules.Rows), Is.EqualTo(2), "the block and the floor at the left");
            Assert.That(tops(off: NextMove.Rules.Rows | NextMove.Rules.Forward), Is.EqualTo(3), "and the floor behind");
        }

        [Test, Description("test 11: 100 picks make no garbage")]
        public void Find_100Times_MakesNoGarbage() {
            using var rig = new Rig(START, LEFT, RIGHT, ON_FLOOR, OVER);
            rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way);
            rig.Next.FindLater(leaf: rig.Body, give: 0, way: rig.Way);
            int found = 0;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int n = 0; n < 50; n++) {
                found += rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way) ? 1 : 0;
                rig.Next.FindLater(leaf: rig.Body, give: 0, way: rig.Way);
            }
            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0L));
            Assert.That(found, Is.EqualTo(50));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The levels

        [Test, Description("13.4.4: on each level, from places over all of it, each move is a run in a clear line on the top and a crossing of the table, or a place")]
        public void Find_OnEachLevel_GivesOnlyMovesThatAreInTheTable([Values(1, 2, 3)] int level) {
            Known know = GuideMindTests.Make(boxes: DeskLevel.Of(number: level).Boxes);
            Rig.SeeAll(know: know);
            Tree tree = know.Truth;
            var ways = new Ways(tree: tree, joins: new Joins(tree: tree));
            var table = new StepTable(tree: tree, ways: ways);
            var way = new List<Step>(8);
            int moves = 0;
            for (int row = 0; row < table.Leaves; row += 7) {
                int leaf = table.LeafOfRow(row: row);
                var trail = new Trail(tree: tree, known: know);
                trail.StoodTops.Set(key: tree.TopKey(leaf: leaf));
                var next = new NextMove(trail: trail, tree: tree, table: table, ways: ways) { Seed = (uint)row + 1u };
                bool found = next.Find(leaf: leaf, give: 0, way: way) || next.FindLater(leaf: leaf, give: 0, way: way);
                if (!found) {
                    continue;
                }
                moves++;
                int from = way.Count == 2 ? way[0].Leaf : leaf;
                Assert.That(tree.TopKey(leaf: from), Is.EqualTo(tree.TopKey(leaf: leaf)));
                tree.Stand(leaf: leaf, x: out float x, z: out float z);
                tree.Stand(leaf: from, x: out float to_x, z: out float to_z);
                Assert.That(ways.ClearLine(from_x: x, from_z: z, to_x: to_x, to_z: to_z, feet: tree.LowUp(leaf: leaf)), Is.True);
                bool kept = false;
                int at_row = table.RowOf(leaf: from);
                for (int at = table.From(row: at_row); at < table.From(row: at_row + 1); at++) {
                    kept |= table.StepAt(at: at).Equals(way[way.Count - 1]);
                }
                Assert.That(kept || next.Row == NextMove.PLACE, Is.True);
            }
            Assert.That(moves, Is.GreaterThan(50));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Why the top of the box is not in the last pick.</summary>
        static NextMove.Cut cut(Rig rig, float[] box) {
            for (int top = 0; top < rig.Table.Tops; top++) {
                if (rig.Table.KeyOf(top: top) == rig.KeyOf(box: box)) {
                    return rig.Next.CutOf(top: top);
                }
            }
            return NextMove.Cut.None;
        }

        /// <summary>The leaves that 12 picks of a seed come to.</summary>
        static List<int> run(uint seed) {
            using var rig = new Rig(START, LEFT, RIGHT, OVER);
            rig.Next.Seed = seed;
            var leaves = new List<int>();
            for (int n = 0; n < 12; n++) {
                Assert.That(rig.Next.Find(leaf: rig.Body, give: 0, way: rig.Way), Is.True);
                leaves.Add(rig.Way[rig.Way.Count - 1].Leaf);
            }
            return leaves;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A world of the boxes, all seen or not, with the pick over it and the body on the first box, at (-0.5, 1.5).</summary>
        internal sealed class Rig : IDisposable {
            readonly Joins _joins;
            readonly StepTable _table;

            public Rig(params float[][] boxes) : this(see: true, boxes: boxes) {
            }

            public Rig(bool see, params float[][] boxes) {
                Known know = GuideMindTests.Make(boxes: Of(boxes: boxes));
                Tree = know.Truth;
                if (see) {
                    SeeAll(know: know);
                }
                _joins = new Joins(tree: Tree);
                var ways = new Ways(tree: Tree, joins: _joins);
                _table = new StepTable(tree: Tree, ways: ways);
                Trail = new Trail(tree: Tree, known: know);
                Next = new NextMove(trail: Trail, tree: Tree, table: _table, ways: ways) { Seed = 1u, Doors = new RouteDoors(fear: 0f, fatigue: 0f) };
                Body = LeafOn(x: -0.5f, feet: 1f, z: 1.5f);
                Stood(box: boxes[0]);
            }

            public Tree Tree { get; }
            public Trail Trail { get; }
            public NextMove Next { get; }
            public StepTable Table => _table;
            public List<Step> Way { get; } = new List<Step>(8);
            public int Body { get; }

            /// <summary>The table of the boxes.</summary>
            public static float[,] Of(float[][] boxes) {
                var table = new float[boxes.Length, 6];
                for (int row = 0; row < boxes.Length; row++) {
                    for (int part = 0; part < 6; part++) {
                        table[row, part] = boxes[row][part];
                    }
                }
                return table;
            }

            /// <summary>Marks every leaf that is over a box as seen; the air out of the sides stays not seen.</summary>
            public static void SeeAll(Known know) {
                Tree tree = know.Truth;
                var room = new int[Tree.LEAVES_IN_ROOT];
                for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                    for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                        for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                            int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: room);
                            for (int at = 0; at < count; at++) {
                                if (tree.Floor(leaf: room[at])) {
                                    know.Seen.Mark(leaf: room[at]);
                                }
                            }
                        }
                    }
                }
            }

            /// <summary>Marks every floor leaf on the box as seen.</summary>
            public void SeeOn(float[] box) {
                for (int row = 0; row < _table.Leaves; row++) {
                    if (_table.KeyOf(top: _table.TopOfRow(row: row)) == KeyOf(box: box)) {
                        Trail.Known!.Seen.Mark(leaf: _table.LeafOfRow(row: row));
                    }
                }
            }

            public int LeafOn(float x, float feet, float z) {
                return _joins.NearFloor(x: x, feet: feet, z: z);
            }

            /// <summary>The number of the top of the box.</summary>
            public int KeyOf(float[] box) {
                for (int at = 0; at < Tree.Boxes; at++) {
                    Tree.Sides(box: at, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
                    if (Math.Abs(((low_x + high_x) / 2f) - box[0]) < 0.01f && Math.Abs(((low_z + high_z) / 2f) - box[2]) < 0.01f && Math.Abs(Tree.TopOf(box: at) - box[1] - box[4]) < 0.01f) {
                        return Tree.BoxKey(box: at);
                    }
                }
                return 0;
            }

            public void Stood(float[] box) {
                Trail.StoodTops.Set(key: KeyOf(box: box));
            }

            public void SeeHome(float x, float feet, float z) {
                Trail.HomeKnown = true;
                Trail.HomeX = x;
                Trail.HomeZ = z;
                Trail.HomeLeaf = LeafOn(x: x, feet: feet, z: z);
            }

            public int TopOf(List<Step> way) {
                return Tree.TopKey(leaf: way[way.Count - 1].Leaf);
            }

            /// <summary>The top of the move that is in the list now.</summary>
            public int TopOfTheWay() {
                return TopOf(way: Way);
            }

            /// <summary>Takes the later rows till the pick is no place on the top of the body; that pick is in the list.</summary>
            public void UseUpPlaces() {
                for (int guard = 0; guard < 100; guard++) {
                    Assert.That(Next.FindLater(leaf: Body, give: 0, way: Way), Is.True);
                    if (Next.Row != NextMove.PLACE) {
                        return;
                    }
                }
                Assert.Fail("places without an end");
            }

            /// <summary>The part of the seeds that go to the box.</summary>
            public float PartTo(float[] box) {
                int key = KeyOf(box: box), taken = 0;
                Assert.That(key, Is.Not.EqualTo(0));
                for (uint seed = 1; seed <= SEEDS; seed++) {
                    Next.Seed = seed;
                    Assert.That(Next.Find(leaf: Body, give: 0, way: Way), Is.True);
                    taken += TopOf(way: Way) == key ? 1 : 0;
                }
                return taken / (float)SEEDS;
            }

            /// <summary>How many steps of the table go from the floor of the body to the box.</summary>
            public int CrossingsTo(float[] box) {
                int key = KeyOf(box: box), count = 0;
                for (int row = _table.FirstRow(top: _table.TopIndex(key: Tree.TopKey(leaf: Body))); row >= 0; row = _table.NextRow(row: row)) {
                    for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                        count += _table.KeyOf(top: _table.TopAt(at: at)) == key ? 1 : 0;
                    }
                }
                return count;
            }

            public void Dispose() {
            }
        }
    }
}
