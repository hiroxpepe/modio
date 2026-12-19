// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps of the leaves, kept from search to search (docs/modio_spec.md 13.28). The steps of a leaf are made by the ways
    /// once, and made again only when the tree has learned a box near the leaf. With each step the number of the top of its
    /// target is kept. A line of the leaves that are not yet made lets the steps be made a few in a frame, before a search needs them.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Kept {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many leaves have a place; a power of two.</summary>
        const int LEAVES = 8192;

        /// <summary>How many of the places may be in use before all is put out and made again.</summary>
        const int LEAVES_MOST = LEAVES * 3 / 4;

        /// <summary>The count of a place whose steps are to be made again.</summary>
        const int NOT_MADE = -1;

        /// <summary>The number that makes the place of a leaf from its number.</summary>
        const uint MIX = 2654435761u;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many steps are kept when no number is given.</summary>
        public const int STEPS = 65536;

        /// <summary>How near to a new box, across and ahead, a leaf must be for its steps to be made again, in m: a jump and a leaf more.</summary>
        public const float NEAR_BOX = Ways.JUMP_MOST + 2f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;
        readonly Ways _ways;

        /// <summary>For each place: the leaf number and one (0 when the place is free), where its steps start, how many, its top, and where it stands.</summary>
        readonly int[] _leaf = new int[LEAVES];

        readonly int[] _from = new int[LEAVES];
        readonly int[] _count = new int[LEAVES];
        readonly int[] _top = new int[LEAVES];
        readonly float[] _x = new float[LEAVES];
        readonly float[] _z = new float[LEAVES];

        /// <summary>The steps that are kept, one leaf after the other, with their costs and the tops of their targets.</summary>
        readonly Step[] _steps;

        readonly float[] _costs;
        readonly int[] _tops;

        /// <summary>The line of the leaves to make, a ring.</summary>
        readonly int[] _line = new int[LEAVES];

        /// <summary>Where the steps of one leaf are made before they are kept.</summary>
        readonly Step[] _made_steps = new Step[Ways.MOST_STEPS];

        readonly float[] _made_costs = new float[Ways.MOST_STEPS];

        /// <summary>The start of the line and its length, the steps in use, the leaves that have a place, and the boxes of the tree that were seen.</summary>
        int _line_first, _line_count, _used, _held, _boxes;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the keeper for a tree and its ways, with room for a number of steps. All its memory is made here.</summary>
        public Kept(Tree tree, Ways ways, int steps = STEPS) {
            _tree = tree;
            _ways = ways;
            _steps = new Step[steps];
            _costs = new float[steps];
            _tops = new int[steps];
            _boxes = tree.Boxes;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many times all that was kept was put out, because the room was full.</summary>
        public int Emptied { get; private set; }

        /// <summary>How many leaves are in the line to be made.</summary>
        public int Waiting => _line_count;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the steps of the leaf are kept now.</summary>
        public bool Has(int leaf) {
            learn();
            int place = placeOf(leaf: leaf);
            return _leaf[place] != 0 && _count[place] != NOT_MADE;
        }

        /// <summary>
        /// Puts the steps of the leaf, with their base costs and the tops of their targets, in the lists, and gives how many; top
        /// is the top of the leaf. They are made by the ways only when they are not kept.
        /// </summary>
        public int Steps(int leaf, Step[] steps, float[] costs, int[] tops, out int top) {
            learn();
            int place = placeOf(leaf: leaf);
            if (_leaf[place] == 0 || _count[place] == NOT_MADE) {
                place = make(leaf: leaf);
            }
            int from = _from[place];
            int count = _count[place];
            System.Array.Copy(sourceArray: _steps, sourceIndex: from, destinationArray: steps, destinationIndex: 0, length: count);
            System.Array.Copy(sourceArray: _costs, sourceIndex: from, destinationArray: costs, destinationIndex: 0, length: count);
            System.Array.Copy(sourceArray: _tops, sourceIndex: from, destinationArray: tops, destinationIndex: 0, length: count);
            top = _top[place];
            return count;
        }

        /// <summary>
        /// Makes the steps of leaves that are not kept, at most a number of them: first the leaf that is given, then the leaves of
        /// the line (the targets of the steps that were made). Gives how many were made.
        /// </summary>
        public int Warm(int leaf, int most) {
            learn();
            int made = 0;
            if (made < most && _tree.Floor(leaf: leaf) && !Has(leaf: leaf)) {
                make(leaf: leaf);
                made++;
            }
            while (made < most && _line_count > 0) {
                int next = _line[_line_first];
                _line_first = (_line_first + 1) & (LEAVES - 1);
                _line_count--;
                if (!_tree.Floor(leaf: next) || Has(leaf: next)) {
                    continue;
                }
                make(leaf: next);
                made++;
            }
            return made;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The place of a leaf: the one that holds it, or the free one where it goes.
        int placeOf(int leaf) {
            int place = (int)(((uint)leaf * MIX) >> 19) & (LEAVES - 1);
            while (_leaf[place] != 0 && _leaf[place] != leaf + 1) {
                place = (place + 1) & (LEAVES - 1);
            }
            return place;
        }

        // Makes the steps of a leaf by the ways, keeps them, puts their targets in the line, and gives the place of the leaf.
        int make(int leaf) {
            int count = _ways.Steps(leaf: leaf, steps: _made_steps, costs: _made_costs);
            if (_used + count > _steps.Length || _held >= LEAVES_MOST) {
                empty();
            }
            int place = placeOf(leaf: leaf);
            if (_leaf[place] == 0) {
                _leaf[place] = leaf + 1;
                _held++;
            }
            _tree.Stand(leaf: leaf, x: out _x[place], z: out _z[place]);
            _top[place] = _tree.TopKey(leaf: leaf);
            _from[place] = _used;
            _count[place] = count;
            for (int at = 0; at < count; at++) {
                _steps[_used + at] = _made_steps[at];
                _costs[_used + at] = _made_costs[at];
                _tops[_used + at] = _tree.TopKey(leaf: _made_steps[at].Leaf);
                if (_line_count < LEAVES) {
                    _line[(_line_first + _line_count) & (LEAVES - 1)] = _made_steps[at].Leaf;
                    _line_count++;
                }
            }
            _used += count;
            return place;
        }

        // Puts out all that is kept.
        void empty() {
            System.Array.Clear(array: _leaf, index: 0, length: LEAVES);
            _used = 0;
            _held = 0;
            _line_first = 0;
            _line_count = 0;
            Emptied++;
        }

        // When the tree has new boxes: the leaves near each of them are to be made again, and go in the line.
        void learn() {
            int boxes = _tree.Boxes;
            if (boxes == _boxes) {
                return;
            }
            for (int box = _boxes; box < boxes; box++) {
                _tree.Sides(box: box, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
                for (int place = 0; place < LEAVES; place++) {
                    if (_leaf[place] != 0 && _count[place] != NOT_MADE
                        && _x[place] > low_x - NEAR_BOX && _x[place] < high_x + NEAR_BOX && _z[place] > low_z - NEAR_BOX && _z[place] < high_z + NEAR_BOX) {
                        _count[place] = NOT_MADE;
                        if (_line_count < LEAVES) {
                            _line[(_line_first + _line_count) & (LEAVES - 1)] = _leaf[place] - 1;
                            _line_count++;
                        }
                    }
                }
            }
            _boxes = boxes;
        }
    }
}
