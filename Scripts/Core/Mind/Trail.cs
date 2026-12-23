// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the guide holds as one: the leaves that are looked round, stood in or blocked, the tops that were stood on, given up or used up, the note, and the place
    /// of Home. It also says, for a leaf, if the middle is seen and if it is an edge of what is known
    /// (docs/modio_spec.md 13.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Trail {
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
            Looked = new Marks(tree: tree);
            Stood = new Marks(tree: tree);
            Blocked = new Marks(tree: tree);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What the NPC knows, or none.</summary>
        public Known? Known { get; }

        /// <summary>The leaves that are looked round.</summary>
        public Marks Looked { get; }

        /// <summary>The leaves that the body has stood in.</summary>
        public Marks Stood { get; }

        /// <summary>The keys of the tops that the body has stood on (docs/modio_spec.md 13.41).</summary>
        public TopSet StoodTops { get; } = new TopSet();

        /// <summary>The keys of the tops whose climb was given up (docs/modio_spec.md 13.58).</summary>
        public TopSet FailedTops { get; } = new TopSet();

        /// <summary>The keys of the tops that the body went back from (docs/modio_spec.md 13.4.2).</summary>
        public TopSet UsedTops { get; } = new TopSet();

        /// <summary>The floor leaf that Home is over, or none.</summary>
        public int HomeLeaf { get; set; } = Tree.NO_LEAF;

        /// <summary>The leaves that are left out because a move to them failed (docs/modio_spec.md 13.4.7 row 3).</summary>
        public Marks Blocked { get; }

        /// <summary>The note of the last call: what the guide did.</summary>
        public Note Note { get; } = new Note();

        /// <summary>True once Home is known.</summary>
        public bool HomeKnown { get; set; }

        /// <summary>Where Home is, across and ahead.</summary>
        public float HomeX { get; set; }

        /// <summary>Where Home is, ahead.</summary>
        public float HomeZ { get; set; }

        /// <summary>The sense of forward of the run (docs/modio_spec.md 13.40).</summary>
        public Forward Forward { get; } = new Forward();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the leaf is seen. False with nothing known.</summary>
        public bool SeenMiddle(int leaf) {
            return Known is not null && Known.Seen.IsSeen(leaf: leaf);
        }

        /// <summary>
        /// True when the floor leaf is an edge of what is known: it is seen, and a point just outside
        /// one of its sides, at the height of its middle, is in a leaf that is not seen.
        /// </summary>
        public bool IsEdge(int leaf) {
            Known? know = Known;
            if (know is null) {
                return false;
            }
            float half = _tree.Size(leaf: leaf) / 2f;
            float middle_x = _tree.LowAcross(leaf: leaf) + half, middle_y = _tree.LowUp(leaf: leaf) + half, middle_z = _tree.LowAhead(leaf: leaf) + half;
            if (!know.Seen.IsSeen(leaf: leaf)) {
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
