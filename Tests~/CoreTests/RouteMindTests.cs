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
    /// The mind and the way over the leaves (docs/modio_spec.md 13.4): its doors go from one guide to the next, and the guide reads any mind by the narrow interface (13.4.6.1).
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

        /// <summary>How many seeds a pick is read with.</summary>
        const uint SEEDS = 10u;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // static Fields

        /// <summary>Two floors with a gap of 3 m between them, and a floor at the right that goes round the gap.</summary>
        static readonly float[,] TWO_WAYS = {
            { 2f, 0f, 3f, 7f, 1f, 6f },
            { 2f, 0f, 12f, 7f, 1f, 6f },
            { 7f, 0f, 7.5f, 3f, 1f, 15f }
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The guide

        [Test, Description("13.4.6.1: two falls are told to the mind that is shared, and the next guide begins with the fear of them")]
        public void Get_AfterTwoFalls_GivesTheFearToTheNextGuide() {
            SharedMind.Reset();
            plan(guide: guideOf(mind: SharedMind.Get()), time: 0.0);
            SharedMind.Get().Tell(move: CellMove.Jump, failed: true, seconds: 1f);
            SharedMind.Get().Tell(move: CellMove.Drop, failed: true, seconds: 1f);
            Guide next = guideOf(mind: SharedMind.Get());
            plan(guide: next, time: 0.0);
            Assert.That(next.Note, Does.Contain("doors fear 90 fatigue 50"));
            SharedMind.Reset();
        }

        [Test, Description("13.4.9 test 11a: a mind of another kind behind the interface is read, and is told of the time")]
        public void Next_WithAnotherKindOfMind_GoesByIt() {
            var calm = new OtherMind(doors: new RouteDoors(fear: 0f, fatigue: 0f));
            Guide guide = guideOf(mind: calm);
            plan(guide: guide, time: 0.0);
            plan(guide: guide, time: 2.0);
            Assert.That(calm.Seconds, Is.EqualTo(2f).Within(NEAR));
            int jumps = 0, jumps_of_fear = 0;
            for (uint seed = 1u; seed <= SEEDS; seed++) {
                jumps += overTheGap(mind: new OtherMind(doors: new RouteDoors(fear: 0f, fatigue: 0f)) { Seed = seed });
                jumps_of_fear += overTheGap(mind: new OtherMind(doors: new RouteDoors(fear: 0.9f, fatigue: 0f)) { Seed = seed });
            }
            Assert.That(jumps, Is.GreaterThan(0));
            Assert.That(jumps_of_fear, Is.EqualTo(0), "over the line of no");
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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A guide that has seen the whole world of the two ways, with Home past the gap.</summary>
        static Guide guideOf(IRouteMind mind) {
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

        /// <summary>1 when the first move of a guide with the mind goes to the floor past the gap, and 0 when it does not.</summary>
        static int overTheGap(IRouteMind mind) {
            Guide guide = guideOf(mind: mind);
            plan(guide: guide, time: 0.0);
            var places = new float[300];
            int count = guide.WayPlaces(into: places);
            return count > 0 && places[((count - 1) * 3) + 2] > 9f && places[(count - 1) * 3] < 5.5f ? 1 : 0;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A mind that is not the stand-in one: fixed doors, and it keeps the time that went by.</summary>
        sealed class OtherMind : IRouteMind {
            public OtherMind(RouteDoors doors) {
                Doors = doors;
            }

            public RouteDoors Doors { get; }
            public uint Seed { get; set; }
            public float Seconds { get; private set; }

            public void Pass(float seconds) {
                Seconds += seconds;
            }

            public void Tell(CellMove move, bool failed, float seconds) {
            }
        }
    }
}
