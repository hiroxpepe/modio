// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using System.Linq;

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
    /// The check of a log against the guide (docs/route_sim_spec.md 6, check 1). The log is made here by the guide and the log of the game, with
    /// places that the test sets.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class LogCheckTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A floor, a floor over a gap, and one at the side.</summary>
        static readonly float[,] BOXES = { { 0f, 0f, 2f, 4f, 1f, 4f }, { 0f, 0f, 11f, 4f, 1f, 10f }, { -5f, 0f, 2f, 4f, 1f, 4f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test, Description("test 10: a log of the guide itself has every pick the same")]
        public void Check_OfALogOfTheGuide_IsTheSame([Values(1u, 2u, 3u)] uint seed) {
            var check = new LogCheck(name: "a.log", lines: log(seed: seed, frames: 400));
            Assert.That(check.Same, Is.True, check.FirstOther + " " + check.Words);
            Assert.That(check.Picks, Is.GreaterThan(1));
        }

        [Test, Description("test 10: with one pick changed the record is named")]
        public void Check_WithAPickChanged_NamesTheRecord() {
            string[] lines = log(seed: 1u, frames: 60);
            string all = string.Join("\n", lines);
            int at = all.IndexOf(" x5,", System.StringComparison.Ordinal);
            Assert.That(at, Is.GreaterThan(0));
            var check = new LogCheck(name: "a.log", lines: (all.Substring(0, at) + " x9," + all.Substring(at + 4)).Split('\n'));
            Assert.That(check.Same, Is.False);
            Assert.That(check.FirstOther, Is.EqualTo(all.Substring(0, at).Split(" dt").Length - 2));
            Assert.That(check.Words, Does.Contain("log 9,").And.Contain("guide 5,"));
        }

        [Test, Description("test 10: with another seed in the marks the picks are not the same, so the check reads the seed")]
        public void Check_WithAnotherSeed_IsNotTheSameForSome() {
            int other = 0;
            for (uint seed = 1u; seed <= 6u; seed++) {
                string[] lines = log(seed: seed, frames: 60).Select(line => line.Replace(" seed=" + seed + " ", " seed=99 ")).ToArray();
                other += new LogCheck(name: "a.log", lines: lines).Same ? 0 : 1;
            }
            Assert.That(other, Is.GreaterThan(0));
        }

        [Test, Description("test 12: a log with no seed, one whose first records are gone, and one with a guide made again are errors")]
        public void Check_OfALogThatIsNoGood_IsAnError() {
            string[] lines = log(seed: 1u, frames: 60);
            string[] no_seed = lines.Select(line => line.StartsWith("marks ", System.StringComparison.Ordinal) ? line.Substring(0, line.IndexOf(" seed=", System.StringComparison.Ordinal)) : line).ToArray();
            string[] gone = lines.Select(line => line.Replace("total=60", "total=99")).ToArray();
            string all = string.Join("\n", lines);
            int last = all.LastIndexOf(" x", System.StringComparison.Ordinal);
            string[] again = (all.Substring(0, last) + " x0,0.000,0.000" + all.Substring(all.IndexOf(" y", last, System.StringComparison.Ordinal))).Split('\n');
            Assert.That(() => new LogCheck(name: "a.log", lines: no_seed), Throws.InstanceOf<InvalidDataException>().With.Message.Contains("a.log: no seed"));
            Assert.That(() => new LogCheck(name: "a.log", lines: gone), Throws.InstanceOf<InvalidDataException>().With.Message.Contains("first records"));
            Assert.That(() => new LogCheck(name: "a.log", lines: again), Throws.InstanceOf<InvalidDataException>().With.Message.Contains("made again"));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A log as the game writes it: the body is put at the end of each run at once, and turns by the button that is held.</summary>
        static string[] log(uint seed, int frames) {
            var world = new LeafWorld(boxes: BOXES);
            Guide guide = world.Guide;
            var mind = new StubMind { Seed = seed };
            mind.Start(entry: 0);
            guide.Mind = mind;
            var goal = new HomeGoal(x: 0.5f, y: 1.6f, z: 40f);
            var eye = new RouteEye(know: world.Know, goal: goal);
            var moves = new MoveLog(size: frames) { World = new MoveWorld(boxes: BOXES, ids: new[] { 1, 2, 3 }), Marks = new MoveMarks { Leaves = 1, Home = new[] { goal.X, goal.Y, goal.Z }, Seed = seed, Mind = mind.Doors } };
            moves.Watch(npc: 1, role: 1);
            float x = 0.5f, z = 1.5f, heading = 0f;
            double time = 0.0;
            for (int frame = 0; frame < frames; frame++) {
                time += 0.02f;
                eye.Look(x: x, feet: 1f, z: z, heading: heading, fear: mind.Fear, grounded: true);
                WalkButtons held = guide.Next(x: x, y: 1f + Guide.FEET, z: z, heading: heading, speed: 0f, speed_up: 0f, grounded: true, time: time);
                var record = new MoveRecord { Npc = 1, Role = 1, Frame = frame, Seconds = 0.02f, X = x, Y = 1f + Guide.FEET, Z = z, Heading = heading, Ground = 1, Given = held };
                guide.Fill(record: ref record);
                moves.Add(record: record);
                heading += held == WalkButtons.Right ? 4f : held == WalkButtons.Left ? -4f : 0f;
                if (record.Kind == 1) {
                    (x, z) = ((float)System.Math.Round(record.TargetX, 3), (float)System.Math.Round(record.TargetZ, 3));
                }
            }
            return moves.ToText(symbol: true).Split('\n');
        }
    }
}
