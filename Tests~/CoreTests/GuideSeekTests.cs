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
    /// The guide over the leaves, with Home not known: it knows only what the eye has seen, goes to the edges, looks round and
    /// gets to Home when it sees it (docs/modio_spec.md 13.5; TASK-111b-2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class GuideSeekTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int POOL = 16384;

        /// <summary>The reach of the eye in these runs (as in the cell tests of TASK-077).</summary>
        const float REACH = 20f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The three levels

        [Test]
        public void HomeKnown_AtTheStart_IsFalse_AndAfterSeeHome_IsTrue() {
            DeskLevel level = DeskLevel.Of(number: 1);
            var guide = new Guide(known: Make(boxes: level.Boxes));
            Assert.That(guide.HomeKnown, Is.False);
            guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
            Assert.That(guide.HomeKnown, Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>Makes the true tree over the boxes and the known tree with none, over the same range of roots.</summary>
        static Known Make(float[,] boxes) {
            float low_across = float.MaxValue, low_up = float.MaxValue, low_ahead = float.MaxValue;
            float high_across = float.MinValue, high_up = float.MinValue, high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                low_across = Math.Min(low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                high_across = Math.Max(high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                low_up = Math.Min(low_up, boxes[at, 1]);
                high_up = Math.Max(high_up, boxes[at, 1] + boxes[at, 4]);
                low_ahead = Math.Min(low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                high_ahead = Math.Max(high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            int la = (int)Math.Floor(low_across), ha = (int)Math.Ceiling(high_across);
            int lu = (int)Math.Floor(low_up), hu = (int)Math.Ceiling(high_up);
            int lh = (int)Math.Floor(low_ahead), hh = (int)Math.Ceiling(high_ahead);
            var truth = new Tree(boxes: boxes, low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            var known = new Tree(boxes: new float[0, 6], low_across: la, high_across: ha, low_up: lu, high_up: hu, low_ahead: lh, high_ahead: hh, most_nodes: POOL);
            return new Known(truth: truth, known: known, world: boxes, low_up: lu, high_up: hu);
        }
    }
}
