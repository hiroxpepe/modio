// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps of every floor leaf of a tree, made by the ways one time, when the level starts (docs/modio_spec.md 13.60). The world does
    /// not move, so they are never made again. It holds nothing of an NPC: each one gives the flags of the leaves that it has seen, and gets the
    /// steps that it can use, so many can read one table. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class StepTable {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the rows and for the steps at the start; it grows while the table is made.</summary>
        const int ROWS_ROOM = 1024, STEPS_ROOM = 16384;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>For each leaf number: its row and one, or 0 when it is no floor leaf.</summary>
        readonly int[] _row;

        /// <summary>For each row: its leaf, where its steps start, and its top. The start of the row after the last one is kept too.</summary>
        int[] _leaf = new int[ROWS_ROOM], _from = new int[ROWS_ROOM + 1], _top = new int[ROWS_ROOM];

        /// <summary>The steps, one row after the other, with their base costs and the tops of their targets.</summary>
        Step[] _steps = new Step[STEPS_ROOM];

        float[] _costs = new float[STEPS_ROOM];
        int[] _tops = new int[STEPS_ROOM];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the steps of every floor leaf of the tree. All the memory of the table is made here.</summary>
        public StepTable(Tree tree, Ways ways) {
            _row = new int[tree.LeafRoom];
            findFloors(tree: tree);
            var steps = new Step[Ways.MOST_STEPS];
            var costs = new float[Ways.MOST_STEPS];
            int used = 0;
            for (int row = 0; row < Leaves; row++) {
                int count = ways.Steps(leaf: _leaf[row], steps: steps, costs: costs);
                if (used + count > _steps.Length) {
                    int room = _steps.Length * 2;
                    System.Array.Resize(array: ref _steps, newSize: room);
                    System.Array.Resize(array: ref _costs, newSize: room);
                    System.Array.Resize(array: ref _tops, newSize: room);
                }
                _from[row] = used;
                for (int at = 0; at < count; at++) {
                    _steps[used + at] = steps[at];
                    _costs[used + at] = costs[at];
                    _tops[used + at] = _top[_row[steps[at].Leaf] - 1];
                }
                used += count;
            }
            _from[Leaves] = used;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many floor leaves have their steps in the table.</summary>
        public int Leaves { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Puts the steps of the leaf that can be used, with their base costs and the tops of their targets, in the lists, and gives how many; top
        /// is the top of the leaf. A step can be used when its target is seen by the flags; with no flags every step can.
        /// </summary>
        public int Steps(int leaf, Seen? seen, Step[] steps, float[] costs, int[] tops, out int top) {
            top = 0;
            if (leaf < 0 || leaf >= _row.Length || _row[leaf] == 0) {
                return 0;
            }
            int row = _row[leaf] - 1;
            top = _top[row];
            int count = 0;
            for (int at = _from[row]; at < _from[row + 1]; at++) {
                if (seen is not null && !seen.IsSeen(leaf: _steps[at].Leaf)) {
                    continue;
                }
                steps[count] = _steps[at];
                costs[count] = _costs[at];
                tops[count] = _tops[at];
                count++;
            }
            return count;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Gives a row to every floor leaf of the tree, with its top.</summary>
        void findFloors(Tree tree) {
            var room = new int[Tree.LEAVES_IN_ROOT];
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: room);
                        for (int at = 0; at < count; at++) {
                            if (tree.Floor(leaf: room[at])) {
                                addRow(leaf: room[at], top: tree.TopKey(leaf: room[at]));
                            }
                        }
                    }
                }
            }
        }

        /// <summary>Puts one row at the end.</summary>
        void addRow(int leaf, int top) {
            if (Leaves == _leaf.Length) {
                int room = Leaves * 2;
                System.Array.Resize(array: ref _leaf, newSize: room);
                System.Array.Resize(array: ref _from, newSize: room + 1);
                System.Array.Resize(array: ref _top, newSize: room);
            }
            _leaf[Leaves] = leaf;
            _top[Leaves] = top;
            Leaves++;
            _row[leaf] = Leaves;
        }
    }
}
