// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using NUnit.Framework;

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;
using Modio.Measure;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The measure of the end of the ways on the three desk levels, with the same 12 seeds as GuideLevelTests (docs/modio_spec.md 13.38.6,
    /// the folder Measures~/2026-12-19_3). It is not in the run of every time: it makes lines, one for each new way, and does not judge.
    /// To read the lines: dotnet test Tests~/CoreTests --filter Name~Reach_Plans --logger "console;verbosity=detailed".
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class ReachMeasureTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many places of a way are asked for, and the numbers of each place.</summary>
        const int PLACES = 512, PLACE_NUMBERS = 3;

        /// <summary>How far the end of a way must move, across or ahead, to be a new way (m).</summary>
        const float NEW_END = 0.01f;

        /// <summary>The frames in a second.</summary>
        const double FRAMES_IN_SECOND = 120.0;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The ways of the seeds

        [Explicit("A measure, not a test: it gives lines and judges nothing.")]
        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        public void Reach_Plans_OnEachDeskLevel_WithEachSeed_GiveTheLinesOfTheMeasure(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            for (uint run = 1u; run <= GuideLevelTests.SEEDS; run++) {
                Known know = GuideLevelTests.Make(boxes: boxes);
                var mind = new StubMind { Seed = run * GuideLevelTests.SEED_STEP };
                mind.Start(entry: (int)(run % 4u));
                bool want = TopWay.Wants(curiosity: mind.Curiosity, fatigue: mind.Fatigue);
                var guide = new Guide(known: know) { Mind = mind };
                var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
                var places = new float[PLACES * PLACE_NUMBERS];
                float last_x = float.MaxValue, last_z = float.MaxValue;
                bool met = false;
                int first_box = -2;
                for (int frame = 0; frame < GuideLevelTests.RUN_FRAMES && !met && !guide.Ended; frame++) {
                    know.Look(eye_x: body.X, eye_y: body.Y + GuideLevelTests.EYE_UP, eye_z: body.Z, heading_degrees: body.Heading, reach: GuideLevelTests.REACH, half_yaw: GuideLevelTests.HALF_YAW, half_pitch: GuideLevelTests.HALF_PITCH);
                    if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) {
                        guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                    }
                    WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                    body.Step(held: held);
                    int count = guide.WayPlaces(into: places);
                    if (count > 0 && body.Grounded) {
                        float end_x = places[(count - 1) * PLACE_NUMBERS], end_z = places[((count - 1) * PLACE_NUMBERS) + 2];
                        if (Math.Abs(end_x - last_x) > NEW_END || Math.Abs(end_z - last_z) > NEW_END) {
                            last_x = end_x;
                            last_z = end_z;
                            if (first_box == -2) {
                                first_box = Reach.BoxUnder(boxes: boxes, x: end_x, y: places[((count - 1) * PLACE_NUMBERS) + 1], z: end_z);
                            }
                            var on_way = Reach.OnWay(boxes: boxes, places: places, count: count);
                            int near = Reach.Near(boxes: boxes, x: body.X, feet: body.Y - DeskHuman.FEET, z: body.Z, on_way: on_way, used: out int used);
                            double far = Math.Sqrt(Math.Pow(end_x - body.X, 2) + Math.Pow(end_z - body.Z, 2));
                            TestContext.Progress.WriteLine(Reach.Line(level: number, run: run, home_known: guide.HomeKnown, seconds: frame / FRAMES_IN_SECOND, leaves: count, end_far: far, boxes_on_way: on_way.Count, near: near, used: used, want: want, near_up: Reach.NearUp(boxes: boxes, x: body.X, feet: body.Y - DeskHuman.FEET, z: body.Z, least: (float)TopWay.CLIMB_VIEW)));
                        }
                    }
                    double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                    met = across <= GuideLevelTests.HOME_NEAR && Math.Abs(body.Y - DeskHuman.FEET - home_feet) <= GuideLevelTests.HOME_UP;
                }
                TestContext.Progress.WriteLine("S" + number + " run " + run + " first_end_box " + first_box + " want " + (want ? 1 : 0));
            }
        }
    }
}
