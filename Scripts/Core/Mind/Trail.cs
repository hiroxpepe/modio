// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the guide holds as one: the leaves that are done, looked round, stood in or blocked, the note, the place of Home and
    /// the heading of the body. It also says, for a leaf, if the middle is seen and if it is an edge of what is known
    /// (docs/modio_spec.md 13.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Trail {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of the way that is tried and not taken.</summary>
        const int WAY_ROOM = 512;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far outside the side of a leaf the points are that tell if the leaf is an edge.</summary>
        public const float PROBE = 0.125f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the trail over a tree, with what is known or none.</summary>
        public Trail(Tree tree, Known? known) {
            _tree = tree;
            Known = known;
            Done = new Marks(tree: tree);
            Looked = new Marks(tree: tree);
            Stood = new Marks(tree: tree);
            Blocked = new Marks(tree: tree);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What the NPC knows, or none.</summary>
        public Known? Known { get; }

        /// <summary>The leaves that are done: an edge there was gone to and looked round.</summary>
        public Marks Done { get; }

        /// <summary>The leaves that are looked round.</summary>
        public Marks Looked { get; }

        /// <summary>The leaves that the body has stood in.</summary>
        public Marks Stood { get; }

        /// <summary>The keys of the tops that the body has stood on (docs/modio_spec.md 13.41).</summary>
        public TopSet StoodTops { get; } = new TopSet();

        /// <summary>The keys of the tops whose climb was given up (docs/modio_spec.md 13.58).</summary>
        public TopSet FailedTops { get; } = new TopSet();

        /// <summary>The leaves that are left out because no way was found to them.</summary>
        public Marks Blocked { get; }

        /// <summary>The note of the last call: what the guide did.</summary>
        public Note Note { get; } = new Note();

        /// <summary>A way that is tried and not taken (to an edge or to a top).</summary>
        public List<Step> ViewWay { get; } = new List<Step>(WAY_ROOM);

        /// <summary>True once Home is known.</summary>
        public bool HomeKnown { get; set; }

        /// <summary>Where Home is, across and ahead.</summary>
        public float HomeX { get; set; }

        /// <summary>Where Home is, ahead.</summary>
        public float HomeZ { get; set; }

        /// <summary>The heading of the body at the last call.</summary>
        public float Heading { get; set; }

        /// <summary>The sense of forward of the run (docs/modio_spec.md 13.40).</summary>
        public Forward Forward { get; } = new Forward();

        /// <summary>True when Home is known and the search for a way to it has found none (docs/modio_spec.md 13.40.11).</summary>
        public bool NoHomeWay { get; set; }

        /// <summary>True while the guide plans a trip to a top or to an edge (docs/modio_spec.md 13.40.12).</summary>
        public bool OnTrip { get; set; }

        /// <summary>True when the rule of forward is in force: Home is not known, or it is known and no way to it is found, or a trip is planned (13.40.12).</summary>
        public bool ForwardOn => Forward.Has && (!HomeKnown || NoHomeWay || OnTrip);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the leaf is done or blocked, so that it is no goal (docs/modio_spec.md 13.57).</summary>
        public bool Closed(int leaf) {
            return Done.Has(leaf: leaf) || Blocked.Has(leaf: leaf);
        }

        /// <summary>Puts the steps of ViewWay in the place of the steps of the way (docs/modio_spec.md 13.57).</summary>
        public void TakeView(List<Step> way) {
            way.Clear();
            for (int at = 0; at < ViewWay.Count; at++) {
                way.Add(ViewWay[at]);
            }
        }

        /// <summary>True when the true leaf at the middle of the leaf is seen. False with nothing known.</summary>
        public bool SeenMiddle(int leaf) {
            Known? know = Known;
            if (know is null) {
                return false;
            }
            float half = _tree.Size(leaf: leaf) / 2f;
            return know.IsSeenAt(x: _tree.LowAcross(leaf: leaf) + half, y: _tree.LowUp(leaf: leaf) + half, z: _tree.LowAhead(leaf: leaf) + half);
        }

        /// <summary>
        /// True when the floor leaf is an edge of what is known: it is seen (the true leaf at its middle is seen) and a point just outside
        /// one of its sides, at the height of its middle, is in a true leaf that is not seen.
        /// </summary>
        public bool IsEdge(int leaf) {
            Known? know = Known;
            if (know is null) {
                return false;
            }
            float half = _tree.Size(leaf: leaf) / 2f;
            float middle_x = _tree.LowAcross(leaf: leaf) + half, middle_y = _tree.LowUp(leaf: leaf) + half, middle_z = _tree.LowAhead(leaf: leaf) + half;
            if (!know.IsSeenAt(x: middle_x, y: middle_y, z: middle_z)) {
                return false;
            }
            float out_to = half + PROBE;
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if ((across != 0 || ahead != 0) && know.IsUnseenAt(x: middle_x + (across * out_to), y: middle_y, z: middle_z + (ahead * out_to))) {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
